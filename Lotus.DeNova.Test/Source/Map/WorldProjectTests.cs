using Lotus.DeNova.Map;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// Тесты <see cref="WorldProject"/>: дерево, наборы слоёв, Save/Load.
    /// </summary>
    public sealed class WorldProjectTests
    {
        [Fact]
        public void Create_RebuildsTreeWithWorldMapRoot()
        {
            var project = WorldProject.CreateEmpty("Demo");

            Assert.Equal("Demo", project.Name);
            Assert.NotNull(project.Tree);
            Assert.Equal(1, project.Tree.Count);
            Assert.IsType<WorldMap>(project.Tree[0]!.Model);
            Assert.True(project.Tree[0]!.Count >= 6);
        }

        [Fact]
        public void CaptureAndApply_LayerPreset_RestoresVisibilityAndOrder()
        {
            var project = WorldProject.CreateEmpty("Demo");
            var data = project.Map.Data!;

            data.FindLayer(WorldMap.BiomesLayerId)!.Visible = false;
            data.FindLayer(WorldMap.StatesLayerId)!.Visible = true;
            data.ReorderLayers(
            [
                WorldMap.StatesLayerId,
                WorldMap.BiomesLayerId,
                WorldMap.RiversLayerId,
                WorldMap.LakesLayerId,
                WorldMap.ProvincesLayerId,
                WorldMap.SettlementsLayerId,
            ]);
            project.RebuildTree();

            var preset = project.CaptureLayerPreset("political", "Political");
            Assert.Equal(1, project.LayerPresetCount);
            Assert.Contains(preset.Entries, e => e.LayerId == WorldMap.StatesLayerId && e.Visible);
            Assert.Contains(preset.Entries, e => e.LayerId == WorldMap.BiomesLayerId && !e.Visible);

            data.FindLayer(WorldMap.BiomesLayerId)!.Visible = true;
            data.FindLayer(WorldMap.StatesLayerId)!.Visible = false;
            data.ReorderLayers(
            [
                WorldMap.BiomesLayerId,
                WorldMap.StatesLayerId,
                WorldMap.RiversLayerId,
                WorldMap.LakesLayerId,
                WorldMap.ProvincesLayerId,
                WorldMap.SettlementsLayerId,
            ]);
            project.RebuildTree();

            project.ApplyLayerPreset(preset);

            Assert.Equal("political", project.ActiveLayerPresetId);
            Assert.False(data.FindLayer(WorldMap.BiomesLayerId)!.Visible);
            Assert.True(data.FindLayer(WorldMap.StatesLayerId)!.Visible);
            Assert.Equal(WorldMap.StatesLayerId, data.Layers[0].Id);
            Assert.Equal(WorldMap.BiomesLayerId, data.Layers[1].Id);
            Assert.NotNull(project.Tree);
        }

        [Fact]
        public void SaveLoad_RoundTripsPresetsAndMapData()
        {
            var project = WorldProject.CreateEmpty("RoundTrip");
            project.Map.Data!.FindLayer(WorldMap.BiomesLayerId)!.Visible = false;
            project.RebuildTree();
            project.CaptureLayerPreset("biomes-off", "Biomes Off");
            project.ApplyLayerPreset("biomes-off");

            var json = XWorldProjectJson.Serialize(project);
            var loaded = XWorldProjectJson.Deserialize(json);
            loaded.RebuildTree();
            loaded.ApplyLayerPreset("biomes-off");

            Assert.Equal("RoundTrip", loaded.Name);
            Assert.Equal(1, loaded.LayerPresetCount);
            Assert.Equal("biomes-off", loaded.ActiveLayerPresetId);
            Assert.False(loaded.Map.Data!.FindLayer(WorldMap.BiomesLayerId)!.Visible);
            Assert.NotNull(loaded.Map.Data.FindLayer(WorldMap.StatesLayerId));
        }
    }
}
