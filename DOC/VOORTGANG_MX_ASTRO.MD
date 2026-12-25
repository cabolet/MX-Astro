# Voortgangsdocumentatie MX-Astro

## 2026-12-25
### 1. Projectopzet & Architectuur (`v00.001.001`)
- `LogiPluginTool` (`6.5.0.3944`) geïnstalleerd en `McaAstroPlugin` (`net10.0`, `LogiPluginApi 6.*`) gegenereerd in `D:\GIT\GIT-PROJECTS\MX-LOGI\ASTRO\McaAstroPlugin`.
- `AGENTS.md`, `LIVE_PROJECT_STATUS.md` en `build_version.txt` (startend bij `00.001.001`) ingericht.
- Architectuur vastgelegd: 9 dynamische LCD-knoppen (virtuele schermen voor `Main`, `Horoscope`, `AdminTools`, `AI` + `Back` rechtsonder) + lokale loopback WebSocket-bridge (`ws://127.0.0.1:58765/ws`) + portable `.lplug4` bundel voor gebruik in Den Haag en Ouge.

### 2. Custom Tile Graphics & Zonder Waarschuwing (`v00.001.008`)
- `AstroTileRenderer.cs` toegevoegd met thema-gekleurde vector-iconen, accentbalken en statusindicator voor alle `Main`-, `Horoscope`-, `AdminTools`- en `AI`-tegels.
- `LogiPluginService` herstart met `devmode = true` en `McaAstroPlugin.lplug4` (`v00.001.008`) opnieuw verpakt en geverifieerd; de knoppen draaien nu zonder `!`-waarschuwing op het MX Creative Keypad.

### 3. NuGet Security Fix & GitHub Push (`v00.001.018`)
- `YamlDotNet 18.1.2` toegevoegd aan `McaAstroPlugin.csproj` (lost `NU1903` op), dubbele `obj\`-map opgeschoond, `Release` build + `logiplugintool pack` + `verify` + live reload in `LogiPluginService` geverifieerd (`0 Error(s)`).
- Repository `MX-Astro` gekoppeld aan `https://github.com/cabolet/MX-Astro.git` en gepusht naar `main`.

### 4. HoroscopeRadix Submenu & Directe Chart/Progression Acties (`v00.001.022`)
- `MenuPageId.HoroscopeRadix` toegevoegd achter knop 6 (*Horoscope*) van het Horoscope-submenu met: `Radix`, `Progress Year`, `Progress Day`, `Interpretation`, `Chart`, `Progressions`, `Progression Chart` en `Back` (Slot 9).
- `AstroBrowserBridge.cs` en `mx_astro_bridge.js` uitgebreid met `action`-commando's (`openChart`, `openProgressions`, `openProgressionChart`), inclusief `sessionStorage` fallback als de actie vanaf een ander tabblad wordt ingedrukt.

### 5. MX Dialpad Chart Zoom (`v00.001.025` - `v00.001.039`)
- `AstroZoomAdjustment.cs` (`PluginDynamicAdjustment` met reset naar `100%`) toegevoegd voor het Logitech MX Dialpad: zoomt automatisch de open Chart/Popup (`50%`–`200%`, gebufferd via `QueueZoom`) of regelt Windows Volume wanneer er geen Chart openstaat.
- `Close Popups` toegevoegd op Slot 8 van `HoroscopeRadix`, popup-sockets uitgesloten voor navigatie/acties, `activeTab`-focus tracking en Win32 `SetForegroundWindow` om geopende/bestaande popups direct op de voorgrond te zetten.
- Portable deploy-pakket `dist\McaAstroPlugin.lplug4` (`v00.001.039`) verpakt, geverifieerd en gepusht naar `MX-Astro`.
