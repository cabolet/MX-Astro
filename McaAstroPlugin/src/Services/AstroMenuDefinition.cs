/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroMenuDefinition.cs
 * Version : 00.001.006
 * Purpose : Defines the 3x3 MX Creative Keypad menu screens, icons, and routes for MCA-ASTRO.
 */
namespace Loupedeck.McaAstroPlugin.Services
{
    using System;
    using System.Collections.Generic;

    public enum MenuPageId
    {
        Main,
        Horoscope,
        HoroscopeRadix,
        AdminTools,
        Ai,
    }

    public enum AstroIconKind
    {
        None,
        Home,
        Kaballa,
        HoroscopeWheel,
        IChing,
        Tarot,
        About,
        AdminGear,
        AiNetwork,
        OpenBrowser,
        RadixSun,
        Planets,
        Aspects,
        AspectMatrix,
        ChartWheel,
        Biorhythm,
        SystemBars,
        Members,
        AiInput,
        AiFinetune,
        AiMerge,
        AiExport,
        AiChat,
        ServerStatus,
        BackArrow,
    }

    public sealed record AstroMenuItem(
        String Label,
        String UrlPath,
        MenuPageId? TargetSubmenu = null,
        String AccentHex = "#3b82f6",
        AstroIconKind Icon = AstroIconKind.None,
        Boolean IsBack = false,
        Boolean IsOpenBrowser = false,
        String ActionName = null);

