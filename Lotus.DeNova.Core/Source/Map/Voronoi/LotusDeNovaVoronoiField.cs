using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Поле карты на базе Voronoi: размер мира, сайты и построенная топология ячеек/вершин.
    /// Не хранит биомы, государства и прочие атрибуты — только геометрию сетки.
    /// Построение топологии — в <see cref="VoronoiFieldBuilder"/>.
    /// </summary>
    public sealed class VoronoiField
    {
        #region Fields
        /// <summary>
        /// Кэш StableId → runtime-индекс.
        /// </summary>
        private Dictionary<int, int>? _stableIdToIndex;

        /// <summary>
        /// Ссылка на массив StableIds, для которого построен кэш.
        /// </summary>
        private int[]? _stableIdIndexSource;
        #endregion

        #region Properties
        /// <summary>
        /// Ширина мира в координатах карты (не число ячеек).
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Высота мира в координатах карты (не число ячеек).
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Характерный шаг / плотность сайтов (для генерации и pack).
        /// </summary>
        public double Spacing { get; set; }

        /// <summary>
        /// Центры ячеек (сайты Вороного).
        /// </summary>
        public Vector2D[] Sites { get; set; } = [];

        /// <summary>
        /// Вспомогательные точки границы (клип внешних ячеек).
        /// Участвуют в Делоне, но не становятся ячейками поля.
        /// </summary>
        public Vector2D[] Boundary { get; set; } = [];

        /// <summary>
        /// Топология ячеек.
        /// </summary>
        public VoronoiCells Cells { get; set; } = new();

        /// <summary>
        /// Топология вершин Вороного.
        /// </summary>
        public VoronoiVertices Vertices { get; set; } = new();

        /// <summary>
        /// Число ячеек (сайтов).
        /// </summary>
        public int CellCount => Sites.Length;

        /// <summary>
        /// Канонический прямоугольник мира: <c>(0, 0) – (Width, Height)</c>.
        /// Контракт размера карты для камеры и клипа, не AABB содержимого.
        /// </summary>
        public Rect2D WorldBounds => new(0, 0, Width, Height);

        /// <summary>
        /// Фактический AABB текущего содержимого (сайты, boundary, вершины Вороного).
        /// Эквивалентно <see cref="ComputeContentBounds"/>.
        /// </summary>
        public Rect2D ContentBounds => ComputeContentBounds();
        #endregion

        #region Methods
        /// <summary>
        /// Вычислить ограничивающий прямоугольник по <see cref="Sites"/>,
        /// <see cref="Boundary"/> и <see cref="VoronoiVertices.Positions"/>.
        /// </summary>
        /// <returns>
        /// AABB содержимого; если точек нет — пустой прямоугольник <see cref="Rect2D.Empty"/>.
        /// </returns>
        public Rect2D ComputeContentBounds()
        {
            var minX = double.PositiveInfinity;
            var minY = double.PositiveInfinity;
            var maxX = double.NegativeInfinity;
            var maxY = double.NegativeInfinity;
            var any = false;

            Expand(Sites, ref minX, ref minY, ref maxX, ref maxY, ref any);
            Expand(Boundary, ref minX, ref minY, ref maxX, ref maxY, ref any);
            Expand(Vertices.Positions, ref minX, ref minY, ref maxX, ref maxY, ref any);

            if (!any)
                return Rect2D.Empty;

            return new Rect2D(minX, minY, maxX - minX, maxY - minY);
        }

        /// <summary>
        /// Получить ячейку по индексу.
        /// </summary>
        /// <param name="cellId">Индекс ячейки.</param>
        /// <returns>Ссылка на ячейку.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Индекс вне диапазона сайтов.</exception>
        public VoronoiFieldCell GetCell(int cellId)
        {
            if (cellId < 0 || cellId >= Sites.Length)
                throw new ArgumentOutOfRangeException(nameof(cellId), cellId, "Cell index is out of range.");
            return new VoronoiFieldCell(this, cellId);
        }

        /// <summary>
        /// Гарантировать корректный массив <see cref="VoronoiCells.StableIds"/> (identity, если пуст или длина не совпадает).
        /// </summary>
        public void EnsureStableIds()
        {
            var count = Sites.Length;
            var stable = Cells.StableIds;
            if (stable != null && stable.Length == count)
            {
                InvalidateStableIdIndex();
                return;
            }

            var ids = new int[count];
            for (var i = 0; i < count; i++)
                ids[i] = i;
            Cells.StableIds = ids;
            InvalidateStableIdIndex();
        }

        /// <summary>
        /// Получить стабильный id ячейки по runtime-индексу.
        /// </summary>
        /// <param name="index">Индекс ячейки в <see cref="Sites"/>.</param>
        /// <returns>StableId; при отсутствии массива — сам индекс после <see cref="EnsureStableIds"/>.</returns>
        public int GetStableId(int index)
        {
            EnsureStableIds();
            if (index < 0 || index >= Cells.StableIds.Length)
                throw new ArgumentOutOfRangeException(nameof(index), index, "Cell index is out of range.");
            return Cells.StableIds[index];
        }

        /// <summary>
        /// Найти runtime-индекс ячейки по стабильному id.
        /// </summary>
        /// <param name="stableId">Стабильный идентификатор.</param>
        /// <param name="index">Индекс в <see cref="Sites"/>.</param>
        /// <returns><c>true</c>, если id найден.</returns>
        public bool TryGetIndexByStableId(int stableId, out int index)
        {
            EnsureStableIds();
            var map = GetStableIdIndex();
            return map.TryGetValue(stableId, out index);
        }

        /// <summary>
        /// Преобразовать массив StableId в runtime-индексы (пропуская неизвестные).
        /// </summary>
        /// <param name="stableIds">Стабильные идентификаторы.</param>
        /// <returns>Индексы для топологии Voronoi.</returns>
        public int[] ResolveStableIdsToIndexes(int[] stableIds)
        {
            ArgumentNullException.ThrowIfNull(stableIds);
            EnsureStableIds();
            var map = GetStableIdIndex();
            var list = new List<int>(stableIds.Length);
            for (var i = 0; i < stableIds.Length; i++)
            {
                if (map.TryGetValue(stableIds[i], out var index))
                    list.Add(index);
            }

            return list.ToArray();
        }

        /// <summary>
        /// Сбросить кэш StableId → индекс.
        /// </summary>
        public void InvalidateStableIdIndex()
        {
            _stableIdToIndex = null;
            _stableIdIndexSource = null;
        }

        /// <summary>
        /// Получить или построить кэш StableId → индекс.
        /// </summary>
        private Dictionary<int, int> GetStableIdIndex()
        {
            var stable = Cells.StableIds;
            if (_stableIdToIndex != null && ReferenceEquals(_stableIdIndexSource, stable))
                return _stableIdToIndex;

            var map = new Dictionary<int, int>(stable.Length);
            for (var i = 0; i < stable.Length; i++)
                map[stable[i]] = i;

            _stableIdToIndex = map;
            _stableIdIndexSource = stable;
            return map;
        }

        /// <summary>
        /// Найти ячейку, сайт которой ближе всего к точке (hit-test клика по карте).
        /// Для диаграммы Вороного по сайтам это обычно та же ячейка, что и point-in-polygon.
        /// </summary>
        /// <param name="worldPoint">Точка в координатах карты.</param>
        /// <returns>Ближайшая ячейка или <c>null</c>, если сайтов нет.</returns>
        public VoronoiFieldCell? FindNearestCell(Vector2D worldPoint)
        {
            var sites = Sites;
            if (sites.Length == 0)
                return null;

            var best = 0;
            var bestDist = double.MaxValue;
            for (var i = 0; i < sites.Length; i++)
            {
                var dx = sites[i].X - worldPoint.X;
                var dy = sites[i].Y - worldPoint.Y;
                var d = dx * dx + dy * dy;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }

            return new VoronoiFieldCell(this, best);
        }

        /// <summary>
        /// Перестроить <see cref="Cells"/> и <see cref="Vertices"/> через билдер Делоне.
        /// </summary>
        /// <param name="delaunayBuilder">Реализация триангуляции Делоне.</param>
        public void Rebuild(IDelaunayBuilder delaunayBuilder) =>
            VoronoiFieldBuilder.Rebuild(this, delaunayBuilder);

        /// <summary>
        /// Заполнить топологию из уже построенной триангуляции
        /// (точки = Sites + Boundary, <paramref name="siteCount"/> = число сайтов без boundary).
        /// </summary>
        /// <param name="delaunay">Результат Делоне.</param>
        /// <param name="points">Точки триангуляции.</param>
        /// <param name="siteCount">Число сайтов без boundary.</param>
        public void ApplyDelaunay(IDelaunay delaunay, IReadOnlyList<Vector2D> points, int siteCount) =>
            VoronoiFieldBuilder.ApplyDelaunay(this, delaunay, points, siteCount);

        /// <summary>
        /// Расширить AABB по массиву точек.
        /// </summary>
        private static void Expand(
            Vector2D[] points,
            ref double minX,
            ref double minY,
            ref double maxX,
            ref double maxY,
            ref bool any)
        {
            if (points == null || points.Length == 0)
                return;

            for (var i = 0; i < points.Length; i++)
            {
                var p = points[i];
                if (p.X < minX) minX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.X > maxX) maxX = p.X;
                if (p.Y > maxY) maxY = p.Y;
                any = true;
            }
        }
        #endregion
    }
}
