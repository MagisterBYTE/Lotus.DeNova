using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Морозный» (<c>frostbite</c>).
    /// Параметры взяты из <c>frostbite.json</c>.
    /// </summary>
    public static class MapStyleFrostbite
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.FrostbiteId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Морозный».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 0.8f,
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
                Color = new TColor(95, 130, 144, 255),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(62, 90, 98, 255),
                    Width = 0.35f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(58, 98, 114, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.3f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(54, 125, 155, 217),
                    Width = 1f,
                    Opacity = 0.85f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [0.1f, 1.8f],
                    Cap = TMapLineCap.Butt
                }
            };

            var provinces = new MapStyleArea(Id + ".provinces")
            {
                Name = "Provinces",
                Group = Id,
                Opacity = 0.3f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(43, 103, 182, 166),
                    Width = 0.6f,
                    Opacity = 0.65f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [0.1f, 1.6f],
                    Cap = TMapLineCap.Butt
                }
            };

            var settlements = new MapStylePoint(Id + ".settlements")
            {
                Name = "Settlements",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Color = new TColor(143, 167, 182, 255),
                Size = 3.2f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(59, 87, 99, 255)
            };

            return new MapStylePresetPack(Id, "Морозный", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
