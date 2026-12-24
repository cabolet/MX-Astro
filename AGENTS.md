# MX-Astro — Project Instructies (`AGENTS.md`)

Dit project is de **Logitech MX Creative Keypad / Console C# plugin** (`McaAstroPlugin`) voor `MCA-ASTRO` (`https://mca-astro.cabolet.net`).

---

## 1. Verplichte Standaarden
- **LCM Standaard:** @[LCM Standaard](C:/Users/mike/.gemini/LCM_AGENTS.md)
- **Conversatie:** Altijd in het **Nederlands**; code, identifiers, commando's en commit-titels in het **Engels**.
- **Bestandscodering:** Alle `.cs`, `.csproj`, `.yaml`, `.json`, `.md` en `.ps1` bestanden worden opgeslagen als **UTF-8 met BOM** (`CRLF`).

---

## 2. Versiebeheer & Git (`MX-Astro`)
- **Versiebestand:** `build_version.txt` in de hoofdmap (`D:\GIT\GIT-PROJECTS\MX-LOGI\ASTRO\build_version.txt`).
- **Startnummer (Alpha/Dev):** **`00.001.001`** (`XX.YYY.ZZZ`).
- **Automatische ophoging:** Bij elke build verhoogt het MSBuild-target `IncrementBuildVersion` in `McaAstroPlugin\src\McaAstroPlugin.csproj` het buildnummer met `+1` en schrijft `AssemblyMetadata` (`BuildVersion` en `BuildDateTime`).
- **Header in codefiles:** Elke gegenereerde of aangepaste codefile krijgt `Version : XX.YYY.ZZZ` in de header-commentaarblokken.
- **Git Commit & Push:** Bij elke deploy/package (`.lplug4`) wordt een Git commit + push uitgevoerd op repository **`MX-Astro`** met het actuele versienummer uit `build_version.txt` in de titel: `vXX.YYY.ZZZ - <korte omschrijving>`.

---

## 3. Architectuur & Portable Packaging (Ouge / Den Haag)
- **Plugin:** `LogiPluginApi` 6.x (`net10.0`), project in `McaAstroPlugin\src\McaAstroPlugin.csproj`.
- **Virtueel 3x3 Keypad Menu:** 9 dynamische slots (`Slot 1`..`Slot 9`) met staat-gebaseerde submenu's (`Main`, `Horoscope`, `AdminTools`, `AI`) en `Slot 9` rechtsonder als `Back` op submenu's.
- **Browser Bridge:** Lokale loopback WebSocket server op `ws://127.0.0.1:58765/ws` zodat navigatie altijd in het **actieve browsertabblad** plaatsvindt (2-weg sync met `MCA-ASTRO`).
- **Portable Deploy (`.lplug4`):** Verpakt via `logiplugintool pack` naar `dist\McaAstroPlugin.lplug4` zodat de plugin met 1 dubbelklik onder Logi Options+ op elke Windows-PC (zoals in Ouge) te installeren is.
