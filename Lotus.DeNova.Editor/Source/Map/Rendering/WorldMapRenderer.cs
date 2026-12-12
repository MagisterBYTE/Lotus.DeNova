using Lotus.Core;
using Lotus.DeNova.Map;
using Lotus.Maths;

using SkiaSharp;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Skia paint of <see cref="WorldMap"/> using object <see cref="MapStyleBase"/> parameters.
    /// </summary>
    public sealed class WorldMapRenderer : IDisposable
    {
        private static readonly SKColor FallbackBackground = new(18, 28, 48);
        private static readonly SKColor[] BiomePalette =
        [
            new(0x2E, 0x8B, 0x57),
            new(0xDA, 0xA5, 0x20),
            new(0x22, 0x8B, 0x22),
            new(0x8B, 0x45, 0x13),
            new(0x46, 0x82, 0xB4),
            new(0x9A, 0xCD, 0x32),
            new(0xCD, 0x85, 0x3F),
            new(0x6B, 0x8E, 0x23)
        ];

        private WorldMap? _map;
        private SKPath[]? _cellPaths;
        private SKColor[]? _fillColors;
        private SKPath[]? _riverPaths;
        private SKPath[]? _statePaths;
        private SKPath[]? _provincePaths;
        private Vector2D[]? _settlementPositions;
        private bool _disposed;

        /// <summary>
        /// Rebuild geometry cache for the given map (or clear when null).
        /// </summary>
        public void Bind(WorldMap? map)
        {
            if (ReferenceEquals(_map, map) && _cellPaths != null)
                return;

            ClearCache();
            _map = map;
            if (map == null)
                return;

            BuildCellCache(map);
            BuildRiverCache(map);
            BuildAreaPathCache(map.States, out _statePaths);
            BuildAreaPathCache(map.Provinces, out _provincePaths);
            BuildSettlementCache(map);
        }

        /// <summary>
        /// Force rebuild (call after style preset change).
        /// </summary>
        public void Rebind(WorldMap? map)
        {
            ClearCache();
            Bind(map);
        }

        /// <summary>
        /// Draw the world map into the canvas.
        /// </summary>
        public void Paint(SKCanvas canvas, WorldMap map, MapViewport viewport, float viewWidth, float viewHeight)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(map);
            ArgumentNullException.ThrowIfNull(viewport);

            if (!ReferenceEquals(_map, map) || _cellPaths == null)
                Bind(map);

            // Rebuild fill colors from current styles each paint is cheap vs path rebuild;
            // paths stay cached.
            RebuildFillColors(map);

            var ocean = FindLayerStyle<MapStyleArea>(map, ".ocean");
            canvas.Clear(ocean != null ? ToSkia(ocean.Color, ocean.Opacity) : FallbackBackground);

            canvas.Save();
            canvas.SetMatrix(viewport.WorldToScreenMatrix);

            var field = map.Data?.Fields.FirstOrDefault();
            if (field == null || !field.Visible || _cellPaths == null || _fillColors == null)
            {
                canvas.Restore();
                return;
            }

            var antialias = viewport.Scale >= 0.75f;

            if (map.BiomesLayer.ActualVisible || map.LakesLayer.ActualVisible)
                DrawCachedFills(canvas, map, antialias);

            if (map.ProvincesLayer.ActualVisible)
                DrawAreaOutlines(canvas, map.Provinces, _provincePaths, antialias);

            if (map.StatesLayer.ActualVisible)
                DrawAreaOutlines(canvas, map.States, _statePaths, antialias);

            if (map.RiversLayer.ActualVisible)
                DrawCachedRivers(canvas, map, antialias);

            if (map.SettlementsLayer.ActualVisible)
                DrawCachedSettlements(canvas, map, antialias);

            canvas.Restore();
        }

        /// <inheritdoc />
        public void Dispose()
        {
            if (_disposed)
                return;
            ClearCache();
            _disposed = true;
        }

        private void BuildCellCache(WorldMap map)
        {
            var field = map.Data?.Fields.FirstOrDefault();
            if (field == null || field.Voronoi.CellCount == 0)
            {
                _cellPaths = [];
                _fillColors = [];
                return;
            }

            var voronoi = field.Voronoi;
            var count = voronoi.CellCount;
            var paths = new SKPath[count];
            for (var i = 0; i < count; i++)
                paths[i] = ToPath(new VoronoiFieldCell(voronoi, i).GetPolygon());

            _cellPaths = paths;
            _fillColors = new SKColor[count];
            RebuildFillColors(map);
        }

        private void RebuildFillColors(WorldMap map)
        {
            if (_fillColors == null || _cellPaths == null)
                return;

            var field = map.Data?.Fields.FirstOrDefault();
            if (field == null)
                return;

            var voronoi = field.Voronoi;
            var biomeStyle = ResolveAreaStyle(map.Biomes) ?? FindLayerStyle<MapStyleArea>(map, ".biomes");
            var lakeStyle = ResolveAreaStyle(map.Lakes) ?? FindLayerStyle<MapStyleArea>(map, ".lakes");

            var defaultLand = BiomePalette[0];
            var landOpacity = biomeStyle?.Opacity ?? 0.55f;
            var defaultAlpha = (byte)Math.Clamp((int)(landOpacity * 255), 0, 255);
            for (var i = 0; i < _fillColors.Length; i++)
                _fillColors[i] = defaultLand.WithAlpha(defaultAlpha);

            if (map.BiomesLayer.ActualVisible)
            {
                for (var i = 0; i < map.Biomes.Count; i++)
                {
                    var area = map.Biomes[i].Area;
                    if (area == null || !area.ActualVisible)
                        continue;

                    var style = area.Style as MapStyleArea ?? biomeStyle;
                    var opacity = EffectiveOpacity(style, area);
                    var color = area.FillColor.HasValue || style != null
                        ? ToSkia(area.ResolveFillColor(style?.Color ?? XColors.Gray), opacity)
                        : BiomePalette[i % BiomePalette.Length]
                            .WithAlpha((byte)Math.Clamp((int)(opacity * 255), 0, 255));
                    PaintCells(_fillColors, voronoi, area.CellIds, color);
                }
            }

            if (map.LakesLayer.ActualVisible)
            {
                for (var i = 0; i < map.Lakes.Count; i++)
                {
                    var lake = map.Lakes[i].Area;
                    if (lake == null || !lake.ActualVisible)
                        continue;

                    var style = lake.Style as MapStyleArea ?? lakeStyle;
                    var opacity = EffectiveOpacity(style, lake);
                    var fill = lake.FillColor.HasValue || style != null
                        ? ToSkia(lake.ResolveFillColor(style?.Color ?? new TColor(170, 218, 255)), opacity)
                        : new SKColor(0xAA, 0xDA, 0xFF).WithAlpha((byte)(opacity * 255));
                    PaintCells(_fillColors, voronoi, lake.CellIds, fill);
                }
            }
        }

        private void BuildRiverCache(WorldMap map)
        {
            var rivers = map.Rivers;
            var paths = new SKPath[rivers.Count];
            for (var i = 0; i < rivers.Count; i++)
            {
                var line = rivers[i].Line?.GetPolyline() ?? [];
                var path = new SKPath();
                if (line.Length >= 2)
                {
                    path.MoveTo((float)line[0].X, (float)line[0].Y);
                    for (var p = 1; p < line.Length; p++)
                        path.LineTo((float)line[p].X, (float)line[p].Y);
                }
                paths[i] = path;
            }
            _riverPaths = paths;
        }

        private void BuildAreaPathCache(IReadOnlyList<StateObject> entities, out SKPath[]? paths) =>
            BuildAreaPathCache(entities, static e => e.Area, out paths);

        private void BuildAreaPathCache(IReadOnlyList<ProvinceObject> entities, out SKPath[]? paths) =>
            BuildAreaPathCache(entities, static e => e.Area, out paths);

        private void BuildAreaPathCache<T>(
            IReadOnlyList<T> entities,
            Func<T, MapAreaObject?> getArea,
            out SKPath[]? paths)
            where T : WorldMapEntity
        {
            if (_cellPaths == null || _map?.Data?.Fields.FirstOrDefault() is not { } field)
            {
                paths = [];
                return;
            }

            var voronoi = field.Voronoi;
            var result = new SKPath[entities.Count];
            for (var i = 0; i < entities.Count; i++)
            {
                var combined = new SKPath();
                var area = getArea(entities[i]);
                var indexes = area != null
                    ? voronoi.ResolveStableIdsToIndexes(area.CellIds)
                    : [];
                for (var c = 0; c < indexes.Length; c++)
                {
                    var idx = indexes[c];
                    if ((uint)idx < (uint)_cellPaths.Length && !_cellPaths[idx].IsEmpty)
                        combined.AddPath(_cellPaths[idx]);
                }
                result[i] = combined;
            }
            paths = result;
        }

        private void BuildSettlementCache(WorldMap map)
        {
            var settlements = map.Settlements;
            var positions = new Vector2D[settlements.Count];
            for (var i = 0; i < settlements.Count; i++)
                positions[i] = settlements[i].Point?.GetPosition() ?? default;
            _settlementPositions = positions;
        }

        private void DrawCachedFills(SKCanvas canvas, WorldMap map, bool antialias)
        {
            var biomeStyle = ResolveAreaStyle(map.Biomes) ?? FindLayerStyle<MapStyleArea>(map, ".biomes");
            using var paint = new SKPaint
            {
                Style = SKPaintStyle.Fill,
                IsAntialias = antialias
            };
            ApplyBlur(paint, biomeStyle?.BlurRadius ?? 0f);

            var paths = _cellPaths!;
            var colors = _fillColors!;
            for (var i = 0; i < paths.Length; i++)
            {
                if (paths[i].IsEmpty)
                    continue;
                paint.Color = colors[i];
                canvas.DrawPath(paths[i], paint);
            }

            // Lake borders (stroke) when enabled on lake style.
            if (!map.LakesLayer.ActualVisible || _cellPaths == null || map.Data?.Fields.FirstOrDefault() is not { } field)
                return;

            var voronoi = field.Voronoi;
            for (var i = 0; i < map.Lakes.Count; i++)
            {
                var lake = map.Lakes[i].Area;
                if (lake == null || !lake.ActualVisible)
                    continue;
                if (lake.Style is not MapStyleArea style || !style.Border.Enabled || style.Border.Width <= 0)
                    continue;

                using var stroke = CreateStrokePaint(
                    style.Border,
                    antialias,
                    style.BlurRadius,
                    lake.ResolveStrokeColor(style.Border.Color));
                var indexes = voronoi.ResolveStableIdsToIndexes(lake.CellIds);
                for (var c = 0; c < indexes.Length; c++)
                {
                    var idx = indexes[c];
                    if ((uint)idx < (uint)_cellPaths.Length)
                        canvas.DrawPath(_cellPaths[idx], stroke);
                }
            }
        }

        private void DrawAreaOutlines(SKCanvas canvas, IReadOnlyList<StateObject> entities, SKPath[]? paths, bool antialias) =>
            DrawAreaOutlines(canvas, entities, static e => e.Area, paths, antialias);

        private void DrawAreaOutlines(SKCanvas canvas, IReadOnlyList<ProvinceObject> entities, SKPath[]? paths, bool antialias) =>
            DrawAreaOutlines(canvas, entities, static e => e.Area, paths, antialias);

        private void DrawAreaOutlines<T>(
            SKCanvas canvas,
            IReadOnlyList<T> entities,
            Func<T, MapAreaObject?> getArea,
            SKPath[]? paths,
            bool antialias)
            where T : WorldMapEntity
        {
            if (paths == null)
                return;

            for (var i = 0; i < paths.Length && i < entities.Count; i++)
            {
                var area = getArea(entities[i]);
                if (area == null || !area.ActualVisible || paths[i].IsEmpty)
                    continue;

                var style = area.Style as MapStyleArea;
                if (style == null && !area.FillColor.HasValue && !area.StrokeColor.HasValue)
                    continue;

                var opacity = EffectiveOpacity(style, area);
                if ((style == null || (style.Opacity > 0.01f && style.FillKind != TMapFillKind.None)) &&
                    (area.FillColor.HasValue || style != null))
                {
                    using var fill = new SKPaint
                    {
                        Style = SKPaintStyle.Fill,
                        IsAntialias = antialias,
                        Color = ToSkia(area.ResolveFillColor(style?.Color ?? XColors.Gray), opacity)
                    };
                    ApplyBlur(fill, style?.BlurRadius ?? 0f);
                    canvas.DrawPath(paths[i], fill);
                }

                if (style?.Border.Enabled == true && style.Border.Width > 0)
                {
                    using var stroke = CreateStrokePaint(
                        style.Border,
                        antialias,
                        style.BlurRadius,
                        area.ResolveStrokeColor(style.Border.Color));
                    canvas.DrawPath(paths[i], stroke);
                }
            }
        }

        private void DrawCachedRivers(SKCanvas canvas, WorldMap map, bool antialias)
        {
            if (_riverPaths == null)
                return;

            var rivers = map.Rivers;
            for (var i = 0; i < _riverPaths.Length && i < rivers.Count; i++)
            {
                var river = rivers[i].Line;
                if (river == null || !river.ActualVisible || _riverPaths[i].IsEmpty)
                    continue;

                var style = river.Style as MapStyleLine;
                if (style != null && !style.Enabled)
                    continue;

                using var paint = style != null
                    ? CreateStrokePaint(
                        style,
                        antialias,
                        style.BlurRadius,
                        river.ResolveStrokeColor(style.Color))
                    : new SKPaint
                    {
                        Style = SKPaintStyle.Stroke,
                        StrokeWidth = 1.5f,
                        StrokeCap = SKStrokeCap.Round,
                        StrokeJoin = SKStrokeJoin.Round,
                        IsAntialias = antialias,
                        Color = ToSkia(
                            river.ResolveStrokeColor(new TColor(170, 218, 255)),
                            1f)
                    };

                canvas.DrawPath(_riverPaths[i], paint);
            }
        }

        private void DrawCachedSettlements(SKCanvas canvas, WorldMap map, bool antialias)
        {
            if (_settlementPositions == null)
                return;

            var settlements = map.Settlements;
            for (var i = 0; i < _settlementPositions.Length && i < settlements.Count; i++)
            {
                var settlement = settlements[i].Point;
                if (settlement == null || !settlement.ActualVisible)
                    continue;

                var style = settlement.Style as MapStylePoint;
                var opacity = EffectiveOpacity(style, settlement);
                var fill = style != null
                    ? ToSkia(style.Color, opacity)
                    : new SKColor(255, 215, 0, 230);
                var radius = style != null ? Math.Max(0.5f, style.Size) : 2.5f;

                using var paint = new SKPaint
                {
                    Style = SKPaintStyle.Fill,
                    IsAntialias = antialias,
                    Color = fill
                };
                ApplyBlur(paint, style?.BlurRadius ?? 0f);

                using var outline = new SKPaint
                {
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = Math.Max(0.5f, radius * 0.25f),
                    IsAntialias = antialias,
                    Color = new SKColor(0, 0, 0, (byte)Math.Clamp((int)(opacity * 200), 0, 255))
                };

                var pos = _settlementPositions[i];
                canvas.DrawCircle((float)pos.X, (float)pos.Y, radius, paint);
                canvas.DrawCircle((float)pos.X, (float)pos.Y, radius, outline);
            }
        }

        private static SKPaint CreateStrokePaint(
            MapStyleLine line,
            bool antialias,
            float blurRadius,
            TColor? strokeOverride = null)
        {
            var paint = new SKPaint
            {
                Style = SKPaintStyle.Stroke,
                IsAntialias = antialias,
                StrokeWidth = Math.Max(0.05f, line.Width),
                Color = ToSkia(strokeOverride ?? line.Color, line.Opacity),
                StrokeCap = line.Cap switch
                {
                    TMapLineCap.Round => SKStrokeCap.Round,
                    TMapLineCap.Square => SKStrokeCap.Square,
                    _ => SKStrokeCap.Butt
                },
                StrokeJoin = line.Join switch
                {
                    TMapLineJoin.Round => SKStrokeJoin.Round,
                    TMapLineJoin.Bevel => SKStrokeJoin.Bevel,
                    _ => SKStrokeJoin.Miter
                }
            };

            var dash = line.ResolveDashPattern();
            if (dash is { Length: > 0 })
                paint.PathEffect = SKPathEffect.CreateDash(dash, line.DashOffset);

            ApplyBlur(paint, blurRadius);
            return paint;
        }

        private static void ApplyBlur(SKPaint paint, float blurRadiusPx)
        {
            if (blurRadiusPx <= 0f)
                return;
            // CSS blur(px) ≈ Skia sigma; use radius as sigma approximation.
            paint.MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, blurRadiusPx * 0.5f);
        }

        private static void PaintCells(SKColor[] colors, VoronoiField voronoi, int[] cellIds, SKColor color)
        {
            var indexes = voronoi.ResolveStableIdsToIndexes(cellIds);
            for (var c = 0; c < indexes.Length; c++)
            {
                var idx = indexes[c];
                if ((uint)idx < (uint)colors.Length)
                    colors[idx] = color;
            }
        }

        private static float EffectiveOpacity(MapStyleBase? style, MapObject obj)
        {
            var styleOpacity = style?.Opacity ?? 1f;
            var objectFactor = 1f - obj.ActualTransparency / 100f;
            return Math.Clamp(styleOpacity * objectFactor, 0f, 1f);
        }

        private static MapStyleArea? ResolveAreaStyle<T>(IReadOnlyList<T> entities)
            where T : WorldMapEntity
        {
            for (var i = 0; i < entities.Count; i++)
            {
                if (entities[i].MapObject?.Style is MapStyleArea area)
                    return area;
            }
            return null;
        }

        private static TStyle? FindLayerStyle<TStyle>(WorldMap map, string idSuffix)
            where TStyle : MapStyleBase
        {
            var styles = map.Data?.Styles;
            if (styles == null)
                return null;

            for (var i = 0; i < styles.Count; i++)
            {
                if (styles[i] is TStyle style &&
                    style.Id.EndsWith(idSuffix, StringComparison.OrdinalIgnoreCase))
                    return style;
            }
            return null;
        }

        private static SKColor ToSkia(TColor color, float opacity = 1f)
        {
            var a = (byte)Math.Clamp((int)(color.A * Math.Clamp(opacity, 0f, 1f)), 0, 255);
            return new SKColor(color.R, color.G, color.B, a);
        }

        private static SKPath ToPath(Vector2D[] poly)
        {
            var path = new SKPath();
            if (poly.Length < 3)
                return path;

            path.MoveTo((float)poly[0].X, (float)poly[0].Y);
            for (var i = 1; i < poly.Length; i++)
                path.LineTo((float)poly[i].X, (float)poly[i].Y);
            path.Close();
            return path;
        }

        private void ClearCache()
        {
            DisposePaths(ref _cellPaths);
            DisposePaths(ref _riverPaths);
            DisposePaths(ref _statePaths);
            DisposePaths(ref _provincePaths);
            _fillColors = null;
            _settlementPositions = null;
            _map = null;
        }

        private static void DisposePaths(ref SKPath[]? paths)
        {
            if (paths == null)
                return;
            for (var i = 0; i < paths.Length; i++)
                paths[i].Dispose();
            paths = null;
        }
    }
}
