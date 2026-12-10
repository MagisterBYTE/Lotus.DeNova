using System.IO;
using System.Reflection;
using System.Text.Json;

using Lotus.DeNova.Map;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Loads embedded FMG system style presets (<see cref="MapStylesConstants"/>).
    /// </summary>
    public static class PresetStyleCatalog
    {
        /// <summary>
        /// Загрузить все системные пресеты из embedded/Assets JSON.
        /// </summary>
        public static IReadOnlyList<PresetStyle> LoadSystemPresets()
        {
            var assembly = typeof(PresetStyleCatalog).Assembly;
            var list = new List<PresetStyle>(MapStylesConstants.SystemPresets.Count);

            foreach (var info in MapStylesConstants.SystemPresets)
            {
                var json = TryReadEmbedded(assembly, info.FileName);
                list.Add(PresetStyle.FromJson(json, info.Id, info.NameRu, isSystem: true));
            }

            return list;
        }

        /// <summary>
        /// Извлечь имя пресета из JSON настроек карты (если есть).
        /// </summary>
        public static string? TryGetPresetNameFromSettingsJson(string? settingsJson)
        {
            if (string.IsNullOrWhiteSpace(settingsJson))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(settingsJson);
                if (TryPath(doc.RootElement, out var preset, "map", "style", "preset") ||
                    TryPath(doc.RootElement, out preset, "style", "preset") ||
                    TryPath(doc.RootElement, out preset, "options", "style", "preset") ||
                    TryPath(doc.RootElement, out preset, "preset"))
                    return preset;
            }
            catch
            {
                // ignore
            }

            return null;
        }

        private static string? TryReadEmbedded(Assembly assembly, string fileName)
        {
            var match = assembly.GetManifestResourceNames()
              .FirstOrDefault(n => n.EndsWith(fileName, StringComparison.OrdinalIgnoreCase) ||
                                   n.EndsWith("MapStyles." + fileName, StringComparison.OrdinalIgnoreCase));
            if (match == null)
            {
                var baseDir = AppContext.BaseDirectory;
                var path = Path.Combine(baseDir, "Assets", "MapStyles", fileName);
                if (File.Exists(path))
                    return File.ReadAllText(path);

                path = Path.Combine(baseDir, "MapStyles", fileName);
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }

            using var stream = assembly.GetManifestResourceStream(match);
            if (stream == null)
                return null;
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        private static bool TryPath(JsonElement root, out string? value, params string[] path)
        {
            value = null;
            var current = root;
            foreach (var segment in path)
            {
                if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(segment, out current))
                    return false;
            }

            if (current.ValueKind != JsonValueKind.String)
                return false;
            value = current.GetString();
            return !string.IsNullOrWhiteSpace(value);
        }
    }
}
