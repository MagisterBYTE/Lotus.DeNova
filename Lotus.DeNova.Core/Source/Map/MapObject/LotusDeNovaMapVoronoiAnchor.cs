using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Тип привязки точки к топологии <see cref="VoronoiField"/>.
    /// </summary>
    public enum TMapVoronoiAnchorKind
    {
        /// <summary>
        /// Центр ячейки (сайт); <see cref="MapVoronoiAnchor.Index"/> = StableId ячейки.
        /// </summary>
        CellCenter = 0,

        /// <summary>
        /// Угол ячейки (вершина Вороного); индекс = runtime id вершины.
        /// </summary>
        CellVertex = 1
    }

    /// <summary>
    /// Привязка точки к центру или углу ячейки поля Вороного.
    /// </summary>
    public readonly struct MapVoronoiAnchor : IEquatable<MapVoronoiAnchor>
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления якоря.
        /// </summary>
        private const string ToStringFormat = "{0}#{1}";
        #endregion

        #region Properties
        /// <summary>
        /// Тип привязки.
        /// </summary>
        public TMapVoronoiAnchorKind Kind { get; }

        /// <summary>
        /// Для <see cref="TMapVoronoiAnchorKind.CellCenter"/> — StableId ячейки;
        /// для <see cref="TMapVoronoiAnchorKind.CellVertex"/> — runtime-индекс вершины.
        /// </summary>
        public int Index { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать якорь.
        /// </summary>
        /// <param name="kind">Тип привязки.</param>
        /// <param name="index">StableId ячейки или индекс вершины.</param>
        public MapVoronoiAnchor(TMapVoronoiAnchorKind kind, int index)
        {
            Kind = kind;
            Index = index;
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Якорь на центре ячейки по стабильному id.
        /// </summary>
        /// <param name="stableId">Стабильный идентификатор ячейки.</param>
        /// <returns>Якорь.</returns>
        public static MapVoronoiAnchor FromCellCenter(int stableId) =>
            new(TMapVoronoiAnchorKind.CellCenter, stableId);

        /// <summary>
        /// Якорь на вершине (углу) ячейки.
        /// </summary>
        /// <param name="vertexId">Индекс вершины Вороного.</param>
        /// <returns>Якорь.</returns>
        public static MapVoronoiAnchor FromCellVertex(int vertexId) =>
            new(TMapVoronoiAnchorKind.CellVertex, vertexId);
        #endregion

        #region System methods
        /// <summary>
        /// Проверка равенства якорей.
        /// </summary>
        /// <param name="other">Другой якорь.</param>
        /// <returns>Статус равенства.</returns>
        public bool Equals(MapVoronoiAnchor other) =>
            Kind == other.Kind && Index == other.Index;

        /// <summary>
        /// Проверка равенства с объектом.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства.</returns>
        public override bool Equals(object? obj) =>
            obj is MapVoronoiAnchor other && Equals(other);

        /// <summary>
        /// Хэш-код якоря.
        /// </summary>
        /// <returns>Хэш-код.</returns>
        public override int GetHashCode() =>
            HashCode.Combine(Kind, Index);

        /// <summary>
        /// Текстовое представление якоря.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString() =>
            string.Format(ToStringFormat, Kind, Index);
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение двух якорей.
        /// </summary>
        public static bool operator ==(MapVoronoiAnchor left, MapVoronoiAnchor right) =>
            left.Equals(right);

        /// <summary>
        /// Сравнение двух якорей.
        /// </summary>
        public static bool operator !=(MapVoronoiAnchor left, MapVoronoiAnchor right) =>
            !left.Equals(right);
        #endregion

        #region Main methods
        /// <summary>
        /// Получить мировую позицию якоря на поле.
        /// </summary>
        /// <param name="field">Поле Вороного.</param>
        /// <returns>Координаты точки; при неверном id — <see cref="Vector2D.Zero"/>.</returns>
        public Vector2D Resolve(VoronoiField field)
        {
            ArgumentNullException.ThrowIfNull(field);

            if (Kind == TMapVoronoiAnchorKind.CellCenter)
            {
                if (!field.TryGetIndexByStableId(Index, out var cellIndex))
                    return Vector2D.Zero;
                var sites = field.Sites;
                if (cellIndex < 0 || cellIndex >= sites.Length)
                    return Vector2D.Zero;
                return sites[cellIndex];
            }

            var positions = field.Vertices.Positions;
            if (Index < 0 || Index >= positions.Length)
                return Vector2D.Zero;
            return positions[Index];
        }
        #endregion
    }
}
