using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Монохром» (<c>monochrome</c>).
    /// Параметры взяты из <c>monochrome.json</c>.
    /// </summary>
    public static class MapStyleMonochrome
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.MonochromeId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Монохром».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 5f,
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
                Color = new TColor(0, 0, 0, 255),
                Border =
                {
                    Enabled = false,
                    Color = new TColor(81, 81, 81, 255),
                    Width = 0f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(17, 17, 17, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.4f,
                BlurRadius = 5f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(86, 86, 109, 255),
                    Width = 1f,
                    Opacity = 1f,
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
                    Color = new TColor(86, 86, 109, 255),
                    Width = 0.4f,
                    Opacity = 1f,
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
                Color = new TColor(255, 255, 255, 178),
                Size = 1.5f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(0, 0, 0, 255)
            };

            return new MapStylePresetPack(Id, "Монохром", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
