using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Светлый» (<c>light</c>).
    /// Параметры взяты из <c>light.json</c>.
    /// </summary>
    public static class MapStyleLight
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.LightId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Светлый».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 0.5f,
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
                Color = new TColor(152, 205, 196, 255),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(113, 152, 146, 255),
                    Width = 0.46f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(109, 148, 186, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.2f,
                BlurRadius = 5f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(76, 72, 62, 204),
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
                Opacity = 0.4f,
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
                Color = new TColor(255, 255, 255, 178),
                Size = 1.8f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(141, 193, 200, 255)
            };

            return new MapStylePresetPack(Id, "Светлый", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
