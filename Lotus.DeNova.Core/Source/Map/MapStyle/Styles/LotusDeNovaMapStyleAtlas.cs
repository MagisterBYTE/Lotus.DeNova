using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Атлас» (<c>atlas</c>).
    /// Параметры взяты из <c>atlas.json</c>.
    /// </summary>
    public static class MapStyleAtlas
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.AtlasId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Атлас».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray
            };

            var lakes = new MapStyleArea(Id + ".lakes")
            {
                Name = "Lakes",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(210, 235, 247, 255),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(0, 137, 202, 255),
                    Width = 0.6f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(0, 137, 202, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.2f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(46, 22, 56, 255),
                    Width = 1f,
                    Opacity = 1f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [4f, 2f, 0f, 2f],
                    Cap = TMapLineCap.Butt
                }
            };

            var provinces = new MapStyleArea(Id + ".provinces")
            {
                Name = "Provinces",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(92, 61, 107, 230),
                    Width = 0.5f,
                    Opacity = 0.9f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [2f, 1f, 0f, 1f],
                    Cap = TMapLineCap.Butt
                }
            };

            var settlements = new MapStylePoint(Id + ".settlements")
            {
                Name = "Settlements",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Color = new TColor(255, 255, 255, 255),
                Size = 2f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(199, 236, 255, 255)
            };

            return new MapStylePresetPack(Id, "Атлас", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
