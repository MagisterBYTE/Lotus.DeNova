using Lotus.DeNova.Map;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// One layer's visibility inside a <see cref="LayerSet"/>; list order = draw order (bottom → top).
    /// </summary>
    public sealed class LayerSetEntry
    {
        public LayerSetEntry(string layerId, bool visible)
        {
            LayerId = layerId;
            Visible = visible;
        }

        public string LayerId { get; }
        public bool Visible { get; }
    }

    /// <summary>
    /// Named snapshot of layer visibility and display order (FMG "Layers preset").
    /// </summary>
    public sealed class LayerSet
    {
        public const string OceanLayerId = "ocean";
        public const string TerrainLayerId = "terrain";
        public const string CoastlineLayerId = "coastline";
        public const string LabelsPrefix = "labels-";

        public LayerSet(
            string id,
            string name,
            IEnumerable<LayerSetEntry> entries,
            bool isSystem = false,
            bool labelsVisible = true)
        {
            Id = id;
            Name = name;
            IsSystem = isSystem;
            LabelsVisible = labelsVisible;
            Entries = entries.ToList();
        }

        public string Id { get; }
        public string Name { get; set; }
        public bool IsSystem { get; }
        public bool LabelsVisible { get; }
        public IReadOnlyList<LayerSetEntry> Entries { get; }

        public static LayerSet Custom { get; } = new("custom", "Custom", Array.Empty<LayerSetEntry>(), isSystem: true);

        public static bool IsLabelLayer(string layerId) =>
            layerId.StartsWith(LabelsPrefix, StringComparison.OrdinalIgnoreCase);

        public static string ForLabelGroup(string group)
        {
            var name = string.IsNullOrWhiteSpace(group) ? "added" : group.Trim();
            return LabelsPrefix + name;
        }

        public static string? GetLabelGroup(string layerId)
        {
            if (!IsLabelLayer(layerId))
                return null;
            return layerId[LabelsPrefix.Length..];
        }

        public static IReadOnlyList<LayerSet> CreateBuiltIns()
        {
            return
            [
                Build("political", "Political", labelsVisible: true, terrain: false, biomes: false, lakes: true,
                    coastline: true, rivers: true, states: true, provinces: false, settlements: true),
                Build("biomes", "Biomes", labelsVisible: true, terrain: false, biomes: true, lakes: true,
                    coastline: true, rivers: true, states: false, provinces: false, settlements: true),
                Build("heightmap", "Heightmap", labelsVisible: false, terrain: true, biomes: false, lakes: true,
                    coastline: false, rivers: true, states: false, provinces: false, settlements: false),
                Build("provinces", "Provinces", labelsVisible: true, terrain: false, biomes: false, lakes: true,
                    coastline: true, rivers: true, states: false, provinces: true, settlements: true),
                Build("physical", "Physical", labelsVisible: false, terrain: true, biomes: false, lakes: true,
                    coastline: true, rivers: true, states: false, provinces: false, settlements: false),
                Build("landmass", "Landmass", labelsVisible: false, terrain: false, biomes: false, lakes: false,
                    coastline: true, rivers: false, states: false, provinces: false, settlements: false),
            ];
        }

        private static LayerSet Build(
            string id,
            string name,
            bool labelsVisible,
            bool terrain,
            bool biomes,
            bool lakes,
            bool coastline,
            bool rivers,
            bool states,
            bool provinces,
            bool settlements)
        {
            var entries = new List<LayerSetEntry>
            {
                new(OceanLayerId, true),
                new(TerrainLayerId, terrain),
                new(WorldMap.BiomesLayerId, biomes),
                new(WorldMap.LakesLayerId, lakes),
                new(CoastlineLayerId, coastline),
                new(WorldMap.RiversLayerId, rivers),
                new(WorldMap.StatesLayerId, states),
                new(WorldMap.ProvincesLayerId, provinces),
                new(WorldMap.SettlementsLayerId, settlements),
            };
            return new LayerSet(id, name, entries, isSystem: true, labelsVisible);
        }
    }
}
