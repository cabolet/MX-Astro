/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroKeypadSlotCommand.cs
 * Version : 00.001.001
 * Purpose : Exposes 9 dynamic 3x3 keypad slot commands that render and execute the active MCA-ASTRO menu.
 */
namespace Loupedeck.McaAstroPlugin.Actions
{
    using System;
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
        }

        private void OnBridgeStateChanged()
        {
            this.ActionImageChanged();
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
            var slotIndex = ParseSlotIndex(actionParameter);
            var item = slotIndex >= 0
                ? AstroMenuDefinition.GetSlot(AstroBrowserBridge.Instance.CurrentMenu, slotIndex)
                : null;

            using var bitmapBuilder = new BitmapBuilder(imageSize);
            bitmapBuilder.Clear(new BitmapColor(11, 30, 54)); // #0b1e36 header theme

            if (item == null)
            {
                return bitmapBuilder.ToImage();
            }

            var accent = ParseHexColor(item.AccentHex);
            bitmapBuilder.FillRectangle(0, 0, bitmapBuilder.Width, 6, accent);

            if (item.IsOpenBrowser)
            {
                var statusColor = AstroBrowserBridge.Instance.IsBrowserConnected
                    ? new BitmapColor(34, 197, 94)
                    : new BitmapColor(239, 68, 68);
                bitmapBuilder.FillCircle(bitmapBuilder.Width - 14, 16, 5, statusColor);
            }

            var textColor = item.IsBack ? new BitmapColor(226, 232, 240) : BitmapColor.White;
            bitmapBuilder.DrawText(item.Label, 6, 12, bitmapBuilder.Width - 12, bitmapBuilder.Height - 18, textColor, 15, 0, 0);

            return bitmapBuilder.ToImage();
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

        private static BitmapColor ParseHexColor(String hex)
        {
            if (String.IsNullOrWhiteSpace(hex))
            {
                return new BitmapColor(59, 130, 246);
            }

            var clean = hex.TrimStart('#');
            if (clean.Length == 6 &&
                Byte.TryParse(clean.AsSpan(0, 2), System.Globalization.NumberStyles.HexNumber, null, out var r) &&
                Byte.TryParse(clean.AsSpan(2, 2), System.Globalization.NumberStyles.HexNumber, null, out var g) &&
                Byte.TryParse(clean.AsSpan(4, 2), System.Globalization.NumberStyles.HexNumber, null, out var b))
            {
                return new BitmapColor(r, g, b);
            }

            return new BitmapColor(59, 130, 246);
        }
    }
}
