/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroKeypadSlotCommand.cs
 * Version : 00.001.006
 * Purpose : Exposes 9 dynamic 3x3 keypad slot commands that render and execute the active MCA-ASTRO menu.
 */
namespace Loupedeck.McaAstroPlugin.Actions
{
    using System;

    using Loupedeck.McaAstroPlugin.Helpers;
    using Loupedeck.McaAstroPlugin.Services;

    public sealed class AstroKeypadSlotCommand : PluginDynamicCommand
    {
        public AstroKeypadSlotCommand()
            : base()
        {
            for (var i = 1; i <= 9; i++)
            {
                this.AddParameter($"slot{i}", $"Astro Slot {i}", "MCA Astro");
            }

            AstroBrowserBridge.Instance.StateChanged += this.OnBridgeStateChanged;
            AstroBrowserBridge.Instance.ConnectionStatusChanged += this.OnConnectionStatusChanged;
        }

        private void OnBridgeStateChanged()
        {
            this.ActionImageChanged();
        }

        private void OnConnectionStatusChanged()
        {
            if (AstroBrowserBridge.Instance.CurrentMenu == MenuPageId.Main)
            {
                this.ActionImageChanged("slot9");
            }
        }

        protected override void RunCommand(String actionParameter)
        {
            var slotIndex = ParseSlotIndex(actionParameter);
            if (slotIndex >= 0)
            {
                AstroBrowserBridge.Instance.HandleSlotPress(slotIndex);
            }
        }

        protected override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize)
        {
            var slotIndex = ParseSlotIndex(actionParameter);
            if (slotIndex < 0)
            {
                return String.Empty;
            }

            var item = AstroMenuDefinition.GetSlot(AstroBrowserBridge.Instance.CurrentMenu, slotIndex);
            return item?.Label ?? String.Empty;
        }

        protected override BitmapImage GetCommandImage(String actionParameter, PluginImageSize imageSize)
        {
            try
            {
                var slotIndex = ParseSlotIndex(actionParameter);
                var item = slotIndex >= 0
                    ? AstroMenuDefinition.GetSlot(AstroBrowserBridge.Instance.CurrentMenu, slotIndex)
                    : null;

                return AstroTileRenderer.RenderTile(item, imageSize, AstroBrowserBridge.Instance.IsBrowserConnected);
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, $"GetCommandImage failed for {actionParameter}");
                using var fallback = new BitmapBuilder(imageSize);
                fallback.Clear(new BitmapColor(11, 30, 54));
                return fallback.ToImage();
            }
        }

        private static Int32 ParseSlotIndex(String actionParameter)
        {
            if (String.IsNullOrEmpty(actionParameter) || !actionParameter.StartsWith("slot", StringComparison.OrdinalIgnoreCase))
            {
                return -1;
            }

            return Int32.TryParse(actionParameter.AsSpan(4), out var slotNumber) && slotNumber >= 1 && slotNumber <= 9
                ? slotNumber - 1
                : -1;
        }
    }
}
