using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Старинный» (<c>ancient</c>).
    /// Параметры взяты из <c>ancient.json</c>.
    /// </summary>
    public static class MapStyleAncient
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.AncientId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Старинный».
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
                Opacity = 0.6f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(200, 214, 224, 153),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(150, 141, 110, 153),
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
                Color = new TColor(166, 155, 125, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.2f,
                BlurRadius = 6f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(86, 86, 109, 204),
                    Width = 1f,
                    Opacity = 0.8f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [2f, 2f],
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
                    Color = new TColor(86, 86, 109, 204),
                    Width = 0.2f,
                    Opacity = 0.8f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [1f, 1f],
                    Cap = TMapLineCap.Butt
                }
            };

            var settlements = new MapStylePoint(Id + ".settlements")
            {
                Name = "Settlements",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Color = new TColor(229, 145, 137, 255),
                Size = 2f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(225, 208, 188, 255)
            };

            return new MapStylePresetPack(Id, "Старинный", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
