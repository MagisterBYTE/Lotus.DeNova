using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Пепельное дерево» (<c>cinderwood</c>).
    /// Параметры взяты из <c>cinderwood.json</c>.
    /// </summary>
    public static class MapStyleCinderwood
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.CinderwoodId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Пепельное дерево».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 0.3f,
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
                Color = new TColor(94, 135, 141, 128),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(105, 117, 140, 128),
                    Width = 0.7f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 0.9f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(138, 144, 132, 230),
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
                    Color = new TColor(122, 106, 79, 178),
                    Width = 0.5f,
                    Opacity = 0.7f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [3f, 1.2f, 0.5f, 1.2f],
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
                    Color = new TColor(140, 125, 98, 128),
                    Width = 0.3f,
                    Opacity = 0.5f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [1f, 2f],
                    Cap = TMapLineCap.Butt
                }
            };

            var settlements = new MapStylePoint(Id + ".settlements")
            {
                Name = "Settlements",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Color = new TColor(215, 205, 181, 255),
                Size = 7f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(119, 112, 94, 255)
            };

            return new MapStylePresetPack(Id, "Пепельное дерево", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
