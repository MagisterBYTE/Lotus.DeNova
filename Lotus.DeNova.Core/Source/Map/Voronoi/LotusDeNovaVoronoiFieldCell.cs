using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Ссылка на ячейку <see cref="VoronoiField"/> по индексу (без копирования топологии).
    /// </summary>
    public readonly struct VoronoiFieldCell : IEquatable<VoronoiFieldCell>
    {
        #region Properties
        /// <summary>
        /// Владеющее поле.
        /// </summary>
        public VoronoiField Field { get; }

        /// <summary>
        /// Индекс ячейки (= индекс сайта).
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Стабильный идентификатор ячейки (не меняется при reorder, если сохранён в <see cref="VoronoiCells.StableIds"/>).
        /// </summary>
        public int StableId =>
            Id >= 0 && Id < Field.Cells.StableIds.Length
                ? Field.Cells.StableIds[Id]
                : Id;

        /// <summary>
        /// Центр ячейки (сайт).
        /// </summary>
        public Vector2D Site => Field.Sites[Id];

        /// <summary>
        /// Индексы вершин полигона ячейки в <see cref="VoronoiVertices.Positions"/>.
        /// </summary>
        public int[] VertexIds =>
            Id >= 0 && Id < Field.Cells.VertexIds.Length
                ? Field.Cells.VertexIds[Id]
                : [];

        /// <summary>
        /// Индексы соседних ячеек.
        /// </summary>
        public int[] Neighbors =>
            Id >= 0 && Id < Field.Cells.Neighbors.Length
                ? Field.Cells.Neighbors[Id]
                : [];

        /// <summary>
        /// Признак граничной ячейки карты (<c>1</c> — на границе, иначе <c>0</c>).
        /// </summary>
        public int Border =>
            Id >= 0 && Id < Field.Cells.Border.Length
                ? Field.Cells.Border[Id]
                : 0;

        /// <summary>
        /// Высота ячейки, если массив задан; иначе <c>0</c>.
        /// </summary>
        public float Height =>
            Id >= 0 && Id < Field.Cells.Height.Length
                ? Field.Cells.Height[Id]
                : 0f;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать ссылку на ячейку поля.
        /// </summary>
        /// <param name="field">Поле Вороного.</param>
        /// <param name="id">Индекс ячейки (сайт).</param>
        public VoronoiFieldCell(VoronoiField field, int id)
        {
            Field = field ?? throw new ArgumentNullException(nameof(field));
            Id = id;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Проверка равенства ссылок на ячейку.
        /// </summary>
        /// <param name="other">Другая ячейка.</param>
        /// <returns>Статус равенства.</returns>
        public bool Equals(VoronoiFieldCell other) =>
            Id == other.Id && ReferenceEquals(Field, other.Field);

        /// <summary>
        /// Проверка равенства с объектом.
        /// </summary>
        /// <param name="obj">Сравниваемый объект.</param>
        /// <returns>Статус равенства.</returns>
        public override bool Equals(object? obj) =>
            obj is VoronoiFieldCell other && Equals(other);

        /// <summary>
        /// Хэш-код ячейки.
        /// </summary>
        /// <returns>Хэш-код.</returns>
        public override int GetHashCode() =>
            HashCode.Combine(Field, Id);

        /// <summary>
        /// Текстовое представление ячейки.
        /// </summary>
        /// <returns>Строка вида <c>Cell #id</c>.</returns>
        public override string ToString() => $"Cell #{Id}";
        #endregion

        #region Operators
        /// <summary>
        /// Сравнение двух ссылок на ячейку.
        /// </summary>
        /// <param name="left">Левая ячейка.</param>
        /// <param name="right">Правая ячейка.</param>
        /// <returns>Статус равенства.</returns>
        public static bool operator ==(VoronoiFieldCell left, VoronoiFieldCell right) =>
            left.Equals(right);

        /// <summary>
        /// Сравнение двух ссылок на ячейку.
        /// </summary>
        /// <param name="left">Левая ячейка.</param>
        /// <param name="right">Правая ячейка.</param>
        /// <returns>Статус неравенства.</returns>
        public static bool operator !=(VoronoiFieldCell left, VoronoiFieldCell right) =>
            !left.Equals(right);
        #endregion

        #region Main methods
        /// <summary>
        /// Получить координаты вершин полигона ячейки в мировых координатах.
        /// </summary>
        /// <returns>Массив позиций; пустой, если топология не построена.</returns>
        public Vector2D[] GetPolygon()
        {
            var ids = VertexIds;
            var positions = Field.Vertices.Positions;
            if (ids.Length == 0 || positions.Length == 0)
                return Array.Empty<Vector2D>();

            var result = new Vector2D[ids.Length];
            for (var i = 0; i < ids.Length; i++)
            {
                var vi = ids[i];
                result[i] = vi >= 0 && vi < positions.Length ? positions[vi] : default;
            }
            return result;
        }

        /// <summary>
        /// Вычислить площадь полигона ячейки (формула шнурка, абсолютное значение).
        /// </summary>
        /// <returns>Площадь в координатах карты; <c>0</c>, если вершин меньше трёх.</returns>
        public double ComputeArea()
        {
            var ids = VertexIds;
            var positions = Field.Vertices.Positions;
            var count = ids.Length;
            if (count < 3 || positions.Length == 0)
                return 0;

            double sum = 0;
            for (var i = 0; i < count; i++)
            {
                var a = GetVertex(positions, ids[i]);
                var b = GetVertex(positions, ids[(i + 1) % count]);
                sum += (a.X * b.Y) - (b.X * a.Y);
            }

            return Math.Abs(sum) * 0.5;
        }

        /// <summary>
        /// Вычислить периметр полигона ячейки (сумма длин рёбер).
        /// </summary>
        /// <returns>Периметр в координатах карты; <c>0</c>, если вершин меньше двух.</returns>
        public double ComputePerimeter()
        {
            var ids = VertexIds;
            var positions = Field.Vertices.Positions;
            var count = ids.Length;
            if (count < 2 || positions.Length == 0)
                return 0;

            double sum = 0;
            for (var i = 0; i < count; i++)
            {
                var a = GetVertex(positions, ids[i]);
                var b = GetVertex(positions, ids[(i + 1) % count]);
                var dx = b.X - a.X;
                var dy = b.Y - a.Y;
                sum += Math.Sqrt((dx * dx) + (dy * dy));
            }

            return sum;
        }
        #endregion

        #region Service methods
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
        #endregion
    }
}
