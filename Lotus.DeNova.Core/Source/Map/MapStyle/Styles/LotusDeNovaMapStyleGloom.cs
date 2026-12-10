using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Мрачный» (<c>gloom</c>).
    /// Параметры взяты из <c>gloom.json</c>.
    /// </summary>
    public static class MapStyleGloom
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.GloomId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Мрачный».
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
                Color = new TColor(119, 149, 130, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.4f,
                BlurRadius = 10f,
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
                    Width = 0.3f,
                    Opacity = 1f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [0.7f, 1f],
                    Cap = TMapLineCap.Butt
                }
            };

            var settlements = new MapStylePoint(Id + ".settlements")
            {
                Name = "Settlements",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Color = new TColor(140, 140, 140, 255),
                Size = 2f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(78, 105, 100, 255)
            };

            return new MapStylePresetPack(Id, "Мрачный", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
