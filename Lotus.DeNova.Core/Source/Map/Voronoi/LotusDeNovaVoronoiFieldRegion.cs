using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Совокупность смежных ячеек <see cref="VoronoiField"/> (геометрический регион без атрибутов).
    /// </summary>
    public readonly struct VoronoiFieldRegion : IEquatable<VoronoiFieldRegion>
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления региона.
        /// </summary>
        private const string ToStringFormat = "Region #{0} ({1} cells)";
        #endregion

        #region Properties
        /// <summary>
        /// Владеющее поле.
        /// </summary>
        public VoronoiField Field { get; }

        /// <summary>
        /// Идентификатор региона (логический, не индекс в поле).
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Индексы ячеек, входящих в регион.
        /// </summary>
        public int[] CellIds { get; }

        /// <summary>
        /// Число ячеек в регионе.
        /// </summary>
        public int CellCount => CellIds.Length;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать регион из набора ячеек поля.
        /// </summary>
        /// <param name="field">Поле Вороного.</param>
        /// <param name="id">Идентификатор региона.</param>
        /// <param name="cellIds">Индексы ячеек региона.</param>
        public VoronoiFieldRegion(VoronoiField field, int id, int[] cellIds)
        {
            Field = field ?? throw new ArgumentNullException(nameof(field));
            Id = id;
            CellIds = cellIds ?? throw new ArgumentNullException(nameof(cellIds));
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверка равенства ссылок на регион.
        /// </summary>
        /// <param name="other">Другой регион.</param>
        /// <returns>Статус равенства.</returns>
        public bool Equals(VoronoiFieldRegion other) =>
            Id == other.Id && ReferenceEquals(Field, other.Field);

        /// <summary>
        /// Проверка равенства с объектом.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства.</returns>
        public override bool Equals(object? obj) =>
            obj is VoronoiFieldRegion other && Equals(other);

        /// <summary>
        /// Хэш-код региона.
        /// </summary>
        /// <returns>Хэш-код.</returns>
        public override int GetHashCode() =>
            HashCode.Combine(Field, Id);

        /// <summary>
        /// Текстовое представление региона.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString() =>
            string.Format(ToStringFormat, Id, CellIds.Length);
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение двух ссылок на регион.
        /// </summary>
        /// <param name="left">Левый регион.</param>
        /// <param name="right">Правый регион.</param>
        /// <returns>Статус равенства.</returns>
        public static bool operator ==(VoronoiFieldRegion left, VoronoiFieldRegion right) =>
            left.Equals(right);

        /// <summary>
        /// Сравнение двух ссылок на регион.
        /// </summary>
        /// <param name="left">Левый регион.</param>
        /// <param name="right">Правый регион.</param>
        /// <returns>Статус неравенства.</returns>
        public static bool operator !=(VoronoiFieldRegion left, VoronoiFieldRegion right) =>
            !left.Equals(right);
        #endregion

        #region Service methods
        /// <summary>
        /// Построить множество индексов ячеек региона.
        /// </summary>
        /// <returns>Множество <see cref="CellIds"/>.</returns>
        private HashSet<int> CreateCellSet()
        {
            var set = new HashSet<int>(CellIds.Length);
            for (var i = 0; i < CellIds.Length; i++)
                set.Add(CellIds[i]);
            return set;
        }

        /// <summary>
        /// Упаковать undirected-ключ ребра вершин.
        /// </summary>
        /// <param name="a">Индекс вершины A.</param>
        /// <param name="b">Индекс вершины B.</param>
        /// <returns>Ключ <c>(min, max)</c>.</returns>
        private static long MakeEdgeKey(int a, int b)
        {
            var min = a < b ? a : b;
            var max = a < b ? b : a;
            return ((long)min << 32) | (uint)max;
        }

        /// <summary>
        /// Безопасное чтение позиции вершины по индексу.
        /// </summary>
        /// <param name="positions">Массив позиций вершин поля.</param>
        /// <param name="vertexId">Индекс вершины.</param>
        /// <returns>Позиция или <see cref="Vector2D.Zero"/> при неверном индексе.</returns>
        private static Vector2D GetVertex(Vector2D[] positions, int vertexId)
        {
            if (vertexId < 0 || vertexId >= positions.Length)
                return Vector2D.Zero;
            return positions[vertexId];
        }

        /// <summary>
        /// Длина отрезка между двумя вершинами.
        /// </summary>
        /// <param name="positions">Позиции вершин.</param>
        /// <param name="a">Индекс вершины A.</param>
        /// <param name="b">Индекс вершины B.</param>
        /// <returns>Евклидова длина.</returns>
        private static double EdgeLength(Vector2D[] positions, int a, int b)
        {
            var pa = GetVertex(positions, a);
            var pb = GetVertex(positions, b);
            var dx = pb.X - pa.X;
            var dy = pb.Y - pa.Y;
            return Math.Sqrt((dx * dx) + (dy * dy));
        }

        /// <summary>
        /// Площадь кольца по индексам вершин (формула шнурка, абсолютное значение).
        /// </summary>
        /// <param name="positions">Позиции вершин.</param>
        /// <param name="vertexIds">Индексы вершин кольца.</param>
        /// <returns>Площадь; <c>0</c>, если вершин меньше трёх.</returns>
        private static double ComputeRingArea(Vector2D[] positions, List<int> vertexIds)
        {
            var count = vertexIds.Count;
            if (count < 3 || positions.Length == 0)
                return 0;

            double sum = 0;
            for (var i = 0; i < count; i++)
            {
                var a = GetVertex(positions, vertexIds[i]);
                var b = GetVertex(positions, vertexIds[(i + 1) % count]);
                sum += (a.X * b.Y) - (b.X * a.Y);
            }

            return Math.Abs(sum) * 0.5;
        }

        /// <summary>
        /// Собрать граничные рёбра региона: undirected-ребро встречается ровно один раз
        /// (внутренние рёбра между ячейками региона встречаются дважды).
        /// </summary>
        /// <param name="positions">Позиции вершин поля.</param>
        /// <param name="boundaryDirected">Направленные граничные рёбра <c>(from, to)</c>.</param>
        /// <param name="perimeter">Сумма длин граничных рёбер.</param>
        private void CollectBoundaryEdges(
            Vector2D[] positions,
            List<(int From, int To)> boundaryDirected,
            out double perimeter)
        {
            boundaryDirected.Clear();
            perimeter = 0;

            var vertexIdsAll = Field.Cells.VertexIds;
            if (vertexIdsAll.Length == 0 || positions.Length == 0 || CellIds.Length == 0)
                return;

            // key -> count; параллельно сохраняем первое направленное вхождение
            var counts = new Dictionary<long, int>(CellIds.Length * 4);
            var firstDirected = new Dictionary<long, (int From, int To)>(CellIds.Length * 4);

            for (var c = 0; c < CellIds.Length; c++)
            {
                var cellId = CellIds[c];
                if (cellId < 0 || cellId >= vertexIdsAll.Length)
                    continue;

                var ids = vertexIdsAll[cellId];
                var count = ids.Length;
                if (count < 2)
                    continue;

                for (var i = 0; i < count; i++)
                {
                    var a = ids[i];
                    var b = ids[(i + 1) % count];
                    if (a == b)
                        continue;

                    var key = MakeEdgeKey(a, b);
                    if (counts.TryGetValue(key, out var n))
                    {
                        counts[key] = n + 1;
                    }
                    else
                    {
                        counts[key] = 1;
                        firstDirected[key] = (a, b);
                    }
                }
            }

            foreach (var pair in counts)
            {
                if (pair.Value != 1)
                    continue;

                var edge = firstDirected[pair.Key];
                boundaryDirected.Add(edge);
                perimeter += EdgeLength(positions, edge.From, edge.To);
            }
        }

        /// <summary>
        /// Трассировать замкнутые кольца по направленным граничным рёбрам.
        /// </summary>
        /// <param name="boundaryDirected">Граничные рёбра.</param>
        /// <returns>Список колец (каждое — последовательность индексов вершин без повтора замыкания).</returns>
        private static List<List<int>> TraceBoundaryRings(List<(int From, int To)> boundaryDirected)
        {
            var rings = new List<List<int>>();
            if (boundaryDirected.Count == 0)
                return rings;

            var outgoing = new Dictionary<int, List<int>>(boundaryDirected.Count);
            for (var i = 0; i < boundaryDirected.Count; i++)
            {
                var (from, to) = boundaryDirected[i];
                if (!outgoing.TryGetValue(from, out var list))
                {
                    list = new List<int>(2);
                    outgoing[from] = list;
                }
                list.Add(to);
            }

            var used = new HashSet<long>(boundaryDirected.Count);
            for (var i = 0; i < boundaryDirected.Count; i++)
            {
                var startFrom = boundaryDirected[i].From;
                var startTo = boundaryDirected[i].To;
                var startKey = MakeEdgeKey(startFrom, startTo);
                if (!used.Add(startKey))
                    continue;

                var ring = new List<int>(16) { startFrom };
                var current = startTo;
                var guard = 0;
                var maxSteps = boundaryDirected.Count + 2;

                while (current != startFrom && guard < maxSteps)
                {
                    ring.Add(current);
                    if (!outgoing.TryGetValue(current, out var nextList) || nextList.Count == 0)
                        break;

                    var advanced = false;
                    for (var n = 0; n < nextList.Count; n++)
                    {
                        var next = nextList[n];
                        var key = MakeEdgeKey(current, next);
                        if (!used.Add(key))
                            continue;

                        current = next;
                        advanced = true;
                        break;
                    }

                    if (!advanced)
                        break;

                    guard++;
                }

                if (ring.Count >= 3 && current == startFrom)
                    rings.Add(ring);
            }

            return rings;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Проверить, входит ли ячейка в регион.
        /// </summary>
        /// <param name="cellId">Индекс ячейки.</param>
        /// <returns><c>true</c>, если ячейка в <see cref="CellIds"/>.</returns>
        public bool Contains(int cellId)
        {
            for (var i = 0; i < CellIds.Length; i++)
            {
                if (CellIds[i] == cellId)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Получить ячейки региона.
        /// </summary>
        /// <returns>Массив ссылок на ячейки.</returns>
        public VoronoiFieldCell[] GetCells()
        {
            var result = new VoronoiFieldCell[CellIds.Length];
            for (var i = 0; i < CellIds.Length; i++)
                result[i] = new VoronoiFieldCell(Field, CellIds[i]);
            return result;
        }

        /// <summary>
        /// Индексы ячеек, смежных с регионом, но не входящих в него.
        /// </summary>
        /// <returns>Уникальные индексы внешних соседей.</returns>
        public int[] GetNeighborCellIds()
        {
            var cellSet = CreateCellSet();
            var neighborsAll = Field.Cells.Neighbors;
            var resultSet = new HashSet<int>();

            for (var i = 0; i < CellIds.Length; i++)
            {
                var cellId = CellIds[i];
                if (cellId < 0 || cellId >= neighborsAll.Length)
                    continue;

                var neighbors = neighborsAll[cellId];
                for (var n = 0; n < neighbors.Length; n++)
                {
                    var neighborId = neighbors[n];
                    if (!cellSet.Contains(neighborId))
                        resultSet.Add(neighborId);
                }
            }

            if (resultSet.Count == 0)
                return [];

            var result = new int[resultSet.Count];
            resultSet.CopyTo(result);
            return result;
        }

        /// <summary>
        /// Вычислить площадь региона как сумму площадей ячеек.
        /// </summary>
        /// <returns>Площадь в координатах карты.</returns>
        public double ComputeArea()
        {
            double sum = 0;
            for (var i = 0; i < CellIds.Length; i++)
                sum += new VoronoiFieldCell(Field, CellIds[i]).ComputeArea();
            return sum;
        }

        /// <summary>
        /// Вычислить периметр внешнего контура региона (сумма длин граничных рёбер).
        /// </summary>
        /// <returns>Периметр в координатах карты; <c>0</c>, если границы нет.</returns>
        public double ComputePerimeter()
        {
            var boundary = new List<(int From, int To)>();
            CollectBoundaryEdges(Field.Vertices.Positions, boundary, out var perimeter);
            return perimeter;
        }

        /// <summary>
        /// Получить внешний полигон региона (кольцо с наибольшей площадью).
        /// </summary>
        /// <returns>
        /// Координаты вершин внешнего контура; пустой массив, если границу построить нельзя.
        /// Дырки и дополнительные компоненты в этой версии не возвращаются.
        /// </returns>
        public Vector2D[] GetOuterPolygon()
        {
            var positions = Field.Vertices.Positions;
            var boundary = new List<(int From, int To)>();
            CollectBoundaryEdges(positions, boundary, out _);
            if (boundary.Count == 0)
                return [];

            var rings = TraceBoundaryRings(boundary);
            if (rings.Count == 0)
                return [];

            var bestIndex = 0;
            var bestArea = -1.0;
            for (var i = 0; i < rings.Count; i++)
            {
                var area = ComputeRingArea(positions, rings[i]);
                if (area > bestArea)
                {
                    bestArea = area;
                    bestIndex = i;
                }
            }

            var best = rings[bestIndex];
            var result = new Vector2D[best.Count];
            for (var i = 0; i < best.Count; i++)
                result[i] = GetVertex(positions, best[i]);
            return result;
        }
        #endregion
    }
}
