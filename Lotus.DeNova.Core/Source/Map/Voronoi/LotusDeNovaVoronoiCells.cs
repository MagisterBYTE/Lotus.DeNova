using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Voronoi cell topology.
    /// </summary>
    public class VoronoiCells
    {
        /// <summary>
        /// Индексы ячеек.
        /// </summary>
        public int[] Indexes { get; set; } = [];

        /// <summary>
        /// Стабильные идентификаторы ячеек (длина = числу сайтов).
        /// Сохраняются при пересборке топологии; не совпадают с runtime-индексом после reorder.
        /// </summary>
        public int[] StableIds { get; set; } = [];

        /// <summary>
        /// Индексы вершин ячеек.
        /// </summary>
        public int[][] VertexIds { get; set; } = [];

        /// <summary>
        /// Соседние ячейки.
        /// </summary>
        public int[][] Neighbors { get; set; } = [];

        /// <summary>
        /// Границы ячеек.
        /// </summary>
        public int[] Border { get; set; } = [];

        /// <summary>
        /// Высота ячеек.
        /// </summary>
        public float[] Height { get; set; } = [];
    }
}