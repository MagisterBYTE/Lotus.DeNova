using SkiaSharp;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Screen ↔ world transform for the map surface.
    /// </summary>
    public sealed class MapViewport
    {
        public float Scale { get; private set; } = 1f;
        public float OffsetX { get; private set; }
        public float OffsetY { get; private set; }
        public float MinScale { get; set; } = 0.05f;
        public float MaxScale { get; set; } = 40f;

        public SKMatrix WorldToScreenMatrix =>
            SKMatrix.CreateScale(Scale, Scale).PostConcat(SKMatrix.CreateTranslation(OffsetX, OffsetY));

        public SKMatrix ScreenToWorldMatrix
        {
            get
            {
                WorldToScreenMatrix.TryInvert(out var inverted);
                return inverted;
            }
        }

        public void ScreenToWorld(float screenX, float screenY, out float worldX, out float worldY)
        {
            var p = ScreenToWorldMatrix.MapPoint(screenX, screenY);
            worldX = p.X;
            worldY = p.Y;
        }

        public void WorldToScreen(float worldX, float worldY, out float screenX, out float screenY)
        {
            var p = WorldToScreenMatrix.MapPoint(worldX, worldY);
            screenX = p.X;
            screenY = p.Y;
        }

        public void Pan(float dxScreen, float dyScreen)
        {
            OffsetX += dxScreen;
            OffsetY += dyScreen;
        }

        public void ZoomAt(float screenX, float screenY, float zoomFactor)
        {
            ScreenToWorld(screenX, screenY, out var worldX, out var worldY);
            var newScale = Math.Clamp(Scale * zoomFactor, MinScale, MaxScale);
            Scale = newScale;
            WorldToScreen(worldX, worldY, out var sx, out var sy);
            OffsetX += screenX - sx;
            OffsetY += screenY - sy;
        }

        public void FitToView(float viewWidth, float viewHeight, double mapWidth, double mapHeight, float padding = 16f)
        {
            if (viewWidth <= 1 || viewHeight <= 1 || mapWidth <= 0 || mapHeight <= 0)
                return;

            var availableW = viewWidth - padding * 2;
            var availableH = viewHeight - padding * 2;
            Scale = Math.Clamp(
                Math.Min(availableW / (float)mapWidth, availableH / (float)mapHeight),
                MinScale, MaxScale);
            OffsetX = (viewWidth - (float)mapWidth * Scale) * 0.5f;
            OffsetY = (viewHeight - (float)mapHeight * Scale) * 0.5f;
        }
    }
}
