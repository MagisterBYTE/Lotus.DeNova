using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Ночь» (<c>night</c>).
    /// Параметры взяты из <c>night.json</c>.
    /// </summary>
    public static class MapStyleNight
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.NightId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Ночь».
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
                Opacity = 0.62f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(0, 5, 10, 158),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(0, 0, 0, 158),
                    Width = 0.43f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(0, 5, 10, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.07f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(255, 255, 255, 102),
                    Width = 0.67f,
                    Opacity = 0.4f,
                    Pattern = TMapStrokePattern.Solid,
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
                    Color = new TColor(240, 242, 227, 102),
                    Width = 0.2f,
                    Opacity = 0.4f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [0.5f, 0.5f],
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
                Color = new TColor(0, 0, 0, 255)
            };

            return new MapStylePresetPack(Id, "Ночь", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
