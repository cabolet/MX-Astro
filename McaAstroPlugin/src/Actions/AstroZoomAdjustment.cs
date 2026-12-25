/*
 * Project : MX-Astro (McaAstroPlugin)
 * File    : AstroZoomAdjustment.cs
 * Version : 00.001.026
 * Purpose : Connects the Logitech MX Dialpad to MCA-ASTRO chart zoom when a chart is open, and system volume otherwise.
 */
namespace Loupedeck.McaAstroPlugin.Actions
{
    using System;

    using Loupedeck.McaAstroPlugin.Services;

    public sealed class AstroZoomAdjustment : PluginDynamicAdjustment
    {
        private Int32 _zoomPercent = 100;

        public AstroZoomAdjustment()
            : base(displayName: "Chart Zoom / Vol", description: "Zooms an open MCA-ASTRO chart, or adjusts Windows volume when no chart is open", groupName: "MCA Astro", hasReset: true)
        {
        }

        protected override void ApplyAdjustment(String actionParameter, Int32 diff)
        {
            var hasChart = AstroBrowserBridge.Instance.HasActiveChartZoom;
            PluginLog.Info($"AstroZoomAdjustment.ApplyAdjustment diff={diff}, hasChart={hasChart}");
            if (hasChart)
            {
                this._zoomPercent = Math.Clamp(this._zoomPercent + (diff * 5), 50, 200);
                this.AdjustmentValueChanged();
                AstroBrowserBridge.Instance.QueueZoom(diff, reset: false);
            }
            else
            {
                AstroBrowserBridge.Instance.SendSystemVolume(diff, mute: false);
                this.AdjustmentValueChanged();
            }
        }

        protected override void RunCommand(String actionParameter)
        {
            if (AstroBrowserBridge.Instance.HasActiveChartZoom)
            {
                this._zoomPercent = 100;
                this.AdjustmentValueChanged();
                AstroBrowserBridge.Instance.QueueZoom(0, reset: true);
            }
            else
            {
                AstroBrowserBridge.Instance.SendSystemVolume(0, mute: true);
                this.AdjustmentValueChanged();
            }
        }

        protected override String GetAdjustmentValue(String actionParameter) =>
            AstroBrowserBridge.Instance.HasActiveChartZoom ? $"{this._zoomPercent}%" : "Vol";
    }
}
