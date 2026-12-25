# LIVE PROJECT STATUS — MX-Astro

- **Huidige Versie:** `v00.001.021`
- **Repository:** `MX-Astro` (`https://github.com/cabolet/MX-Astro.git`, lokaal `D:\GIT\GIT-PROJECTS\MX-LOGI\ASTRO`)
- **Doel:** Logitech MX Creative Keypad C# plugin (`McaAstroPlugin`) met virtueel 3x3 menusysteem en 2-weg WebSocket-koppeling naar `MCA-ASTRO` (`https://mca-astro.cabolet.net`), portable verpakt als `.lplug4`.

## Huidige Status
- `McaAstroPlugin` gebouwd (`v00.001.008`) met 9-slot virtueel menu (`Main`, `Horoscope`, `AdminTools`, `AI` + `Back` rechtsonder), aangepaste vector-iconen (`AstroTileRenderer.cs`), en loopback WebSocket-bridge (`ws://127.0.0.1:58765/ws`).
- `devmode` geactiveerd en plugin schoon geladen op het MX Creative Keypad zonder `!`-waarschuwingen.
- Portable pakket `dist\McaAstroPlugin.lplug4` verpakt en geverifieerd via `logiplugintool`.
- `mx_astro_bridge.js` toegevoegd aan `MCA_Shared` (`_Global_Layout.cshtml`).

## Volgende Stappen
1. Testen op het MX Creative Keypad in Logi Options+ (`Astro Slot 1`..`9` toewijzen aan de 9 toetsen).
2. GitHub remote `https://github.com/cabolet/MX-Astro.git` koppelen en pushen.
3. Nieuwe `MCA-ASTRO` deploy maken zodat `mca-astro.cabolet.net` de WebSocket-koppeling (`mx_astro_bridge.js`) live heeft.
