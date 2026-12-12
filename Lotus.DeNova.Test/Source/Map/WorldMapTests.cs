using Lotus.DeNova.Map;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// Тесты <see cref="WorldMap"/> и сущностей через композицию с <see cref="MapData"/>.
    /// </summary>
    public sealed class WorldMapTests
    {
        [Fact]
        public void WorldMap_Ctor_CreatesDataAndDefaultLayers()
        {
            var world = new WorldMap { Name = "Test" };

            Assert.Equal("Test", world.Name);
            Assert.NotNull(world.Data);
            Assert.Equal(6, world.Data.LayerCount);
            Assert.Same(world.BiomesLayer, world.Data.FindLayer(WorldMap.BiomesLayerId));
            Assert.Same(world.SettlementsLayer, world.Data.FindLayer(WorldMap.SettlementsLayerId));
        }

        [Fact]
        public void AddBiome_WithArea_RegistersEntityAndMapObject()
        {
            var world = new WorldMap();
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            world.Data!.AddField(field);

            var area = new MapAreaObject(field, [0, 1]) { Name = "area-name" };
            var biome = new BiomeObject("biome-1", area)
            {
                Name = "Forest",
                Group = "1"
            };

            world.AddBiome(biome);

            Assert.Equal(1, world.BiomeCount);
            Assert.Same(biome, world.Biomes[0]);
            Assert.Same(area, biome.Area);
            Assert.Same(area, biome.MapObject);
            Assert.Contains(area, world.Data.Objects);
            Assert.Contains(area, world.BiomesLayer.Objects);
            Assert.Equal("Forest", biome.Name);
            Assert.Equal("1", biome.Group);
        }

        [Fact]
        public void AddBiome_WithoutMapObject_OnlyEntityList()
        {
            var world = new WorldMap();
            var biome = new BiomeObject("biome-empty");

            world.AddBiome(biome);

            Assert.Equal(1, world.BiomeCount);
            Assert.Null(biome.MapObject);
            Assert.Equal(0, world.Data!.ObjectCount);
            Assert.Equal(0, world.BiomesLayer.ObjectCount);
        }

        [Fact]
        public void RemoveBiome_DetachesMapObject()
        {
            var world = new WorldMap();
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            world.Data!.AddField(field);

            var area = new MapAreaObject(field, [0]);
            var biome = new BiomeObject("b1", area);
            world.AddBiome(biome);

            Assert.True(world.RemoveBiome(biome));
            Assert.Equal(0, world.BiomeCount);
            Assert.Equal(0, world.Data.ObjectCount);
            Assert.Equal(0, world.BiomesLayer.ObjectCount);
        }

        [Fact]
        public void AddRiver_AndSettlement_UseTypedGeometry()
        {
            var world = new WorldMap();
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            world.Data!.AddField(field);

            var line = new MapLineObject(field,
            [
                MapVoronoiAnchor.FromCellCenter(0),
                MapVoronoiAnchor.FromCellCenter(1)
            ]);
            var river = new RiverObject("r1", line);
            world.AddRiver(river);

            var point = new MapPointObject(field, MapVoronoiAnchor.FromCellCenter(0));
            var settlement = new SettlementObject("s1", point) { Name = "Town" };
            world.AddSettlement(settlement);

            Assert.Equal(1, world.RiverCount);
            Assert.Same(line, river.Line);
            Assert.Contains(line, world.RiversLayer.Objects);

            Assert.Equal(1, world.SettlementCount);
            Assert.Same(point, settlement.Point);
            Assert.Equal("Town", settlement.Name);
            Assert.Contains(point, world.SettlementsLayer.Objects);
        }
    }
}