    public static class AstroMenuDefinition
    {
        private static readonly IReadOnlyDictionary<MenuPageId, AstroMenuItem[]> Menus =
            new Dictionary<MenuPageId, AstroMenuItem[]>
            {
                [MenuPageId.Main] = new AstroMenuItem[9]
                {
                    new("Home", "/", null, "#38bdf8", AstroIconKind.Home),
                    new("Kaballa", "/FRAMESET/CONTENT/v2_045_XXX_Kaballa_Calc", null, "#a855f7", AstroIconKind.Kaballa),
                    new("Horoscope", "/frameset/content/horoscope?horoTab=Main", MenuPageId.Horoscope, "#f59e0b", AstroIconKind.HoroscopeWheel),
                    new("iChing", "/FRAMESET/CONTENT/iching", null, "#10b981", AstroIconKind.IChing),
                    new("Tarot", "/FRAMESET/CONTENT/tarot", null, "#ec4899", AstroIconKind.Tarot),
                    new("About", "/FRAMESET/CONTENT/AboutUs", null, "#94a3b8", AstroIconKind.About),
                    new("Admin Tools", "/FRAMESET/CONTENT/ADMINTOOLS/Admintools", MenuPageId.AdminTools, "#ef4444", AstroIconKind.AdminGear),
                    new("AI", "/AI/Index", MenuPageId.Ai, "#06b6d4", AstroIconKind.AiNetwork),
                    new("Open Astro", "/", null, "#22c55e", AstroIconKind.OpenBrowser, IsOpenBrowser: true),
                },
                [MenuPageId.Horoscope] = new AstroMenuItem[9]
                {
                    new("Radix", "/RADIX/Calculate", null, "#f59e0b", AstroIconKind.RadixSun),
                    new("Planets", "/PLANETS/Planets", null, "#f59e0b", AstroIconKind.Planets),
                    new("Aspects", "/ASPECTS/Aspects", null, "#f59e0b", AstroIconKind.Aspects),
                    new("Matrix", "/ASPECTS/AspectMatrix", null, "#f59e0b", AstroIconKind.AspectMatrix),
                    new("Chart", "/HOROSCOPE/Chart_Wrapper", null, "#f59e0b", AstroIconKind.ChartWheel),
                    new("Horoscope", "/HOROSCOPE/Horoscope?horoTab=Radix", MenuPageId.HoroscopeRadix, "#f59e0b", AstroIconKind.HoroscopeWheel),
                    new("Biorhythm", "/BIORHYTHM/Biorhythm", null, "#f59e0b", AstroIconKind.Biorhythm),
                    null,
                    new("Back", null, null, "#94a3b8", AstroIconKind.BackArrow, IsBack: true),
                },
                [MenuPageId.HoroscopeRadix] = new AstroMenuItem[9]
                {
                    new("Radix", "/HOROSCOPE/Horoscope?horoTab=Radix", null, "#f59e0b", AstroIconKind.RadixSun),
                    new("Progress\nYear", "/CALENDAR/ProgressionCalculator?horoTab=ProgressYear", null, "#f59e0b", AstroIconKind.SystemBars),
                    new("Progress\nDay", "/HOROSCOPE/Horoscope?horoTab=ProgressDay", null, "#f59e0b", AstroIconKind.Planets),
                    new("Interpre-\ntation", "/HOROSCOPE/Horoscope?horoTab=Explanation", null, "#f59e0b", AstroIconKind.About),
                    new("Chart", "/HOROSCOPE/Horoscope?horoTab=Radix", null, "#38bdf8", AstroIconKind.ChartWheel, ActionName: "openChart"),
                    new("Progres-\nsions", "/HOROSCOPE/Horoscope?horoTab=Radix", null, "#06b6d4", AstroIconKind.AspectMatrix, ActionName: "openProgressions"),
                    new("Progress\nChart", "/HOROSCOPE/Horoscope?horoTab=Radix", null, "#22c55e", AstroIconKind.HoroscopeWheel, ActionName: "openProgressionChart"),
                    new("Close\nPopups", null, null, "#ef4444", AstroIconKind.BackArrow, ActionName: "closeAllPopups"),
                    new("Back", null, null, "#94a3b8", AstroIconKind.BackArrow, IsBack: true),
                },
                [MenuPageId.AdminTools] = new AstroMenuItem[9]
                {
                    new("Kaballa", "/FRAMESET/CONTENT/ADMINTOOLS/Kaballa", null, "#ef4444", AstroIconKind.Kaballa),
                    new("System", "/FRAMESET/CONTENT/ADMINTOOLS/System", null, "#ef4444", AstroIconKind.SystemBars),
                    new("Astro", "/FRAMESET/CONTENT/ADMINTOOLS/Astro", null, "#ef4444", AstroIconKind.HoroscopeWheel),
                    new("Tarot", "/FRAMESET/CONTENT/ADMINTOOLS/Tarot", null, "#ef4444", AstroIconKind.Tarot),
                    new("Radix", "/FRAMESET/CONTENT/ADMINTOOLS/Radix", null, "#ef4444", AstroIconKind.RadixSun),
                    new("iChing", "/FRAMESET/CONTENT/ADMINTOOLS/iChing", null, "#ef4444", AstroIconKind.IChing),
                    new("Members", "/FRAMESET/CONTENT/ADMINTOOLS/Members", null, "#ef4444", AstroIconKind.Members),
                    null,
                    new("Back", null, null, "#94a3b8", AstroIconKind.BackArrow, IsBack: true),
                },
                [MenuPageId.Ai] = new AstroMenuItem[9]
                {
                    new("Input", "/AI/Index?step=input", null, "#06b6d4", AstroIconKind.AiInput),
                    new("Finetune", "/AI/Index?step=finetune", null, "#06b6d4", AstroIconKind.AiFinetune),
                    new("Merge", "/AI/Index?step=merge", null, "#06b6d4", AstroIconKind.AiMerge),
                    new("Export", "/AI/Index?step=export", null, "#06b6d4", AstroIconKind.AiExport),
                    new("Chat", "/AI/Chat", null, "#06b6d4", AstroIconKind.AiChat),
                    new("Status", "/AI/ServerStatus", null, "#06b6d4", AstroIconKind.ServerStatus),
                    null,
                    null,
                    new("Back", null, null, "#94a3b8", AstroIconKind.BackArrow, IsBack: true),
                },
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
