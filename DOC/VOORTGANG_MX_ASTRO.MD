# Voortgangsdocumentatie MX-Astro

## 2026-12-25
### 1. Projectopzet & Architectuur (`v00.001.001`)
- `LogiPluginTool` (`6.5.0.3944`) geïnstalleerd en `McaAstroPlugin` (`net10.0`, `LogiPluginApi 6.*`) gegenereerd in `D:\GIT\GIT-PROJECTS\MX-LOGI\ASTRO\McaAstroPlugin`.
- `AGENTS.md`, `LIVE_PROJECT_STATUS.md` en `build_version.txt` (startend bij `00.001.001`) ingericht.
- Architectuur vastgelegd: 9 dynamische LCD-knoppen (virtuele schermen voor `Main`, `Horoscope`, `AdminTools`, `AI` + `Back` rechtsonder) + lokale loopback WebSocket-bridge (`ws://127.0.0.1:58765/ws`) + portable `.lplug4` bundel voor gebruik in Den Haag en Ouge.
