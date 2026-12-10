using DelaunatorSharp;

using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Адаптер <see cref="IDelaunayBuilder"/> над DelaunatorSharp.
    /// </summary>
    public sealed class DelaunatorDelaunayBuilder : IDelaunayBuilder
    {
        /// <inheritdoc />
        public IDelaunay Build(IReadOnlyList<Vector2D> points)
        {
            ArgumentNullException.ThrowIfNull(points);
            if (points.Count < 3)
                return new DelaunatorDelaunay([], []);

            var delaunayPoints = new IPoint[points.Count];
            for (var i = 0; i < points.Count; i++)
                delaunayPoints[i] = new Point(points[i].X, points[i].Y);

            var delaunay = new Delaunator(delaunayPoints);
            return new DelaunatorDelaunay(delaunay.Triangles, delaunay.Halfedges);
        }

        /// <summary>
        /// Результат Delaunator как <see cref="IDelaunay"/>.
        /// </summary>
        private sealed class DelaunatorDelaunay : IDelaunay
        {
            public DelaunatorDelaunay(int[] triangles, int[] halfedges)
            {
                Triangles = triangles ?? [];
                Halfedges = halfedges ?? [];
            }

            public int[] Triangles { get; }

            public int[] Halfedges { get; }
        }
    }
}
