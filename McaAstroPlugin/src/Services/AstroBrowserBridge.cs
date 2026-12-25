/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroBrowserBridge.cs
 * Version : 00.001.001
 * Purpose : Manages virtual menu state and local WebSocket communication with MCA-ASTRO in the active browser tab.
 */
namespace Loupedeck.McaAstroPlugin.Services
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Net;
    using System.Net.WebSockets;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Text.Json;
    using System.Threading;
    using System.Threading.Tasks;

    public sealed class AstroBrowserBridge
    {
        public static AstroBrowserBridge Instance { get; } = new();

        private const String DefaultBaseUrl = "https://mca-astro.cabolet.net";
        private const String ListenerPrefix = "http://127.0.0.1:58765/";

        private readonly Object _sync = new();
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private readonly Stack<MenuPageId> _history = new();
        private readonly List<WebSocket> _clients = new();
        private readonly HashSet<WebSocket> _zoomClients = new();
        private readonly HashSet<WebSocket> _popupClients = new();
        private WebSocket _lastActiveTab;
        private Int32 _pendingZoomDelta;
        private Boolean _pendingZoomReset;
        private Int32 _zoomFlushScheduled;

        private HttpListener _listener;
        private CancellationTokenSource _cts;

        public MenuPageId CurrentMenu { get; private set; } = MenuPageId.Main;
        public String BaseUrl { get; private set; } = DefaultBaseUrl;

        public Boolean IsBrowserConnected
        {
            get
            {
                lock (this._sync)
                {
                    this._clients.RemoveAll(ws => ws.State != WebSocketState.Open);
                    return this._clients.Count > 0;
                }
            }
        }

        public Boolean HasActiveChartZoom
        {
            get
            {
                lock (this._sync)
                {
                    this._zoomClients.RemoveWhere(ws => ws.State != WebSocketState.Open);
                    return this._zoomClients.Count > 0;
                }
            }
        }

        public event Action StateChanged;
        public event Action ConnectionStatusChanged;

        private Boolean _lastReportedConnected;
        private CancellationTokenSource _disconnectDebounceCts;

        private AstroBrowserBridge()
        {
            this.LoadConfig();
        }

        public void Start()
        {
            lock (this._sync)
            {
                if (this._listener != null)
                {
                    return;
                }

                this._cts = new CancellationTokenSource();
                this._listener = new HttpListener();
                this._listener.Prefixes.Add(ListenerPrefix);

                try
                {
                    this._listener.Start();
                    _ = Task.Run(() => this.AcceptLoopAsync(this._cts.Token));
                    PluginLog.Info($"AstroBrowserBridge listening on {ListenerPrefix}");
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, "Failed to start AstroBrowserBridge HttpListener");
                    this._listener = null;
                }
            }
        }

        public void Stop()
        {
            lock (this._sync)
            {
                try
                {
                    this._cts?.Cancel();
                    this._listener?.Stop();
                    this._listener?.Close();
                    foreach (var ws in this._clients)
                    {
                        try { ws.Dispose(); } catch { }
                    }
                    this._clients.Clear();
                }
                catch (Exception ex)
                {
                    PluginLog.Error(ex, "Error stopping AstroBrowserBridge");
                }
                finally
                {
                    this._listener = null;
                    this._cts = null;
                }
            }
        }

        public void HandleSlotPress(Int32 slotIndex)
        {
            var item = AstroMenuDefinition.GetSlot(this.CurrentMenu, slotIndex);
            if (item == null)
            {
                return;
            }

            if (item.IsBack)
            {
                this.GoBack();
                return;
            }

            if (item.IsOpenBrowser)
            {
                this.OpenDefaultBrowser("/");
                return;
            }

            if (!String.IsNullOrEmpty(item.ActionName))
            {
                _ = this.SendActionOrOpenAsync(item.ActionName, item.UrlPath ?? "/HOROSCOPE/Horoscope?horoTab=Radix");
            }
            else if (!String.IsNullOrEmpty(item.UrlPath))
            {
                _ = this.NavigateOrOpenAsync(item.UrlPath);
            }

            if (item.TargetSubmenu.HasValue)
            {
                this.PushMenu(item.TargetSubmenu.Value);
            }
        }

        private void PushMenu(MenuPageId nextMenu)
        {
            lock (this._sync)
            {
                if (this.CurrentMenu == nextMenu)
                {
                    return;
                }

                this._history.Push(this.CurrentMenu);
                this.CurrentMenu = nextMenu;
            }

            this.StateChanged?.Invoke();
        }

        private void GoBack()
        {
            lock (this._sync)
            {
                this.CurrentMenu = this._history.Count > 0 ? this._history.Pop() : MenuPageId.Main;
            }

            this.StateChanged?.Invoke();
        }

        private void SyncMenuFromBrowser(String sectionName)
        {
            MenuPageId? target = sectionName?.ToUpperInvariant() switch
            {
                "HOROSCOPE" => this.CurrentMenu == MenuPageId.HoroscopeRadix ? MenuPageId.HoroscopeRadix : MenuPageId.Horoscope,
                "ADMIN" or "ADMINTOOLS" => MenuPageId.AdminTools,
                "AI" => MenuPageId.Ai,
                "HOME" or "KABALLA" or "ICHING" or "TAROT" or "ABOUT" => MenuPageId.Main,
                _ => null
            };

            if (!target.HasValue)
            {
                return;
            }

            Boolean changed;
            lock (this._sync)
            {
                changed = this.CurrentMenu != target.Value;
                if (changed)
                {
                    if (target.Value == MenuPageId.Main)
                    {
                        this._history.Clear();
                    }
                    else if (this.CurrentMenu == MenuPageId.Main)
                    {
                        this._history.Push(MenuPageId.Main);
                    }

                    this.CurrentMenu = target.Value;
                }
            }

            if (changed)
            {
                this.StateChanged?.Invoke();
            }
        }

        [DllImport("user32.dll")]
        private static extern void keybd_event(Byte bVk, Byte bScan, UInt32 dwFlags, UIntPtr dwExtraInfo);

        private delegate Boolean EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern Boolean EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern Int32 GetWindowText(IntPtr hWnd, StringBuilder lpString, Int32 nMaxCount);

        [DllImport("user32.dll")]
        private static extern Boolean IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern Boolean IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern Boolean ShowWindow(IntPtr hWnd, Int32 nCmdShow);

        [DllImport("user32.dll")]
        private static extern Boolean SetForegroundWindow(IntPtr hWnd);

        private static void BringWindowToFrontByTitle(params String[] titleParts)
        {
            if (titleParts == null || titleParts.Length == 0)
            {
                return;
            }

            try
            {
                IntPtr found = IntPtr.Zero;
                EnumWindows((hWnd, _) =>
                {
                    if (!IsWindowVisible(hWnd))
                    {
                        return true;
                    }

                    var sb = new StringBuilder(256);
                    if (GetWindowText(hWnd, sb, sb.Capacity) > 0)
                    {
                        var title = sb.ToString();
                        foreach (var part in titleParts)
                        {
                            if (!String.IsNullOrWhiteSpace(part) &&
                                title.Contains(part, StringComparison.OrdinalIgnoreCase))
                            {
                                found = hWnd;
                                return false;
                            }
                        }
                    }

                    return true;
                }, IntPtr.Zero);

                if (found != IntPtr.Zero)
                {
                    if (IsIconic(found))
                    {
                        ShowWindow(found, 9);
                    }

                    SetForegroundWindow(found);
                }
            }
            catch
            {
                // Ignore foreground focus restrictions.
            }
        }

        public void SendSystemVolume(Int32 diff, Boolean mute)
        {
            const Byte vkVolumeMute = 0xAD;
            const Byte vkVolumeDown = 0xAE;
            const Byte vkVolumeUp = 0xAF;
            const UInt32 keyeventfKeyup = 0x0002;

            if (mute)
            {
                keybd_event(vkVolumeMute, 0, 0, UIntPtr.Zero);
                keybd_event(vkVolumeMute, 0, keyeventfKeyup, UIntPtr.Zero);
                return;
            }

            var key = diff > 0 ? vkVolumeUp : vkVolumeDown;
            var steps = Math.Clamp(Math.Abs(diff), 1, 10);
            for (var i = 0; i < steps; i++)
            {
                keybd_event(key, 0, 0, UIntPtr.Zero);
                keybd_event(key, 0, keyeventfKeyup, UIntPtr.Zero);
            }
        }

        public void QueueZoom(Int32 diff, Boolean reset)
        {
            lock (this._sync)
            {
                if (reset)
                {
                    this._pendingZoomReset = true;
                    this._pendingZoomDelta = 0;
                }
                else
                {
                    this._pendingZoomDelta += diff;
                }
            }

            if (Interlocked.CompareExchange(ref this._zoomFlushScheduled, 1, 0) == 0)
            {
                _ = Task.Run(this.FlushZoomAsync);
            }
        }

        private async Task FlushZoomAsync()
        {
            try
            {
                await Task.Delay(35);
                Int32 delta;
                Boolean reset;
                lock (this._sync)
                {
                    delta = this._pendingZoomDelta;
                    reset = this._pendingZoomReset;
                    this._pendingZoomDelta = 0;
                    this._pendingZoomReset = false;
                }

                if (reset || delta != 0)
                {
                    await this.BroadcastZoomAsync(delta, reset);
                }
            }
            catch (Exception ex)
            {
                PluginLog.Warning($"FlushZoomAsync error: {ex.Message}");
            }
            finally
            {
                Interlocked.Exchange(ref this._zoomFlushScheduled, 0);
            }
        }

        public async Task BroadcastZoomAsync(Int32 diff, Boolean reset)
        {
            var payload = JsonSerializer.Serialize(new { type = "zoom", delta = diff, reset });
            var bytes = Encoding.UTF8.GetBytes(payload);
            List<WebSocket> sockets;

            lock (this._sync)
            {
                this._clients.RemoveAll(ws => ws.State != WebSocketState.Open);
                sockets = new List<WebSocket>(this._clients);
            }

            await this._sendLock.WaitAsync();
            try
            {
                foreach (var ws in sockets)
                {
                    if (ws.State != WebSocketState.Open)
                    {
                        continue;
                    }

                    try
                    {
                        using var cts = new CancellationTokenSource(500);
                        await ws.SendAsync(bytes, WebSocketMessageType.Text, true, cts.Token);
                    }
                    catch
                    {
                        // Ignore stale sockets during broadcast.
                    }
                }
            }
            finally
            {
                this._sendLock.Release();
            }
        }

        private async Task SendActionOrOpenAsync(String actionName, String fallbackPath)
        {
            var payload = JsonSerializer.Serialize(new { type = "action", action = actionName, fallbackPath });
            var bytes = Encoding.UTF8.GetBytes(payload);
            WebSocket activeSocket = null;

            Int32 totalClients;
            Int32 popupClients;
            lock (this._sync)
            {
                this._clients.RemoveAll(ws => ws.State != WebSocketState.Open);
                totalClients = this._clients.Count;
                popupClients = this._popupClients.Count;
                if (this._lastActiveTab != null &&
                    this._lastActiveTab.State == WebSocketState.Open &&
                    !this._popupClients.Contains(this._lastActiveTab))
                {
                    activeSocket = this._lastActiveTab;
                }
                else
                {
                    for (var i = this._clients.Count - 1; i >= 0; i--)
                    {
                        if (!this._popupClients.Contains(this._clients[i]))
                        {
                            activeSocket = this._clients[i];
                            break;
                        }
                    }
                }
            }

            PluginLog.Info($"SendActionOrOpenAsync action={actionName}, totalClients={totalClients}, popupClients={popupClients}, hasTarget={activeSocket != null}");

            if (activeSocket != null)
            {
                try
                {
                    await activeSocket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
                    if (actionName == "openChart")
                    {
                        _ = Task.Delay(200).ContinueWith(_ => BringWindowToFrontByTitle("MCA-ASTRO Chart", "Birth-Progression"));
                    }
                    else if (actionName == "openProgressionChart")
                    {
                        _ = Task.Delay(200).ContinueWith(_ => BringWindowToFrontByTitle("Progress Chart", "Progression Day"));
                    }
                    else if (actionName == "openProgressions")
                    {
                        BringWindowToFrontByTitle("MCA Platform");
                    }
                    return;
                }
                catch (Exception ex)
                {
                    PluginLog.Warning($"Failed to send action command to WebSocket: {ex.Message}");
                }
            }

            this.OpenDefaultBrowser(fallbackPath);
        }

        private async Task NavigateOrOpenAsync(String urlPath)
        {
            var payload = JsonSerializer.Serialize(new { type = "navigate", path = urlPath });
            var bytes = Encoding.UTF8.GetBytes(payload);
            WebSocket activeSocket = null;

            Int32 totalClients;
            Int32 popupClients;
            lock (this._sync)
            {
                this._clients.RemoveAll(ws => ws.State != WebSocketState.Open);
                totalClients = this._clients.Count;
                popupClients = this._popupClients.Count;
                if (this._lastActiveTab != null &&
                    this._lastActiveTab.State == WebSocketState.Open &&
                    !this._popupClients.Contains(this._lastActiveTab))
                {
                    activeSocket = this._lastActiveTab;
                }
                else
                {
                    for (var i = this._clients.Count - 1; i >= 0; i--)
                    {
                        if (!this._popupClients.Contains(this._clients[i]))
                        {
                            activeSocket = this._clients[i];
                            break;
                        }
                    }
                }
            }

            PluginLog.Info($"NavigateOrOpenAsync path={urlPath}, totalClients={totalClients}, popupClients={popupClients}, hasTarget={activeSocket != null}");

            if (activeSocket != null)
            {
                try
                {
                    await activeSocket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
                    BringWindowToFrontByTitle("MCA Platform");
                    return;
                }
                catch (Exception ex)
                {
                    PluginLog.Warning($"Failed to send navigate command to WebSocket: {ex.Message}");
                }
            }

            this.OpenDefaultBrowser(urlPath);
        }

        private void OpenDefaultBrowser(String urlPath)
        {
            var normalizedPath = String.IsNullOrWhiteSpace(urlPath) ? "/" : urlPath;
            var fullUrl = $"{this.BaseUrl.TrimEnd('/')}{(normalizedPath.StartsWith('/') ? normalizedPath : "/" + normalizedPath)}";
            try
            {
                Process.Start(new ProcessStartInfo(fullUrl) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"Failed to open browser URL {fullUrl}");
            }
        }

        private async Task AcceptLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && this._listener != null)
            {
                try
                {
                    var context = await this._listener.GetContextAsync();
                    if (context.Request.IsWebSocketRequest && context.Request.Url?.AbsolutePath == "/ws")
                    {
                        var wsContext = await context.AcceptWebSocketAsync(null);
                        _ = Task.Run(() => this.HandleClientAsync(wsContext.WebSocket, ct), ct);
                    }
                    else
                    {
                        context.Response.StatusCode = 200;
                        var okBytes = Encoding.UTF8.GetBytes("MCA-ASTRO MX Bridge OK");
                        await context.Response.OutputStream.WriteAsync(okBytes, ct);
                        context.Response.Close();
                    }
                }
                catch (HttpListenerException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    PluginLog.Warning($"AstroBrowserBridge accept error: {ex.Message}");
                }
            }
        }

        private async Task HandleClientAsync(WebSocket ws, CancellationToken ct)
        {
            Boolean notifyConnected = false;
            lock (this._sync)
            {
                this._disconnectDebounceCts?.Cancel();
                this._disconnectDebounceCts = null;
                this._clients.Add(ws);
                if (!this._lastReportedConnected)
                {
                    this._lastReportedConnected = true;
                    notifyConnected = true;
                }
            }

            if (notifyConnected)
            {
                this.ConnectionStatusChanged?.Invoke();
            }

            var buffer = new Byte[4096];
            try
            {
                while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
                {
                    var result = await ws.ReceiveAsync(buffer, ct);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        break;
                    }

                    var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("type", out var typeProp))
                    {
                        var msgType = typeProp.GetString();
                        if (msgType == "section" &&
                            doc.RootElement.TryGetProperty("section", out var secProp))
                        {
                            this.SyncMenuFromBrowser(secProp.GetString());
                        }
                        else if (msgType == "activeTab")
                        {
                            lock (this._sync)
                            {
                                if (!this._popupClients.Contains(ws))
                                {
                                    this._lastActiveTab = ws;
                                }
                            }
                        }
                        else if (msgType == "zoomReady" &&
                            doc.RootElement.TryGetProperty("ready", out var readyProp))
                        {
                            var isPopup = doc.RootElement.TryGetProperty("isPopup", out var popProp) && popProp.GetBoolean();
                            lock (this._sync)
                            {
                                if (isPopup)
                                {
                                    this._popupClients.Add(ws);
                                }
                                else
                                {
                                    this._popupClients.Remove(ws);
                                }

                                if (readyProp.GetBoolean())
                                {
                                    this._zoomClients.Add(ws);
                                }
                                else
                                {
                                    this._zoomClients.Remove(ws);
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Client disconnected normally.
            }
            finally
            {
                CancellationTokenSource debounceCts = null;
                lock (this._sync)
                {
                    this._clients.Remove(ws);
                    this._zoomClients.Remove(ws);
                    this._popupClients.Remove(ws);
                    if (this._lastActiveTab == ws)
                    {
                        this._lastActiveTab = null;
                    }
                    this._clients.RemoveAll(c => c.State != WebSocketState.Open);
                    if (this._clients.Count == 0 && this._lastReportedConnected)
                    {
                        this._disconnectDebounceCts?.Cancel();
                        this._disconnectDebounceCts = new CancellationTokenSource();
                        debounceCts = this._disconnectDebounceCts;
                    }
                }

                try { ws.Dispose(); } catch { }

                if (debounceCts != null)
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await Task.Delay(1500, debounceCts.Token);
                            Boolean shouldNotify = false;
                            lock (this._sync)
                            {
                                this._clients.RemoveAll(c => c.State != WebSocketState.Open);
                                if (this._clients.Count == 0 && this._lastReportedConnected)
                                {
                                    this._lastReportedConnected = false;
                                    shouldNotify = true;
                                }
                            }

                            if (shouldNotify)
                            {
                                this.ConnectionStatusChanged?.Invoke();
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            // Reconnected quickly during page navigation.
                        }
                    });
                }
            }
        }

        private void LoadConfig()
        {
            try
            {
                var configPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Logi", "McaAstro", "config.json");
                if (File.Exists(configPath))
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
                    if (doc.RootElement.TryGetProperty("baseUrl", out var urlProp) &&
                        !String.IsNullOrWhiteSpace(urlProp.GetString()))
                    {
                        this.BaseUrl = urlProp.GetString()!;
                    }
                }
            }
            catch (Exception ex)
            {
                PluginLog.Warning($"Could not read McaAstro config.json: {ex.Message}");
            }
        }
    }
}
