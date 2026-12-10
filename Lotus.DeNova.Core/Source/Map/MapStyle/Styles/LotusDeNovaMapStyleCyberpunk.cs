using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Киберпанк» (<c>cyberpunk</c>).
    /// Параметры взяты из <c>cyberpunk.json</c>.
    /// </summary>
    public static class MapStyleCyberpunk
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.CyberpunkId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Киберпанк».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 0.7f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray
            };

            var lakes = new MapStyleArea(Id + ".lakes")
            {
                Name = "Lakes",
                Group = Id,
                Opacity = 0.9f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(56, 21, 121, 230),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(71, 34, 140, 230),
                    Width = 3f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(103, 56, 188, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0f,
                BlurRadius = 8.25f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(255, 255, 255, 255),
                    Width = 1f,
                    Opacity = 1f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [3f, 3f],
                    Cap = TMapLineCap.Butt
                }
            };

            var provinces = new MapStyleArea(Id + ".provinces")
            {
                Name = "Provinces",
                Group = Id,
                Opacity = 0.2f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(255, 255, 255, 128),
                    Width = 0.3f,
                    Opacity = 0.5f,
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
                Size = 2f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(5, 0, 31, 255)
            };

            return new MapStylePresetPack(Id, "Киберпанк", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
