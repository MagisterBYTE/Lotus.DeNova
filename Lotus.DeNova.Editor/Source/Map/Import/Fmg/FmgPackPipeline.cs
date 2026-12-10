using System.Text.Json;

using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Rebuilds FMG grid / pack Voronoi topology via Core <see cref="VoronoiField"/>
    /// and <see cref="DelaunatorDelaunayBuilder"/>.
    /// </summary>
    public static class FmgPackPipeline
    {
        /// <summary>
        /// Rebuild grid Voronoi from saved sites/boundary using Core.
        /// Preserves height / climate arrays already loaded onto <paramref name="grid"/>.
        /// </summary>
        public static VoronoiField RebuildGrid(FmgGrid grid, IDelaunayBuilder? delaunayBuilder = null)
        {
            ArgumentNullException.ThrowIfNull(grid);

            delaunayBuilder ??= new DelaunatorDelaunayBuilder();
            var field = CreateField(grid.Points, grid.Boundary, grid.Spacing);
            field.Rebuild(delaunayBuilder);

            var n = grid.Points.Length;
            var height = grid.Cells.Height.Length == n ? grid.Cells.Height : new byte[n];
            var prec = grid.Cells.Precipitation.Length == n ? grid.Cells.Precipitation : new byte[n];
            var feature = grid.Cells.Feature.Length == n ? grid.Cells.Feature : new ushort[n];
            var distance = grid.Cells.DistanceField.Length == n ? grid.Cells.DistanceField : new sbyte[n];
            var temp = grid.Cells.Temperature.Length == n ? grid.Cells.Temperature : new sbyte[n];

            grid.Cells = ToFmgCells(field.Cells);
            grid.Cells.Height = height;
            grid.Cells.Precipitation = prec;
            grid.Cells.Feature = feature;
            grid.Cells.DistanceField = distance;
            grid.Cells.Temperature = temp;
            grid.Vertices = ToFmgVertices(field.Vertices);
            return field;
        }

        /// <summary>
        /// FMG Pack.generate — coast-refined Voronoi from grid cells, rebuilt via Core.
        /// </summary>
        public static (FmgPack Pack, VoronoiField Field) GeneratePack(
            FmgGrid grid,
            double jitter = FmgConstants.DefaultJitter,
            IDelaunayBuilder? delaunayBuilder = null)
        {
            ArgumentNullException.ThrowIfNull(grid);
            delaunayBuilder ??= new DelaunatorDelaunayBuilder();

            var gridCells = grid.Cells;
            var points = grid.Points;
            var features = grid.Features;
            var spacing = grid.Spacing;
            var sampling = grid.Sampling;

            var newPoints = new List<FmgPoint>(points.Length);
            var newGridParents = new List<uint>(points.Length);
            var newHeights = new List<byte>(points.Length);

            var neighborDistance = GetNeighborDistance(sampling, spacing);
            var splitDistance = neighborDistance * (1 + (FmgConstants.DefaultJitter - jitter));
            var splitDistance2 = splitDistance * splitDistance;

            for (var i = 0; i < gridCells.Indexes.Length; i++)
            {
                var height = gridCells.Height[i];
                var type = gridCells.DistanceField[i];

                // Exclude deep ocean; keep coastal water (-1/-2) for shoreline.
                if (height < FmgConstants.SeaLevel && type != -1 && type != -2)
                    continue;

                if (type == -2)
                {
                    var featureId = gridCells.Feature[i];
                    var isLake = IsLakeFeature(features, featureId);
                    if ((i % 4 == 0) || isLake)
                        continue;
                }

                var (x, y) = (points[i].X, points[i].Y);
                AddPoint(newPoints, newGridParents, newHeights, (uint)i, x, y, height);

                if (type == 1 || type == -1)
                {
                    if (gridCells.Border[i] != 0)
                        continue;

                    foreach (var e in gridCells.Neighbors[i])
                    {
                        if (i > e)
                            continue;
                        if (gridCells.DistanceField[e] != type)
                            continue;

                        var dist2 = (y - points[e].Y) * (y - points[e].Y) + (x - points[e].X) * (x - points[e].X);
                        if (dist2 < splitDistance2)
                            continue;

                        AddPoint(
                            newPoints, newGridParents, newHeights, (uint)i,
                            Round1((x + points[e].X) / 2), Round1((y + points[e].Y) / 2), height);
                    }
                }
            }

            var packPoints = newPoints.ToArray();
            var field = CreateField(packPoints, grid.Boundary, spacing);
            field.Rebuild(delaunayBuilder);

            var packCells = ToFmgPackCells(field.Cells);
            packCells.Positions = packPoints;
            packCells.GridParent = newGridParents.ToArray();
            packCells.Height = newHeights.ToArray();

            // Climate / feature from grid parent (pack save does not store these arrays).
            var n = packPoints.Length;
            packCells.Temperature = new sbyte[n];
            packCells.Precipitation = new byte[n];
            packCells.Feature = new ushort[n];
            packCells.DistanceField = new sbyte[n];
            for (var i = 0; i < n; i++)
            {
                var parent = (int)packCells.GridParent[i];
                if (parent < 0 || parent >= gridCells.Indexes.Length)
                    continue;
                if (parent < gridCells.Temperature.Length)
                    packCells.Temperature[i] = gridCells.Temperature[parent];
                if (parent < gridCells.Precipitation.Length)
                    packCells.Precipitation[i] = gridCells.Precipitation[parent];
                if (parent < gridCells.Feature.Length)
                    packCells.Feature[i] = gridCells.Feature[parent];
                if (parent < gridCells.DistanceField.Length)
                    packCells.DistanceField[i] = gridCells.DistanceField[parent];
            }

            var pack = new FmgPack
            {
                Cells = packCells,
                Vertices = ToFmgVertices(field.Vertices)
            };
            return (pack, field);
        }

        /// <summary>
        /// Build a <see cref="VoronoiField"/> from pack sites already produced by <see cref="GeneratePack"/>.
        /// Prefer reusing the field returned by GeneratePack when available.
        /// </summary>
        public static VoronoiField CreatePackField(
            FmgPack pack,
            FmgPoint[] boundary,
            double spacing,
            double width,
            double height,
            IDelaunayBuilder? delaunayBuilder = null)
        {
            ArgumentNullException.ThrowIfNull(pack);
            delaunayBuilder ??= new DelaunatorDelaunayBuilder();

            var field = CreateField(pack.Cells.Positions, boundary, spacing);
            field.Width = width;
            field.Height = height;
            field.Rebuild(delaunayBuilder);
            return field;
        }

        private static VoronoiField CreateField(FmgPoint[] sites, FmgPoint[] boundary, double spacing) =>
            new()
            {
                Sites = ToVector2(sites),
                Boundary = ToVector2(boundary),
                Spacing = spacing
            };

        private static Vector2D[] ToVector2(FmgPoint[] points)
        {
            if (points == null || points.Length == 0)
                return [];

            var result = new Vector2D[points.Length];
            for (var i = 0; i < points.Length; i++)
                result[i] = new Vector2D(points[i].X, points[i].Y);
            return result;
        }

        private static FmgVoronoiCells ToFmgCells(VoronoiCells cells) =>
            new()
            {
                Indexes = cells.Indexes,
                VertexIds = cells.VertexIds,
                Neighbors = cells.Neighbors,
                Border = cells.Border
            };

        private static FmgPackCells ToFmgPackCells(VoronoiCells cells) =>
            new()
            {
                Indexes = cells.Indexes,
                VertexIds = cells.VertexIds,
                Neighbors = cells.Neighbors,
                Border = cells.Border
            };

        private static FmgVoronoiVertices ToFmgVertices(VoronoiVertices vertices)
        {
            var positions = vertices.Positions;
            var fmgPositions = new FmgPoint[positions.Length];
            for (var i = 0; i < positions.Length; i++)
                fmgPositions[i] = new FmgPoint(positions[i].X, positions[i].Y);

            return new FmgVoronoiVertices
            {
                Positions = fmgPositions,
                NeighborVertices = vertices.NeighborVertices,
                AdjacentCells = vertices.AdjacentCells
            };
        }

        private static void AddPoint(
            List<FmgPoint> points, List<uint> parents, List<byte> heights,
            uint gridCellId, double x, double y, byte height)
        {
            points.Add(new FmgPoint(x, y));
            parents.Add(gridCellId);
            heights.Add(height);
        }

        private static bool IsLakeFeature(List<object?> features, int featureId)
        {
            if (featureId <= 0 || featureId >= features.Count)
                return false;

            if (features[featureId] is JsonElement je &&
                je.ValueKind == JsonValueKind.Object &&
                je.TryGetProperty("type", out var typeProp))
            {
                return typeProp.GetString() == "lake";
            }

            return false;
        }

        private static double GetNeighborDistance(string sampling, double spacing) =>
            sampling switch
            {
                "hexPointy" or "hexFlat" => spacing * Math.Sqrt(2 / Math.Sqrt(3)),
                "diamond" => spacing * Math.Sqrt(2),
                "triangle" => spacing,
                _ => spacing // square
            };

        private static double Round1(double value) => Math.Round(value, 1);
    }
}
