using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Системный пресет стиля FMG «Бледный» (<c>pale</c>).
    /// Параметры взяты из <c>pale.json</c>.
    /// </summary>
    public static class MapStylePale
    {
        /// <summary>
        /// Идентификатор пресета.
        /// </summary>
        public const string Id = MapStylesConstants.PaleId;

        /// <summary>
        /// Создать набор стилей слоёв для пресета «Бледный».
        /// </summary>
        public static MapStylePresetPack Create()
        {
            var biomes = new MapStyleArea(Id + ".biomes")
            {
                Name = "Biomes",
                Group = Id,
                Opacity = 0.6f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray
            };

            var lakes = new MapStyleArea(Id + ".lakes")
            {
                Name = "Lakes",
                Group = Id,
                Opacity = 0.8f,
                BlurRadius = 0f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(152, 182, 205, 204),
                Border =
                {
                    Enabled = true,
                    Color = new TColor(113, 135, 152, 204),
                    Width = 0.5f
                }
            };

            var rivers = new MapStyleLine(Id + ".rivers")
            {
                Name = "Rivers",
                Group = Id,
                Opacity = 1f,
                BlurRadius = 0f,
                Enabled = true,
                Color = new TColor(109, 171, 186, 255),
                Width = 1f,
                Cap = TMapLineCap.Round,
                Join = TMapLineJoin.Round
            };

            var states = new MapStyleArea(Id + ".states")
            {
                Name = "States",
                Group = Id,
                Opacity = 0.15f,
                BlurRadius = 3.5f,
                FillKind = TMapFillKind.Solid,
                Color = XColors.Gray,
                Border =
                {
                    Enabled = true,
                    Color = new TColor(76, 72, 62, 153),
                    Width = 0.8f,
                    Opacity = 0.6f,
                    Pattern = TMapStrokePattern.Custom,
                DashPattern = [1f, 2.5f],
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
                    Color = new TColor(86, 86, 109, 153),
                    Width = 0.2f,
                    Opacity = 0.6f,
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
                Size = 1.5f
            };

            var ocean = new MapStyleArea(Id + ".ocean")
            {
                Name = "Ocean",
                Group = Id,
                Opacity = 1f,
                FillKind = TMapFillKind.Solid,
                Color = new TColor(124, 164, 182, 255)
            };

            return new MapStylePresetPack(Id, "Бледный", biomes, lakes, rivers, states, provinces, settlements, ocean);
        }
    }
}
