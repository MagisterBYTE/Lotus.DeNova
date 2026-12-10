using SkiaSharp;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Layer line cap.
    /// </summary>
    public enum LayerLineCap
    {
        Butt,
        Round,
        Square
    }

    /// <summary>
    /// Layer line join.
    /// </summary>
    public enum LayerLineJoin
    {
        Miter,
        Round,
        Bevel
    }

    /// <summary>
    /// Layer dash style.
    /// </summary>
    public enum LayerDashStyle
    {
        Solid,
        Dashed,
        Dotted
    }

    /// <summary>
    /// Stroke / fill / filter for one map layer inside a <see cref="PresetStyle"/>.
    /// </summary>
    public sealed class LayerVisualStyle
    {
        public LayerStrokeStyle Stroke { get; set; } = new();
        public LayerFillStyle Fill { get; set; } = new();
        public string? Filter { get; set; }

        /// <summary>FMG label group font-size percent (e.g. 7 for "7%").</summary>
        public float FontSizePercent { get; set; } = 100f;

        /// <summary>Optional font family for label layers.</summary>
        public string? FontFamily { get; set; }

        public float BlurRadiusPx => ParseBlurPx(Filter);

        public LayerVisualStyle Clone()
        {
            return new LayerVisualStyle
            {
                Stroke = Stroke.Clone(),
                Fill = Fill.Clone(),
                Filter = Filter,
                FontSizePercent = FontSizePercent,
                FontFamily = FontFamily
            };
        }

        public static float ParseBlurPx(string? filter)
        {
            if (string.IsNullOrWhiteSpace(filter) ||
                filter is "null" or "none" ||
                filter.Equals("url(#none)", StringComparison.OrdinalIgnoreCase))
                return 0f;

            var blurIdx = filter.IndexOf("blur(", StringComparison.OrdinalIgnoreCase);
            if (blurIdx >= 0)
            {
                var start = blurIdx + 5;
                var end = filter.IndexOf(')', start);
                if (end > start)
                {
                    var token = filter[start..end].Replace("px", "", StringComparison.OrdinalIgnoreCase).Trim();
                    if (float.TryParse(token, System.Globalization.NumberStyles.Float,
                          System.Globalization.CultureInfo.InvariantCulture, out var px))
                        return Math.Clamp(px, 0f, 40f);
                }
            }

            var urlIdx = filter.IndexOf("url(#blur", StringComparison.OrdinalIgnoreCase);
            if (urlIdx >= 0)
            {
                var start = urlIdx + "url(#blur".Length;
                var end = filter.IndexOf(')', start);
                if (end < 0)
                    end = filter.Length;
                var digits = new string(filter[start..end].TakeWhile(char.IsDigit).ToArray());
                if (float.TryParse(digits, System.Globalization.NumberStyles.Float,
                      System.Globalization.CultureInfo.InvariantCulture, out var idPx))
                    return Math.Clamp(idPx, 0f, 40f);
            }

            return 0f;
        }
    }

    /// <summary>
    /// Layer stroke style.
    /// </summary>
    public sealed class LayerStrokeStyle
    {
        public bool Enabled { get; set; }
        public float Opacity { get; set; } = 1f;
        public float Width { get; set; } = 1f;
        public SKColor Color { get; set; } = SKColors.Black;
        public LayerDashStyle Dash { get; set; } = LayerDashStyle.Solid;
        public string? DashArray { get; set; }
        public LayerLineCap LineCap { get; set; } = LayerLineCap.Butt;
        public LayerLineJoin LineJoin { get; set; } = LayerLineJoin.Miter;

        public LayerStrokeStyle Clone() => new()
        {
            Enabled = Enabled,
            Opacity = Opacity,
            Width = Width,
            Color = Color,
            Dash = Dash,
            DashArray = DashArray,
            LineCap = LineCap,
            LineJoin = LineJoin
        };

        public SKStrokeCap ToSkiaCap() => LineCap switch
        {
            LayerLineCap.Round => SKStrokeCap.Round,
            LayerLineCap.Square => SKStrokeCap.Square,
            _ => SKStrokeCap.Butt
        };

        public SKStrokeJoin ToSkiaJoin() => LineJoin switch
        {
            LayerLineJoin.Bevel => SKStrokeJoin.Bevel,
            LayerLineJoin.Round => SKStrokeJoin.Round,
            _ => SKStrokeJoin.Miter
        };

        public float[]? ToSkiaDash()
        {
            if (Dash == LayerDashStyle.Solid && string.IsNullOrWhiteSpace(DashArray))
                return null;

            if (!string.IsNullOrWhiteSpace(DashArray) && DashArray is not "0" and not "none")
            {
                var parts = DashArray.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
                var values = new List<float>();
                foreach (var part in parts)
                {
                    if (float.TryParse(part, System.Globalization.NumberStyles.Float,
                          System.Globalization.CultureInfo.InvariantCulture, out var v) && v > 0)
                        values.Add(v);
                }

                if (values.Count == 0)
                    return null;

                // Skia requires an even number of intervals; SVG allows a single length (gap = dash).
                if (values.Count % 2 != 0)
                    values.Add(values[^1]);

                return values.ToArray();
            }

            return Dash switch
            {
                LayerDashStyle.Dashed => [4f, 3f],
                LayerDashStyle.Dotted => [1f, 2f],
                _ => null
            };
        }
    }

    /// <summary>
    /// Layer fill style.
    /// </summary>
    public sealed class LayerFillStyle
    {
        public bool Enabled { get; set; } = true;
        public float Opacity { get; set; } = 1f;
        public SKColor Color { get; set; } = SKColors.Gray;

        public LayerFillStyle Clone() => new()
        {
            Enabled = Enabled,
            Opacity = Opacity,
            Color = Color
        };
    }
}
