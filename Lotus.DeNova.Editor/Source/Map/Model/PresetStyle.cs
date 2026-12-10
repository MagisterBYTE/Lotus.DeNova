using System.Globalization;
using System.Text.Json;

using Lotus.DeNova.Map;

using SkiaSharp;

namespace Lotus.DeNova.Editor.Map
{

    /// <summary>
    /// Named thematic style pack: per-layer stroke / fill / filter.
    /// </summary>
    public sealed class PresetStyle
    {
        private const string SelectionLayerId = "selection";

        private static readonly string[] DefaultLayerIds =
        [
            LayerSet.OceanLayerId,
            LayerSet.TerrainLayerId,
            WorldMap.BiomesLayerId,
            WorldMap.LakesLayerId,
            LayerSet.CoastlineLayerId,
            WorldMap.RiversLayerId,
            WorldMap.StatesLayerId,
            WorldMap.ProvincesLayerId,
            SelectionLayerId,
        ];

        private readonly Dictionary<string, LayerVisualStyle> _layers =
            new(StringComparer.OrdinalIgnoreCase);

        private readonly Dictionary<string, LayerVisualStyle> _labelGroups =
            new(StringComparer.OrdinalIgnoreCase);

        public string Id { get; set; } = "default";
        public string Name { get; set; } = "Default";
        public bool IsSystem { get; set; }
        public JsonDocument? Raw { get; private set; }

        public IReadOnlyDictionary<string, LayerVisualStyle> Layers => _layers;
        public IReadOnlyDictionary<string, LayerVisualStyle> LabelGroups => _labelGroups;

        public LayerVisualStyle GetLayerStyle(string layerId)
        {
            if (_layers.TryGetValue(layerId, out var style))
                return style;

            var created = CreateDefaultLayerStyle(layerId);
            _layers[layerId] = created;
            return created;
        }

        public LayerVisualStyle GetLabelGroupStyle(string? groupId, string layerId)
        {
            if (!string.IsNullOrWhiteSpace(groupId) &&
                _labelGroups.TryGetValue(groupId, out var groupStyle))
                return groupStyle;
            return GetLayerStyle(layerId);
        }

        public void SetLayerStyle(string layerId, LayerVisualStyle style) => _layers[layerId] = style;

        public PresetStyle Clone(string? newId = null, string? newName = null)
        {
            var clone = new PresetStyle
            {
                Id = newId ?? Id,
                Name = newName ?? Name,
                IsSystem = false
            };
            foreach (var (key, value) in _layers)
                clone._layers[key] = value.Clone();
            foreach (var (key, value) in _labelGroups)
                clone._labelGroups[key] = value.Clone();
            return clone;
        }

        public static PresetStyle FromJson(string? json, string id, string displayName, bool isSystem = false)
        {
            var preset = new PresetStyle
            {
                Id = id,
                Name = displayName,
                IsSystem = isSystem
            };

            SeedDefaults(preset);

            if (string.IsNullOrWhiteSpace(json))
                return preset;

            try
            {
                var doc = JsonDocument.Parse(json);
                preset.Raw = doc;
                ApplyFmgStyles(preset, doc.RootElement);
            }
            catch
            {
                // Keep seeded defaults.
            }

            return preset;
        }

        private static void SeedDefaults(PresetStyle preset)
        {
            foreach (var id in DefaultLayerIds)
                preset._layers[id] = CreateDefaultLayerStyle(id);
        }

