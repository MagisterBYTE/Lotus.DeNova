using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Чернила» (<c>ink</c>).
    /// Параметры взяты из <c>ink.json</c>.
    /// </summary>
    public static class MapStyleInk
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.InkId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Чернила».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 0.15f,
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
                Color = new TColor(0, 0, 0, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.1f,
                BlurRadius = 4f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(0, 0, 0, 255),
                    Width = 0.6f,
                    Opacity = 1f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [4f, 1.5f, 0.6f, 1.5f],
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
                    Color = new TColor(0, 0, 0, 128),
                    Width = 0.2f,
                    Opacity = 0.5f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [0.5f, 1f],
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
                Size = 1.4f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(242, 242, 242, 255)
            };

            return new MapStylePresetPack(Id, "Чернила", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
