/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroTileRenderer.cs
 * Version : 00.001.006
 * Purpose : Renders crisp vector-style icons, accent bars, and labels onto MX Creative Keypad tiles.
 */
namespace Loupedeck.McaAstroPlugin.Helpers
{
    using System;
    using Loupedeck.McaAstroPlugin.Services;

    public static class AstroTileRenderer
    {
        public static BitmapImage RenderTile(AstroMenuItem item, PluginImageSize imageSize, Boolean isBrowserConnected)
        {
            using var bb = new BitmapBuilder(imageSize);
            var w = bb.Width;
            var h = bb.Height;

            // Dark navy MCA-ASTRO base background
            bb.Clear(new BitmapColor(11, 30, 54));

            if (item == null)
            {
                bb.DrawRectangle(2, 2, w - 4, h - 4, new BitmapColor(24, 52, 88));
                return bb.ToImage();
            }

            var accent = ParseHexColor(item.AccentHex);
            var softCard = new BitmapColor(17, 42, 74);
            bb.FillRectangle(2, 2, w - 4, h - 4, softCard);
            bb.FillRectangle(0, 0, w, Math.Max(4, h / 16), accent);

            // Connection status indicator on Open Astro tile
            if (item.IsOpenBrowser)
            {
                var statusColor = isBrowserConnected
                    ? new BitmapColor(34, 197, 94)
                    : new BitmapColor(239, 68, 68);
                bb.FillCircle(w - 11, 13, Math.Max(4, w / 20), statusColor);
            }

            // Submenu indicator dot in top-right corner
            if (item.TargetSubmenu.HasValue)
            {
                bb.FillCircle(w - 10, 12, 3, accent);
            }

            // Draw icon in upper half
            var cx = w / 2f;
            var cy = h * 0.37f;
            var r = Math.Max(10f, Math.Min(w, h) * 0.19f);
            DrawIcon(bb, item.Icon, cx, cy, r, accent, BitmapColor.White);

            // Draw label in lower band
            var textY = (Int32)(h * 0.60f);
            var textH = h - textY - 4;
            var fontSize = Math.Max(11, (Int32)(h * 0.15f));
            var textColor = item.IsBack ? new BitmapColor(226, 232, 240) : BitmapColor.White;
            bb.DrawText(item.Label, 4, textY, w - 8, textH, textColor, fontSize, 0, 0, null);

            return bb.ToImage();
        }

