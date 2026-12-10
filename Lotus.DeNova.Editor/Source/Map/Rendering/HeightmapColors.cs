using SkiaSharp;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// FMG <c>HeightmapColorSchemes</c> — D3 Spectral "bright" ramp.
    /// </summary>
    public static class HeightmapColors
    {
        // ColorBrewer Spectral stops used by d3.interpolateSpectral (t=0 → t=1).
        private static readonly SKColor[] SpectralStops =
        {
            new(0x9E, 0x01, 0x42),
            new(0xD5, 0x3E, 0x4F),
            new(0xF4, 0x6D, 0x43),
            new(0xFD, 0xAE, 0x61),
            new(0xFE, 0xE0, 0x8B),
            new(0xFF, 0xFF, 0xBF),
            new(0xE6, 0xF5, 0x98),
            new(0xAB, 0xDD, 0xA4),
            new(0x66, 0xC2, 0xA5),
            new(0x32, 0x88, 0xBD),
            new(0x5E, 0x4F, 0xA2),
        };

        /// <summary>
        /// FMG: <c>scheme(1 - (h &lt; 20 ? h - 5 : h) / 100)</c> with Spectral.
        /// </summary>
        public static SKColor GetBright(double height)
        {
            var adjusted = height < FmgConstants.SeaLevel ? height - 5 : height;
            var t = 1.0 - adjusted / 100.0;
            return SampleSpectral(t);
        }

        public static SKColor SampleSpectral(double t)
        {
            t = Math.Clamp(t, 0, 1);
            var n = SpectralStops.Length;
            var x = t * (n - 1);
            var i = Math.Min((int)Math.Floor(x), n - 2);
            var u = x - i;
            return Lerp(SpectralStops[i], SpectralStops[i + 1], u);
        }

        private static SKColor Lerp(SKColor a, SKColor b, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return new SKColor(
                (byte)(a.Red + (b.Red - a.Red) * t),
                (byte)(a.Green + (b.Green - a.Green) * t),
                (byte)(a.Blue + (b.Blue - a.Blue) * t));
        }
    }
}
