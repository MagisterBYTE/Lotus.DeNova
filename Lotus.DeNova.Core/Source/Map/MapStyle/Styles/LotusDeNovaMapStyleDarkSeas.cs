using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Тёмные моря» (<c>darkSeas</c>).
    /// Параметры взяты из <c>darkSeas.json</c>.
    /// </summary>
    public static class MapStyleDarkSeas
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.DarkSeasId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Тёмные моря».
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
                Color = new TColor(51, 115, 121, 255),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(35, 99, 105, 255),
                    Width = 1f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(0, 37, 76, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.5f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(0, 0, 0, 255),
                    Width = 1.25f,
                    Opacity = 1f,
                    Pattern = TMapStrokePattern.Solid,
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
                    Color = new TColor(0, 0, 0, 204),
                    Width = 0.5f,
                    Opacity = 0.8f,
                    Pattern = TMapStrokePattern.Solid,
                    Cap = TMapLineCap.Butt
                }
            };

            var settlements = new MapStylePoint(Id + ".settlements")
            {
                Name = "Settlements",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Color = new TColor(0, 0, 0, 255),
                Size = 2f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(0, 37, 77, 255)
            };

            return new MapStylePresetPack(Id, "Тёмные моря", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
