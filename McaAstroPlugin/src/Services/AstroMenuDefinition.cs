/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroMenuDefinition.cs
 * Version : 00.001.001
 * Purpose : Defines the 3x3 MX Creative Keypad menu screens and routes for MCA-ASTRO.
 */
namespace Loupedeck.McaAstroPlugin.Services
{
    using System;
    using System.Collections.Generic;

    public enum MenuPageId
    {
        Main,
        Horoscope,
        AdminTools,
        Ai
    }

    public sealed record AstroMenuItem(
        String Label,
        String UrlPath,
        MenuPageId? TargetSubmenu = null,
        String AccentHex = "#3b82f6",
        Boolean IsBack = false,
        Boolean IsOpenBrowser = false);

    public static class AstroMenuDefinition
    {
        private static readonly IReadOnlyDictionary<MenuPageId, AstroMenuItem[]> Menus =
            new Dictionary<MenuPageId, AstroMenuItem[]>
            {
                [MenuPageId.Main] = new AstroMenuItem[9]
                {
                    new("Home", "/", null, "#38bdf8"),
                    new("Kaballa", "/FRAMESET/CONTENT/v2_045_XXX_Kaballa_Calc", null, "#a855f7"),
                    new("Horoscope", "/FRAMESET/CONTENT/HoroscopeRadix?horoTab=Main", MenuPageId.Horoscope, "#f59e0b"),
                    new("iChing", "/FRAMESET/CONTENT/iching", null, "#10b981"),
                    new("Tarot", "/FRAMESET/CONTENT/tarot", null, "#ec4899"),
                    new("About", "/FRAMESET/CONTENT/AboutUs", null, "#64748b"),
                    new("Admin\nTools", "/FRAMESET/CONTENT/ADMINTOOLS/Admintools", MenuPageId.AdminTools, "#ef4444"),
                    new("AI", "/AI/Index", MenuPageId.Ai, "#06b6d4"),
                    new("Open\nAstro", "/", null, "#22c55e", IsOpenBrowser: true)
                },
                [MenuPageId.Horoscope] = new AstroMenuItem[9]
                {
                    new("Radix", "/RADIX/Calculate", null, "#f59e0b"),
                    new("Planets", "/PLANETS/Planets", null, "#f59e0b"),
                    new("Aspects", "/ASPECTS/Aspects", null, "#f59e0b"),
                    new("Aspect\nMatrix", "/ASPECTS/AspectMatrix", null, "#f59e0b"),
                    new("Chart", "/HOROSCOPE/Chart_Wrapper", null, "#f59e0b"),
                    new("Horoscope", "/HOROSCOPE/Horoscope?horoTab=Radix", null, "#f59e0b"),
                    new("Biorhythm", "/BIORHYTHM/Biorhythm", null, "#f59e0b"),
                    null,
                    new("Back", null, null, "#94a3b8", IsBack: true)
                },
                [MenuPageId.AdminTools] = new AstroMenuItem[9]
                {
                    new("Kaballa", "/FRAMESET/CONTENT/ADMINTOOLS/Kaballa", null, "#ef4444"),
                    new("System", "/FRAMESET/CONTENT/ADMINTOOLS/System", null, "#ef4444"),
                    new("Astro", "/FRAMESET/CONTENT/ADMINTOOLS/Astro", null, "#ef4444"),
                    new("Tarot", "/FRAMESET/CONTENT/ADMINTOOLS/Tarot", null, "#ef4444"),
                    new("Radix", "/FRAMESET/CONTENT/ADMINTOOLS/Radix", null, "#ef4444"),
                    new("iChing", "/FRAMESET/CONTENT/ADMINTOOLS/iChing", null, "#ef4444"),
                    new("Members", "/FRAMESET/CONTENT/ADMINTOOLS/Members", null, "#ef4444"),
                    null,
                    new("Back", null, null, "#94a3b8", IsBack: true)
                },
                [MenuPageId.Ai] = new AstroMenuItem[9]
                {
                    new("Input", "/AI/Index?step=input", null, "#06b6d4"),
                    new("Finetune", "/AI/Index?step=finetune", null, "#06b6d4"),
                    new("Merge", "/AI/Index?step=merge", null, "#06b6d4"),
                    new("Export", "/AI/Index?step=export", null, "#06b6d4"),
                    new("Chat", "/AI/Chat", null, "#06b6d4"),
                    new("Server\nStatus", "/AI/ServerStatus", null, "#06b6d4"),
                    null,
                    null,
                    new("Back", null, null, "#94a3b8", IsBack: true)
                }
            };

        public static AstroMenuItem GetSlot(MenuPageId menuId, Int32 slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= 9)
            {
                return null;
            }

            return Menus.TryGetValue(menuId, out var items) ? items[slotIndex] : null;
        }
    }
}
