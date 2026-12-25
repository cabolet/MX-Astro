/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroZoomAdjustment.cs
 * Version : 00.001.023
 * Purpose : Connects the Logitech MX Dialpad rotation & press to MCA-ASTRO chart zoom.
 */
namespace Loupedeck.McaAstroPlugin.Actions
{
    using System;

    using Loupedeck.McaAstroPlugin.Services;

    public sealed class AstroZoomAdjustment : PluginDynamicAdjustment
    {
        private Int32 _zoomPercent = 100;

        public AstroZoomAdjustment()
            : base(displayName: "Chart Zoom", description: "Zooms the active MCA-ASTRO horoscope chart", groupName: "MCA Astro", hasReset: true)
        {
        }

        protected override void ApplyAdjustment(String actionParameter, Int32 diff)
        {
            this._zoomPercent = Math.Clamp(this._zoomPercent + (diff * 5), 50, 200);
            this.AdjustmentValueChanged();
            _ = AstroBrowserBridge.Instance.BroadcastZoomAsync(diff, reset: false);
        }

        protected override void RunCommand(String actionParameter)
        {
            this._zoomPercent = 100;
            this.AdjustmentValueChanged();
            _ = AstroBrowserBridge.Instance.BroadcastZoomAsync(0, reset: true);
        }

        protected override String GetAdjustmentValue(String actionParameter) => $"{this._zoomPercent}%";
    }
}
