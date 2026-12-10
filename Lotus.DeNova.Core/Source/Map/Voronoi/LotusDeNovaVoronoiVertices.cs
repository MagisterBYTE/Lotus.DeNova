using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Топология вершин Voronoi.
    /// </summary>
    public sealed class VoronoiVertices
    {
        /// <summary>
        /// Позиции вершин.
        /// </summary>
        public Vector2D [] Positions { get; set; } = Array.Empty<Vector2D>();

        /// <summary>
        /// Соседние вершины.
        /// </summary>
        public int[][] NeighborVertices { get; set; } = Array.Empty<int[]>();

        /// <summary>
        /// Соседние ячейки.
        /// </summary>
        public int[][] AdjacentCells { get; set; } = Array.Empty<int[]>();
    }
}