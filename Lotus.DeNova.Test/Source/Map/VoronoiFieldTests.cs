using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// Тесты топологии <see cref="VoronoiField"/> / ячеек / регионов.
    /// </summary>
    public sealed class VoronoiFieldTests
    {
        [Fact]
        public void GetCell_ReturnsSiteAndPolygon()
        {
            var field = MapTestFactory.CreateTwoCellVoronoi();
            var cell = field.GetCell(0);

            Assert.Equal(0, cell.Id);
            Assert.Equal(new Vector2D(0.5, 0.5), cell.Site);
            Assert.Equal(4, cell.VertexIds.Length);
            Assert.Equal([1], cell.Neighbors);
            Assert.Equal(1, cell.Border);
            Assert.Equal(10f, cell.Height);

            var polygon = cell.GetPolygon();
            Assert.Equal(4, polygon.Length);
            Assert.Equal(new Vector2D(0, 0), polygon[0]);
            Assert.Equal(new Vector2D(0, 1), polygon[3]);
        }

        [Fact]
        public void ComputeArea_AndPerimeter_ForSquareCell()
        {
            var field = MapTestFactory.CreateTwoCellVoronoi();
            var cell = field.GetCell(0);

            Assert.Equal(1.0, cell.ComputeArea(), 6);
            Assert.Equal(4.0, cell.ComputePerimeter(), 6);
        }

        [Fact]
        public void FindNearestCell_PicksClosestSite()
        {
            var field = MapTestFactory.CreateTwoCellVoronoi();
            var nearest = field.FindNearestCell(new Vector2D(1.8, 0.4));

            Assert.NotNull(nearest);
            Assert.Equal(1, nearest.Value.Id);
        }

        [Fact]
        public void Region_AreaIsSum_PerimeterIsOuterContour()
        {
            var field = MapTestFactory.CreateTwoCellVoronoi();
            var region = new VoronoiFieldRegion(field, 7, [0, 1]);

            Assert.Equal(2.0, region.ComputeArea(), 6);
            // outer contour of 2×1 rectangle
            Assert.Equal(6.0, region.ComputePerimeter(), 6);
            Assert.True(region.Contains(1));
            Assert.False(region.Contains(5));

            var outer = region.GetOuterPolygon();
            Assert.True(outer.Length >= 3);
        }

        [Fact]
        public void GetCell_OutOfRange_Throws()
        {
            var field = MapTestFactory.CreateTwoCellVoronoi();
            Assert.Throws<ArgumentOutOfRangeException>(() => field.GetCell(5));
        }
    }
}