        private static LayerVisualStyle CreateDefaultLayerStyle(string layerId) => layerId switch
        {
            LayerSet.OceanLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = true, Opacity = 1f, Color = new SKColor(0x46, 0x6E, 0xAB) },
                Stroke = new LayerStrokeStyle { Enabled = false }
            },
            LayerSet.TerrainLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = true, Opacity = 1f },
                Stroke = new LayerStrokeStyle { Enabled = false }
            },
            WorldMap.BiomesLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = true, Opacity = 1f },
                Stroke = new LayerStrokeStyle { Enabled = false },
                Filter = "blur(4px)"
            },
            WorldMap.LakesLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle
                {
                    Enabled = true,
                    Opacity = 0.7f,
                    Color = new SKColor(0xAA, 0xDA, 0xFF)
                },
                Stroke = new LayerStrokeStyle
                {
                    Enabled = false,
                    Color = new SKColor(0x5F, 0x79, 0x9D),
                    Width = 0
                }
            },
            LayerSet.CoastlineLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = false },
                Stroke = new LayerStrokeStyle
                {
                    Enabled = true,
                    Opacity = 0.9f,
                    Width = 1.2f,
                    Color = new SKColor(0x2A, 0x3F, 0x55)
                }
            },
            WorldMap.RiversLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = false },
                Stroke = new LayerStrokeStyle
                {
                    Enabled = true,
                    Opacity = 1f,
                    Width = 1f,
                    Color = new SKColor(0x5D, 0x97, 0xBB),
                    LineCap = LayerLineCap.Round,
                    LineJoin = LayerLineJoin.Round
                }
            },
            WorldMap.StatesLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = true, Opacity = 0.4f },
                Stroke = new LayerStrokeStyle { Enabled = true, Opacity = 0.8f, Width = 1.5f }
            },
            WorldMap.ProvincesLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = true, Opacity = 0.45f },
                Stroke = new LayerStrokeStyle { Enabled = true, Opacity = 0.7f, Width = 1f }
            },
            SelectionLayerId => new LayerVisualStyle
            {
                Fill = new LayerFillStyle { Enabled = false },
                Stroke = new LayerStrokeStyle
                {
                    Enabled = true,
                    Opacity = 1f,
                    Width = 2.5f,
                    Color = SKColors.Yellow
                }
            },
            _ when LayerSet.IsLabelLayer(layerId) => CreateLabelLayerStyle(
                new SKColor(0x41, 0x41, 0x41),
                DefaultFontPercentForGroup(LayerSet.GetLabelGroup(layerId))),
            _ => new LayerVisualStyle()
        };

        private static float DefaultFontPercentForGroup(string? group) => group?.ToLowerInvariant() switch
        {
            "state" => 10f,
            "province" => 6f,
            "river" or "route" => 2f,
            "added" => 18f,
            "capital" or "city" => 7f,
            _ => 7f
        };

        private static LayerVisualStyle CreateLabelLayerStyle(SKColor color, float fontSizePercent) =>
            new()
            {
                Fill = new LayerFillStyle { Enabled = true, Opacity = 1f, Color = color },
                Stroke = new LayerStrokeStyle { Enabled = false },
                FontSizePercent = fontSizePercent,
                FontFamily = "Arial"
            };

        private static void ApplyFmgStyles(PresetStyle preset, JsonElement root)
        {
            if (TryGetObject(root, out var ocean, "ocean") &&
                TryGetObject(ocean, out var oceanGroups, "groups") &&
                TryGetObject(oceanGroups, out var oceanBase, "base"))
            {
                var style = preset.GetLayerStyle(LayerSet.OceanLayerId);
                ApplyAttrs(style, GetAttrs(oceanBase), preferFillAsStroke: false);
            }

            if (TryGetObject(root, out var biomes, "biomes"))
            {
                var style = preset.GetLayerStyle(WorldMap.BiomesLayerId);
                ApplyAttrs(style, GetAttrs(biomes), preferFillAsStroke: false);
                if (style.BlurRadiusPx <= 0 && !string.IsNullOrWhiteSpace(style.Filter))
                {
                    // keep parsed filter; soft default if url filter had no numeric id
                }
                else if (style.BlurRadiusPx <= 0)
                    style.Filter = "blur(4px)";
            }

            if (TryGetObject(root, out var rivers, "rivers") &&
                TryGetObject(rivers, out var riverGroups, "groups") &&
                TryGetObject(riverGroups, out var regular, "regular"))
            {
                var style = preset.GetLayerStyle(WorldMap.RiversLayerId);
                ApplyAttrs(style, GetAttrs(regular), preferFillAsStroke: true);
                style.Fill.Enabled = false;
                style.Stroke.Enabled = true;
            }

            if (TryGetObject(root, out var coastline, "coastline") &&
                TryGetObject(coastline, out var coastGroups, "groups") &&
                TryGetObject(coastGroups, out var seaIsland, "sea_island"))
            {
                var style = preset.GetLayerStyle(LayerSet.CoastlineLayerId);
                ApplyAttrs(style, GetAttrs(seaIsland), preferFillAsStroke: false);
                style.Fill.Enabled = false;
                style.Stroke.Enabled = true;
            }
            else if (TryGetObject(root, out coastline, "coastline"))
            {
                var style = preset.GetLayerStyle(LayerSet.CoastlineLayerId);
                ApplyAttrs(style, GetAttrs(coastline), preferFillAsStroke: false);
                style.Fill.Enabled = false;
                style.Stroke.Enabled = style.Stroke.Width > 0 || style.Stroke.Color.Alpha > 0;
            }

            if (TryGetObject(root, out var states, "states") &&
                TryGetObject(states, out var stateGroups, "groups"))
            {
                var style = preset.GetLayerStyle(WorldMap.StatesLayerId);
                if (TryGetObject(stateGroups, out var body, "statesBody"))
                    ApplyAttrs(style, GetAttrs(body), preferFillAsStroke: false);
                if (TryGetObject(stateGroups, out var halo, "statesHalo"))
                {
                    var haloAttrs = GetAttrs(halo);
                    if (TryGetString(haloAttrs, "stroke-width", out var sw) && TryParseFloat(sw, out var width))
                    {
                        style.Stroke.Enabled = true;
                        style.Stroke.Width = width;
                    }
                    if (TryGetString(haloAttrs, "opacity", out var so) && TryParseFloat(so, out var opacity))
                        style.Stroke.Opacity = opacity;
                    if (TryGetString(haloAttrs, "filter", out var filter) && !IsNullish(filter))
                        style.Filter ??= filter;
                }
            }

            if (TryGetObject(root, out var provinces, "provinces"))
            {
                var style = preset.GetLayerStyle(WorldMap.ProvincesLayerId);
                ApplyAttrs(style, GetAttrs(provinces), preferFillAsStroke: false);
            }

            if (TryGetObject(root, out var borders, "borders") &&
                TryGetObject(borders, out var borderGroups, "groups"))
            {
                if (TryGetObject(borderGroups, out var stateBorders, "stateBorders"))
                {
                    var style = preset.GetLayerStyle(WorldMap.StatesLayerId);
                    ApplyStrokeOnly(style.Stroke, GetAttrs(stateBorders));
                }
                if (TryGetObject(borderGroups, out var provinceBorders, "provinceBorders"))
                {
                    var style = preset.GetLayerStyle(WorldMap.ProvincesLayerId);
                    ApplyStrokeOnly(style.Stroke, GetAttrs(provinceBorders));
                }
            }

            if (TryGetObject(root, out var terrs, "terrs") || TryGetObject(root, out terrs, "heightmap"))
            {
                var style = preset.GetLayerStyle(LayerSet.TerrainLayerId);
                // Prefer landHeights group when present (FMG heightmap style).
                if (TryGetObject(terrs, out var groups, "groups") &&
                    TryGetObject(groups, out var landHeights, "landHeights"))
                {
                    ApplyAttrs(style, GetAttrs(landHeights), preferFillAsStroke: false);
                }
                else
                {
                    ApplyAttrs(style, GetAttrs(terrs), preferFillAsStroke: false);
                }
                // FMG uses opacity 0.5 over a land base; we paint land cells directly.
                style.Stroke.Enabled = false;
                style.Fill.Enabled = true;
                style.Fill.Opacity = 1f;
            }

            if (TryGetObject(root, out var lakes, "lakes") &&
                TryGetObject(lakes, out var lakeGroups, "groups") &&
                TryGetObject(lakeGroups, out var freshwater, "freshwater"))
            {
                var style = preset.GetLayerStyle(WorldMap.LakesLayerId);
                ApplyAttrs(style, GetAttrs(freshwater), preferFillAsStroke: false);
                style.Fill.Enabled = true;
                if (style.Stroke.Width <= 0)
                    style.Stroke.Enabled = false;
            }

            if (TryGetObject(root, out var labels, "labels") &&
                TryGetObject(labels, out var labelGroups, "groups"))
            {
                foreach (var group in labelGroups.EnumerateObject())
                {
                    var groupStyle = new LayerVisualStyle
                    {
                        Fill = new LayerFillStyle { Enabled = true, Opacity = 1f, Color = new SKColor(0x41, 0x41, 0x41) },
                        Stroke = new LayerStrokeStyle { Enabled = false },
                        FontSizePercent = 7f,
                        FontFamily = "Arial"
                    };
                    ApplyAttrs(groupStyle, GetAttrs(group.Value), preferFillAsStroke: false);
                    ApplyLabelAttrs(groupStyle, GetAttrs(group.Value));
                    preset._labelGroups[group.Name] = groupStyle;
                }

                foreach (var (groupName, groupStyle) in preset._labelGroups)
                    preset._layers[LayerSet.ForLabelGroup(groupName)] = groupStyle.Clone();
            }
        }

        private static void ApplyLabelAttrs(LayerVisualStyle style, JsonElement attrs)
        {
            if (attrs.ValueKind != JsonValueKind.Object)
                return;

            if (TryGetString(attrs, "font-size", out var fontSize) && !IsNullish(fontSize))
            {
                var token = fontSize!.Replace("%", "", StringComparison.OrdinalIgnoreCase)
                    .Replace("px", "", StringComparison.OrdinalIgnoreCase)
                    .Trim();
                if (TryParseFloat(token, out var pct))
                    style.FontSizePercent = pct;
            }

            if (TryGetString(attrs, "font-family", out var family) && !IsNullish(family))
                style.FontFamily = family;
        }

        private static JsonElement GetAttrs(JsonElement node)
        {
            return node.ValueKind == JsonValueKind.Object && node.TryGetProperty("attrs", out var attrs)
                ? attrs
                : default;
        }

        private static void ApplyAttrs(LayerVisualStyle style, JsonElement attrs, bool preferFillAsStroke)
        {
            if (attrs.ValueKind != JsonValueKind.Object)
                return;

            if (TryGetString(attrs, "opacity", out var opacity) && TryParseFloat(opacity, out var op))
            {
                style.Fill.Opacity = op;
                style.Stroke.Opacity = op;
            }

            if (TryGetString(attrs, "fill", out var fill) && !IsNullish(fill))
            {
                var color = ParseColor(fill, style.Fill.Color);
                if (preferFillAsStroke)
                {
                    style.Stroke.Color = color;
                    style.Stroke.Enabled = true;
                }
                else
                {
                    style.Fill.Color = color;
                    style.Fill.Enabled = true;
                }
            }

            if (TryGetString(attrs, "fill-opacity", out var fo) && TryParseFloat(fo, out var fillOp))
                style.Fill.Opacity = fillOp;

            if (TryGetString(attrs, "stroke", out var stroke) && !IsNullish(stroke))
            {
                style.Stroke.Color = ParseColor(stroke, style.Stroke.Color);
                style.Stroke.Enabled = true;
            }

            if (TryGetString(attrs, "stroke-opacity", out var so) && TryParseFloat(so, out var strokeOp))
                style.Stroke.Opacity = strokeOp;

            if (TryGetString(attrs, "stroke-width", out var sw) && TryParseFloat(sw, out var width))
            {
                style.Stroke.Width = width;
                style.Stroke.Enabled = width > 0;
            }

            if (TryGetString(attrs, "stroke-dasharray", out var dash) && !IsNullish(dash))
            {
                style.Stroke.DashArray = dash;
                style.Stroke.Dash = dash is "0" or "none" ? LayerDashStyle.Solid : LayerDashStyle.Dashed;
            }

            if (TryGetString(attrs, "stroke-linecap", out var cap) && !IsNullish(cap))
                style.Stroke.LineCap = ParseCap(cap);

            if (TryGetString(attrs, "stroke-linejoin", out var join) && !IsNullish(join))
                style.Stroke.LineJoin = ParseJoin(join);

            if (TryGetString(attrs, "filter", out var filter))
                style.Filter = IsNullish(filter) ? null : filter;
        }

        private static void ApplyStrokeOnly(LayerStrokeStyle stroke, JsonElement attrs)
        {
            if (attrs.ValueKind != JsonValueKind.Object)
                return;

            if (TryGetString(attrs, "stroke", out var color) && !IsNullish(color))
            {
                stroke.Color = ParseColor(color, stroke.Color);
                stroke.Enabled = true;
            }
            if (TryGetString(attrs, "opacity", out var opacity) && TryParseFloat(opacity, out var op))
                stroke.Opacity = op;
            if (TryGetString(attrs, "stroke-width", out var sw) && TryParseFloat(sw, out var width))
            {
                stroke.Width = width;
                stroke.Enabled = width > 0;
            }
            if (TryGetString(attrs, "stroke-dasharray", out var dash) && !IsNullish(dash))
            {
                stroke.DashArray = dash;
                stroke.Dash = dash is "0" or "none" ? LayerDashStyle.Solid : LayerDashStyle.Dashed;
            }
            if (TryGetString(attrs, "stroke-linecap", out var cap) && !IsNullish(cap))
                stroke.LineCap = ParseCap(cap);
        }

        private static LayerLineCap ParseCap(string value) => value.ToLowerInvariant() switch
        {
            "round" => LayerLineCap.Round,
            "square" => LayerLineCap.Square,
            _ => LayerLineCap.Butt
        };

        private static LayerLineJoin ParseJoin(string value) => value.ToLowerInvariant() switch
        {
            "round" => LayerLineJoin.Round,
            "bevel" => LayerLineJoin.Bevel,
            _ => LayerLineJoin.Miter
        };

        private static bool TryGetObject(JsonElement parent, out JsonElement child, string name)
        {
            child = default;
            return parent.ValueKind == JsonValueKind.Object &&
                   parent.TryGetProperty(name, out child) &&
                   child.ValueKind == JsonValueKind.Object;
        }

        private static bool TryGetString(JsonElement attrs, string name, out string? value)
        {
            value = null;
            if (attrs.ValueKind != JsonValueKind.Object || !attrs.TryGetProperty(name, out var el))
                return false;

            value = el.ValueKind switch
            {
                JsonValueKind.String => el.GetString(),
                JsonValueKind.Number => el.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                JsonValueKind.Null => null,
                _ => el.GetRawText()
            };
            return true;
        }

        private static bool TryParseFloat(string? text, out float value)
        {
            value = 0;
            return !string.IsNullOrWhiteSpace(text) &&
                   float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static bool IsNullish(string? value) =>
            string.IsNullOrWhiteSpace(value) || value is "null" or "none";

        private static SKColor ParseColor(string? color, SKColor fallback)
        {
            if (string.IsNullOrWhiteSpace(color) || color.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
                return fallback;

            color = color.Trim();
            if (color.StartsWith('#') && color.Length is 7 or 9)
            {
                var r = byte.Parse(color.AsSpan(1, 2), NumberStyles.HexNumber);
                var g = byte.Parse(color.AsSpan(3, 2), NumberStyles.HexNumber);
                var b = byte.Parse(color.AsSpan(5, 2), NumberStyles.HexNumber);
                var a = color.Length == 9
                    ? byte.Parse(color.AsSpan(7, 2), NumberStyles.HexNumber)
                    : (byte)255;
                return new SKColor(r, g, b, a);
            }

            return fallback;
        }
    }
}
