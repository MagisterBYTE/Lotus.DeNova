using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Статический построитель топологии <see cref="VoronoiField"/> из триангуляции Делоне.
    /// </summary>
    public static class VoronoiFieldBuilder
    {
        /// <summary>
        /// Пересобрать ячейки и вершины поля: Sites + Boundary → Делоне → топология Voronoi.
        /// </summary>
        /// <param name="field">Целевое поле (Sites/Boundary уже заданы).</param>
        /// <param name="delaunayBuilder">Реализация триангуляции Делоне.</param>
        public static void Rebuild(VoronoiField field, IDelaunayBuilder delaunayBuilder)
        {
            ArgumentNullException.ThrowIfNull(field);
            ArgumentNullException.ThrowIfNull(delaunayBuilder);

            var siteCount = field.Sites.Length;
            var all = ConcatSitesAndBoundary(field.Sites, field.Boundary);
            var delaunay = delaunayBuilder.Build(all);
            ApplyDelaunay(field, delaunay, all, siteCount);
        }

        /// <summary>
        /// Записать в поле топологию из готовой триангуляции Делоне.
        /// </summary>
        /// <param name="field">Целевое поле.</param>
        /// <param name="delaunay">Результат Делоне по массиву <paramref name="points"/>.</param>
        /// <param name="points">Точки триангуляции: сначала сайты, затем boundary.</param>
        /// <param name="siteCount">Число сайтов (ячеек) без boundary-точек.</param>
        public static void ApplyDelaunay(
            VoronoiField field,
            IDelaunay delaunay,
            IReadOnlyList<Vector2D> points,
            int siteCount)
        {
            ArgumentNullException.ThrowIfNull(field);
            ArgumentNullException.ThrowIfNull(delaunay);
            ArgumentNullException.ThrowIfNull(points);
            if (siteCount < 0 || siteCount > points.Count)
                throw new ArgumentOutOfRangeException(nameof(siteCount));

            var previousStableIds = field.Cells?.StableIds;
            var (cells, vertices) = BuildTopology(delaunay, points, siteCount);
            if (previousStableIds != null && previousStableIds.Length == siteCount)
                cells.StableIds = previousStableIds;
            field.Cells = cells;
            field.Vertices = vertices;
            field.EnsureStableIds();
        }

        /// <summary>
        /// Построить топологию Voronoi из halfedge-триангуляции Делоне (схема FMG / Delaunator).
        /// </summary>
        /// <param name="delaunay">Триангуляция (Triangles / Halfedges).</param>
        /// <param name="points">Все точки, участвовавшие в Делоне.</param>
        /// <param name="siteCount">Число ячеек; индексы ≥ siteCount — boundary и отбрасываются как ячейки.</param>
        /// <returns>Топология ячеек и вершин Вороного.</returns>
        public static (VoronoiCells Cells, VoronoiVertices Vertices) BuildTopology(
            IDelaunay delaunay,
            IReadOnlyList<Vector2D> points,
            int siteCount)
        {
            ArgumentNullException.ThrowIfNull(delaunay);
            ArgumentNullException.ThrowIfNull(points);
            if (siteCount < 0 || siteCount > points.Count)
                throw new ArgumentOutOfRangeException(nameof(siteCount));

            var triangles = delaunay.Triangles;
            var halfedges = delaunay.Halfedges;

            var cellVertices = new int[siteCount][];
            var cellNeighbors = new int[siteCount][];
            var cellBorder = new int[siteCount];
            var vertexPositions = new Dictionary<int, Vector2D>();
            var vertexNeighbors = new Dictionary<int, int[]>();
            var vertexCells = new Dictionary<int, int[]>();

            for (var e = 0; e < triangles.Length; e++)
            {
                var p = triangles[NextHalfedge(e)];
                if (p < siteCount && cellNeighbors[p] == null)
                {
                    var edges = EdgesAroundPoint(halfedges, e);
                    cellVertices[p] = edges.Select(TriangleOfEdge).ToArray();
                    cellNeighbors[p] = edges
                        .Select(edge => triangles[edge])
                        .Where(c => c < siteCount)
                        .ToArray();
                    cellBorder[p] = edges.Count > cellNeighbors[p].Length ? 1 : 0;
                }

                var t = TriangleOfEdge(e);
                if (!vertexPositions.ContainsKey(t))
                {
                    vertexPositions[t] = TriangleCenter(triangles, points, t);
                    vertexNeighbors[t] = TrianglesAdjacentToTriangle(halfedges, t);
                    vertexCells[t] = PointsOfTriangle(triangles, t);
                }
            }

            for (var i = 0; i < siteCount; i++)
            {
                cellVertices[i] ??= [];
                cellNeighbors[i] ??= [];
            }

            var maxVertex = vertexPositions.Count == 0 ? 0 : vertexPositions.Keys.Max() + 1;
            var vPositions = new Vector2D[maxVertex];
            var vNeighbors = new int[maxVertex][];
            var vCells = new int[maxVertex][];
            for (var i = 0; i < maxVertex; i++)
            {
                vPositions[i] = vertexPositions.TryGetValue(i, out var pos) ? pos : default;
                vNeighbors[i] = vertexNeighbors.TryGetValue(i, out var vn) ? vn : [];
                vCells[i] = vertexCells.TryGetValue(i, out var vc) ? vc : [];
            }

            var cells = new VoronoiCells
            {
                Indexes = Enumerable.Range(0, siteCount).ToArray(),
                VertexIds = cellVertices,
                Neighbors = cellNeighbors,
                Border = cellBorder
            };

            var vertices = new VoronoiVertices
            {
                Positions = vPositions,
                NeighborVertices = vNeighbors,
                AdjacentCells = vCells
            };

            return (cells, vertices);
        }

        /// <summary>
        /// Склеить сайты и boundary в один массив точек для Делоне (сайты идут первыми).
        /// </summary>
        /// <param name="sites">Центры ячеек.</param>
        /// <param name="boundary">Вспомогательные точки границы.</param>
        /// <returns>Объединённый массив точек.</returns>
        public static Vector2D[] ConcatSitesAndBoundary(Vector2D[] sites, Vector2D[] boundary)
        {
            ArgumentNullException.ThrowIfNull(sites);
            ArgumentNullException.ThrowIfNull(boundary);

            if (boundary.Length == 0)
                return sites;

            var all = new Vector2D[sites.Length + boundary.Length];
            Array.Copy(sites, 0, all, 0, sites.Length);
            Array.Copy(boundary, 0, all, sites.Length, boundary.Length);
            return all;
        }

        /// <summary>
        /// Обойти полурёбра вокруг точки (incoming-цикл halfedge).
        /// </summary>
        /// <param name="halfedges">Массив парных полурёбер.</param>
        /// <param name="start">Стартовое входящее полуребро.</param>
        /// <returns>Список индексов полурёбер вокруг точки.</returns>
        private static List<int> EdgesAroundPoint(int[] halfedges, int start)
        {
            var result = new List<int>(8);
            var incoming = start;
            do
            {
                result.Add(incoming);
                var outgoing = NextHalfedge(incoming);
                incoming = halfedges[outgoing];
            } while (incoming != -1 && incoming != start && result.Count < 20);

            return result;
        }

        /// <summary>
        /// Индексы трёх вершин треугольника <paramref name="t"/>.
        /// </summary>
        /// <param name="triangles">Плоский массив индексов вершин треугольников.</param>
        /// <param name="t">Индекс треугольника.</param>
        /// <returns>Тройка индексов точек.</returns>
        private static int[] PointsOfTriangle(int[] triangles, int t)
        {
            var e0 = 3 * t;
            return [triangles[e0], triangles[e0 + 1], triangles[e0 + 2]];
        }

        /// <summary>
        /// Индексы треугольников, смежных со сторонами треугольника <paramref name="t"/>.
        /// </summary>
        /// <param name="halfedges">Массив парных полурёбер.</param>
        /// <param name="t">Индекс треугольника.</param>
        /// <returns>До трёх соседних треугольников (−1, если стороны нет).</returns>
        private static int[] TrianglesAdjacentToTriangle(int[] halfedges, int t)
        {
            var result = new int[3];
            for (var i = 0; i < 3; i++)
            {
                var opposite = halfedges[3 * t + i];
                result[i] = TriangleOfEdge(opposite);
            }
            return result;
        }

        /// <summary>
        /// Центр треугольника Делоне = вершина ячейки Вороного (circumcenter).
        /// </summary>
        /// <param name="triangles">Плоский массив индексов вершин треугольников.</param>
        /// <param name="points">Координаты точек.</param>
        /// <param name="t">Индекс треугольника.</param>
        /// <returns>Координаты вершины Вороного.</returns>
        private static Vector2D TriangleCenter(int[] triangles, IReadOnlyList<Vector2D> points, int t)
        {
            var ids = PointsOfTriangle(triangles, t);
            return Circumcenter(points[ids[0]], points[ids[1]], points[ids[2]]);
        }

        /// <summary>
        /// Circumcenter треугольника ABC; при вырождении — центроид.
        /// </summary>
        /// <param name="a">Вершина A.</param>
        /// <param name="b">Вершина B.</param>
        /// <param name="c">Вершина C.</param>
        /// <returns>Центр описанной окружности или центроид.</returns>
        private static Vector2D Circumcenter(Vector2D a, Vector2D b, Vector2D c)
        {
            var ax = a.X;
            var ay = a.Y;
            var bx = b.X;
            var by = b.Y;
            var cx = c.X;
            var cy = c.Y;
            var ad = ax * ax + ay * ay;
            var bd = bx * bx + by * by;
            var cd = cx * cx + cy * cy;
            var d = 2 * (ax * (by - cy) + bx * (cy - ay) + cx * (ay - by));
            if (Math.Abs(d) < 1e-12)
                return new Vector2D((ax + bx + cx) / 3, (ay + by + cy) / 3);

            return new Vector2D(
                (1 / d) * (ad * (by - cy) + bd * (cy - ay) + cd * (ay - by)),
                (1 / d) * (ad * (cx - bx) + bd * (ax - cx) + cd * (bx - ax)));
        }

        /// <summary>
        /// Индекс треугольника по индексу полуребра; <c>-1</c>, если ребра нет.
        /// </summary>
        /// <param name="e">Индекс полуребра.</param>
        /// <returns>Индекс треугольника или −1.</returns>
        private static int TriangleOfEdge(int e) => e < 0 ? -1 : e / 3;

        /// <summary>
        /// Следующее полуребро в том же треугольнике (цикл 0→1→2→0).
        /// </summary>
        /// <param name="e">Индекс полуребра.</param>
        /// <returns>Индекс следующего полуребра.</returns>
        private static int NextHalfedge(int e) => e % 3 == 2 ? e - 2 : e + 1;
    }
}