        private static void DrawIcon(BitmapBuilder bb, AstroIconKind icon, Single cx, Single cy, Single r, BitmapColor accent, BitmapColor white)
        {
            const Single stroke = 2.2f;
            switch (icon)
            {
                case AstroIconKind.Home:
                    bb.DrawLine(cx - r, cy, cx, cy - r, accent, stroke);
                    bb.DrawLine(cx, cy - r, cx + r, cy, accent, stroke);
                    bb.DrawRectangle((Int32)(cx - r * 0.65f), (Int32)cy, (Int32)(r * 1.3f), (Int32)(r * 0.85f), white);
                    bb.FillRectangle((Int32)(cx - r * 0.2f), (Int32)(cy + r * 0.3f), (Int32)(r * 0.4f), (Int32)(r * 0.55f), accent);
                    break;

                case AstroIconKind.Kaballa:
                    // Hexagram / Star of David
                    bb.DrawLine(cx, cy - r, cx - r * 0.86f, cy + r * 0.5f, accent, stroke);
                    bb.DrawLine(cx - r * 0.86f, cy + r * 0.5f, cx + r * 0.86f, cy + r * 0.5f, accent, stroke);
                    bb.DrawLine(cx + r * 0.86f, cy + r * 0.5f, cx, cy - r, accent, stroke);
                    bb.DrawLine(cx, cy + r, cx - r * 0.86f, cy - r * 0.5f, white, stroke);
                    bb.DrawLine(cx - r * 0.86f, cy - r * 0.5f, cx + r * 0.86f, cy - r * 0.5f, white, stroke);
                    bb.DrawLine(cx + r * 0.86f, cy - r * 0.5f, cx, cy + r, white, stroke);
                    break;

                case AstroIconKind.HoroscopeWheel:
                case AstroIconKind.ChartWheel:
                    bb.DrawCircle(cx, cy, r, accent);
                    bb.DrawCircle(cx, cy, r * 0.55f, white);
                    bb.DrawLine(cx - r, cy, cx + r, cy, accent, 1.5f);
                    bb.DrawLine(cx, cy - r, cx, cy + r, accent, 1.5f);
                    bb.FillCircle(cx, cy, 3f, white);
                    break;

                case AstroIconKind.IChing:
                    // 3 hexagram/trigram bars
                    bb.DrawLine(cx - r * 0.85f, cy - r * 0.6f, cx + r * 0.85f, cy - r * 0.6f, accent, 3f);
                    bb.DrawLine(cx - r * 0.85f, cy, cx - r * 0.15f, cy, white, 3f);
                    bb.DrawLine(cx + r * 0.15f, cy, cx + r * 0.85f, cy, white, 3f);
                    bb.DrawLine(cx - r * 0.85f, cy + r * 0.6f, cx + r * 0.85f, cy + r * 0.6f, accent, 3f);
                    break;

                case AstroIconKind.Tarot:
                    bb.DrawRectangle((Int32)(cx - r * 0.65f), (Int32)(cy - r), (Int32)(r * 1.3f), (Int32)(r * 2.0f), accent);
                    bb.DrawLine(cx, cy - r * 0.55f, cx, cy + r * 0.55f, white, stroke);
                    bb.DrawLine(cx - r * 0.4f, cy, cx + r * 0.4f, cy, white, stroke);
                    bb.FillCircle(cx, cy, 3f, accent);
                    break;

                case AstroIconKind.About:
                    bb.DrawCircle(cx, cy, r * 0.9f, accent);
                    bb.FillCircle(cx, cy - r * 0.35f, 2.5f, white);
                    bb.DrawLine(cx, cy - r * 0.05f, cx, cy + r * 0.45f, white, 3f);
                    break;

                case AstroIconKind.AdminGear:
                    bb.DrawCircle(cx, cy, r * 0.6f, accent);
                    bb.FillCircle(cx, cy, r * 0.25f, new BitmapColor(17, 42, 74));
                    for (var a = 0; a < 8; a++)
                    {
                        var rad = a * MathF.PI / 4f;
                        bb.DrawLine(
                            cx + MathF.Cos(rad) * r * 0.58f,
                            cy + MathF.Sin(rad) * r * 0.58f,
                            cx + MathF.Cos(rad) * r * 0.95f,
                            cy + MathF.Sin(rad) * r * 0.95f,
                            white,
                            2.5f);
                    }
                    break;

                case AstroIconKind.AiNetwork:
                    bb.DrawLine(cx - r * 0.7f, cy - r * 0.5f, cx + r * 0.7f, cy, white, 1.8f);
                    bb.DrawLine(cx - r * 0.7f, cy + r * 0.5f, cx + r * 0.7f, cy, white, 1.8f);
                    bb.DrawLine(cx - r * 0.7f, cy - r * 0.5f, cx - r * 0.7f, cy + r * 0.5f, accent, 1.8f);
                    bb.FillCircle(cx - r * 0.7f, cy - r * 0.5f, 4f, accent);
                    bb.FillCircle(cx - r * 0.7f, cy + r * 0.5f, 4f, accent);
                    bb.FillCircle(cx + r * 0.7f, cy, 4.5f, white);
                    break;

                case AstroIconKind.OpenBrowser:
                    bb.DrawCircle(cx, cy, r * 0.9f, accent);
                    bb.DrawLine(cx - r * 0.9f, cy, cx + r * 0.9f, cy, white, 1.5f);
                    bb.DrawLine(cx, cy - r * 0.9f, cx, cy + r * 0.9f, white, 1.5f);
                    break;

                case AstroIconKind.RadixSun:
                    bb.DrawCircle(cx, cy, r * 0.85f, accent);
                    bb.FillCircle(cx, cy, r * 0.25f, white);
                    break;

                case AstroIconKind.Planets:
                    bb.FillCircle(cx, cy, r * 0.45f, accent);
                    bb.DrawLine(cx - r, cy + r * 0.35f, cx + r, cy - r * 0.35f, white, 2.5f);
                    break;

                case AstroIconKind.Aspects:
                    bb.DrawLine(cx, cy - r * 0.8f, cx - r * 0.8f, cy + r * 0.7f, accent, stroke);
                    bb.DrawLine(cx - r * 0.8f, cy + r * 0.7f, cx + r * 0.8f, cy + r * 0.7f, accent, stroke);
                    bb.DrawLine(cx + r * 0.8f, cy + r * 0.7f, cx, cy - r * 0.8f, accent, stroke);
                    break;

                case AstroIconKind.AspectMatrix:
                    var size = (Int32)(r * 1.6f);
                    var sx = (Int32)(cx - r * 0.8f);
                    var sy = (Int32)(cy - r * 0.8f);
                    bb.DrawRectangle(sx, sy, size, size, accent);
                    bb.DrawLine(sx + size / 2f, sy, sx + size / 2f, sy + size, white, 1.5f);
                    bb.DrawLine(sx, sy + size / 2f, sx + size, sy + size / 2f, white, 1.5f);
                    break;

                case AstroIconKind.Biorhythm:
                    bb.DrawLine(cx - r, cy, cx - r * 0.5f, cy - r * 0.7f, accent, stroke);
                    bb.DrawLine(cx - r * 0.5f, cy - r * 0.7f, cx, cy, accent, stroke);
                    bb.DrawLine(cx, cy, cx + r * 0.5f, cy + r * 0.7f, white, stroke);
                    bb.DrawLine(cx + r * 0.5f, cy + r * 0.7f, cx + r, cy, white, stroke);
                    break;

                case AstroIconKind.SystemBars:
                case AstroIconKind.ServerStatus:
                    bb.FillRectangle((Int32)(cx - r * 0.75f), (Int32)cy, (Int32)(r * 0.35f), (Int32)(r * 0.8f), accent);
                    bb.FillRectangle((Int32)(cx - r * 0.18f), (Int32)(cy - r * 0.5f), (Int32)(r * 0.35f), (Int32)(r * 1.3f), white);
                    bb.FillRectangle((Int32)(cx + r * 0.4f), (Int32)(cy - r * 0.85f), (Int32)(r * 0.35f), (Int32)(r * 1.65f), accent);
                    break;

                case AstroIconKind.Members:
                    bb.FillCircle(cx, cy - r * 0.35f, r * 0.32f, accent);
                    bb.DrawArc((Int32)cx, (Int32)(cy + r * 0.55f), (Int32)(r * 0.65f), 180f, 360f, white, stroke);
                    break;

                case AstroIconKind.AiInput:
                case AstroIconKind.AiExport:
                    bb.DrawRectangle((Int32)(cx - r * 0.7f), (Int32)(cy - r * 0.7f), (Int32)(r * 1.4f), (Int32)(r * 1.4f), accent);
                    bb.DrawLine(cx, cy - r * 0.35f, cx, cy + r * 0.35f, white, stroke);
                    bb.DrawLine(cx - r * 0.35f, cy, cx + r * 0.35f, cy, white, stroke);
                    break;

                case AstroIconKind.AiFinetune:
                case AstroIconKind.AiMerge:
                    bb.DrawCircle(cx - r * 0.35f, cy, r * 0.5f, accent);
                    bb.DrawCircle(cx + r * 0.35f, cy, r * 0.5f, white);
                    break;

                case AstroIconKind.AiChat:
                    bb.DrawRectangle((Int32)(cx - r * 0.8f), (Int32)(cy - r * 0.6f), (Int32)(r * 1.6f), (Int32)(r * 1.1f), accent);
                    bb.DrawLine(cx - r * 0.4f, cy - r * 0.1f, cx + r * 0.4f, cy - r * 0.1f, white, 2f);
                    bb.DrawLine(cx - r * 0.4f, cy + r * 0.2f, cx + r * 0.1f, cy + r * 0.2f, white, 2f);
                    break;

                case AstroIconKind.BackArrow:
                    bb.DrawLine(cx + r * 0.75f, cy, cx - r * 0.75f, cy, white, 3f);
                    bb.DrawLine(cx - r * 0.75f, cy, cx - r * 0.2f, cy - r * 0.55f, accent, 3f);
                    bb.DrawLine(cx - r * 0.75f, cy, cx - r * 0.2f, cy + r * 0.55f, accent, 3f);
                    break;
            }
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
