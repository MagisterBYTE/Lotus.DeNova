using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Акварель» (<c>watercolor</c>).
    /// Параметры взяты из <c>watercolor.json</c>.
    /// </summary>
    public static class MapStyleWatercolor
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.WatercolorId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Акварель».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 0.6f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray
            };

            var lakes = new MapStyleArea(Id + ".lakes")
            {
                Name = "Lakes",
                Group = Id,
                Opacity = 0.5f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(166, 193, 253, 128),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(95, 121, 157, 128),
                    Width = 0.7f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(46, 137, 194, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.45f,
                BlurRadius = 2f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(86, 86, 109, 153),
                    Width = 1f,
                    Opacity = 0.6f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [3f, 3f],
                    Cap = TMapLineCap.Butt
                }
            };

            var provinces = new MapStyleArea(Id + ".provinces")
            {
                Name = "Provinces",
                Group = Id,
                Opacity = 0.7f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(86, 86, 109, 128),
                    Width = 0.5f,
                    Opacity = 0.5f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [0f, 2f],
                    Cap = TMapLineCap.Butt
                }
            };

            var settlements = new MapStylePoint(Id + ".settlements")
            {
                Name = "Settlements",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Color = new TColor(255, 255, 255, 178),
                Size = 1.5f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(45, 120, 139, 255)
            };

            return new MapStylePresetPack(Id, "Акварель", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
