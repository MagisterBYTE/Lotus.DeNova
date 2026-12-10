using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// Тесты игровой ячейки <see cref="WorldMapCell"/>.
    /// </summary>
    public sealed class MapCellTests
    {
        [Fact]
        public void WorldMapCell_ResolvesGeometryByStableId()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoiNonIdentityStableIds());
            var cell = new WorldMapCell(field, 101)
            {
                CoverTypeId = "temperate-forest",
                Temperature = 12f,
                Moisture = 800f
            };

            var geometry = cell.TryGetGeometry();
            Assert.NotNull(geometry);
            Assert.Equal(1, geometry.Value.Id);
            Assert.Equal(101, geometry.Value.StableId);
            Assert.Equal(new Vector2D(1.5, 0.5), geometry.Value.Site);
            Assert.Equal("temperate-forest", cell.CoverTypeId);
            Assert.Equal(12f, cell.Temperature, 3);
            Assert.Equal(800f, cell.Moisture, 3);
        }

        [Fact]
        public void WorldMapCell_ClampsTemperature()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            var cell = new WorldMapCell(field, 0)
            {
                Temperature = 100f
            };

            Assert.Equal(WorldMapCell.TemperatureMax, cell.Temperature);
            cell.Temperature = -100f;
            Assert.Equal(WorldMapCell.TemperatureMin, cell.Temperature);
        }
    }
}
