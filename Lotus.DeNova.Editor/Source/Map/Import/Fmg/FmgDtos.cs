using System.Text.Json.Serialization;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// 2D point in FMG map units (SVG pixels).
    /// </summary>
    public readonly struct FmgPoint
    {
        public FmgPoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; }
        public double Y { get; }

        public static FmgPoint FromArray(double[] xy) => new(xy[0], xy[1]);
    }

    /// <summary>
    /// Constants shared with Azgaar FMG.
    /// </summary>
    public static class FmgConstants
    {
        public const int SeaLevel = 20;
        public const double DefaultJitter = 0.9;
    }

    /// <summary>
    /// Voronoi cell topology.
    /// </summary>
    public class FmgVoronoiCells
    {
        public int[] Indexes { get; set; } = Array.Empty<int>();
        public int[][] VertexIds { get; set; } = Array.Empty<int[]>();
        public int[][] Neighbors { get; set; } = Array.Empty<int[]>();
        public int[] Border { get; set; } = Array.Empty<int>();
        public byte[] Height { get; set; } = Array.Empty<byte>();
        public ushort[] Feature { get; set; } = Array.Empty<ushort>();
        public sbyte[] DistanceField { get; set; } = Array.Empty<sbyte>();
        /// <summary>
        /// Celsius; FMG stores as Int8Array (can be negative).
        /// </summary>
        public sbyte[] Temperature { get; set; } = Array.Empty<sbyte>();
        public byte[] Precipitation { get; set; } = Array.Empty<byte>();
    }

    /// <summary>
    /// Voronoi vertices topology.
    /// </summary>
    public sealed class FmgVoronoiVertices
    {
        public FmgPoint[] Positions { get; set; } = Array.Empty<FmgPoint>();
        public int[][] NeighborVertices { get; set; } = Array.Empty<int[]>();
        public int[][] AdjacentCells { get; set; } = Array.Empty<int[]>();
    }

    /// <summary>
    /// Grid graph (pre-pack).
    /// </summary>
    public sealed class FmgGrid
    {
        public string Sampling { get; set; } = "square";
        public double Spacing { get; set; }
        public int CellsX { get; set; }
        public int CellsY { get; set; }
        public FmgPoint[] Points { get; set; } = Array.Empty<FmgPoint>();
        public FmgPoint[] Boundary { get; set; } = Array.Empty<FmgPoint>();
        public List<object?> Features { get; set; } = new();
        public FmgVoronoiCells Cells { get; set; } = new();
        public FmgVoronoiVertices Vertices { get; set; } = new();
    }

    /// <summary>
    /// Packed cell attributes.
    /// </summary>
    public sealed class FmgPackCells : FmgVoronoiCells
    {
        public FmgPoint[] Positions { get; set; } = Array.Empty<FmgPoint>();
        public uint[] GridParent { get; set; } = Array.Empty<uint>();
        public byte[] Biome { get; set; } = Array.Empty<byte>();
        public ushort[] Burg { get; set; } = Array.Empty<ushort>();
        public ushort[] Culture { get; set; } = Array.Empty<ushort>();
        public ushort[] State { get; set; } = Array.Empty<ushort>();
        public ushort[] Province { get; set; } = Array.Empty<ushort>();
        public ushort[] Religion { get; set; } = Array.Empty<ushort>();
        public ushort[] River { get; set; } = Array.Empty<ushort>();
        public ushort[] Flux { get; set; } = Array.Empty<ushort>();
        public ushort[] Confluence { get; set; } = Array.Empty<ushort>();
        public short[] Score { get; set; } = Array.Empty<short>();
        public float[] Population { get; set; } = Array.Empty<float>();
    }

    /// <summary>
    /// Label override stored on an entity (state/burg/river/…) or as part of an added label.
    /// </summary>
    public sealed class FmgLabelData
    {
        public string? Text { get; set; }
        public string? Group { get; set; }
        public bool Hidden { get; set; }
        public double? Dx { get; set; }
        public double? Dy { get; set; }
        public float? FontSize { get; set; }
        public float? LetterSpacing { get; set; }
        public float? StartOffset { get; set; }
        public double[][]? PathPoints { get; set; }
    }

    /// <summary>
    /// Named entity with optional color (states, provinces, biomes, …).
    /// </summary>
    public sealed class FmgNamedEntity
    {
        [JsonPropertyName("i")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("color")]
        public string? Color { get; set; }

        [JsonPropertyName("fullName")]
        public string? FullName { get; set; }

        [JsonPropertyName("removed")]
        public bool Removed { get; set; }

        [JsonPropertyName("center")]
        public int Center { get; set; }

        [JsonPropertyName("pole")]
        public double[]? Pole { get; set; }

        [JsonPropertyName("state")]
        public int State { get; set; }

        [JsonPropertyName("cells")]
        public int Cells { get; set; }

        public FmgLabelData? Label { get; set; }
    }

    /// <summary>
    /// Settlement (burg) from pack.burgs.
    /// </summary>
    public sealed class FmgBurg
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public string? Group { get; set; }
        public bool Capital { get; set; }
        public bool Removed { get; set; }
        public FmgLabelData? Label { get; set; }
    }

    /// <summary>
    /// Free-standing custom label (pack.addedLabels / record 47).
    /// </summary>
    public sealed class FmgAddedLabel
    {
        public int Id { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public FmgLabelData Label { get; set; } = new();
        public string? Note { get; set; }
    }

    /// <summary>
    /// Pack feature (ocean / lake / island) from record 12.
    /// </summary>
    public sealed class FmgFeature
    {
        public int Id { get; set; }
        public string Type { get; set; } = "";
        public bool Land { get; set; }
        public bool Border { get; set; }
        public int Cells { get; set; }
        public int FirstCell { get; set; }
        public int[] Vertices { get; set; } = Array.Empty<int>();
        public double Area { get; set; }
        public int[] Shoreline { get; set; } = Array.Empty<int>();
        public double Height { get; set; }
        public string? Subtype { get; set; }
        public string? Group { get; set; }
        public string? Name { get; set; }
        public string[] Tags { get; set; } = Array.Empty<string>();
        public double Temp { get; set; }
        public double Flux { get; set; }
        public double Evaporation { get; set; }
        public int[] Inlets { get; set; } = Array.Empty<int>();
        public int? Outlet { get; set; }
        public bool Closed { get; set; }
        public string? Note { get; set; }
        public bool Removed { get; set; }
    }

    /// <summary>
    /// Pack graph after repacking.
    /// </summary>
    public sealed class FmgPack
    {
        public FmgPackCells Cells { get; set; } = new();
        public FmgVoronoiVertices Vertices { get; set; } = new();
        public List<FmgNamedEntity> Biomes { get; set; } = new();
        public List<FmgNamedEntity> States { get; set; } = new();
        public List<FmgNamedEntity> Provinces { get; set; } = new();
        public List<FmgFeature?> Features { get; set; } = new();
        public List<object?> Cultures { get; set; } = new();
        public List<FmgBurg> Burgs { get; set; } = new();
        public List<object?> Religions { get; set; } = new();
        public List<FmgRiver> Rivers { get; set; } = new();
        public List<FmgAddedLabel> AddedLabels { get; set; } = new();
    }

    /// <summary>
    /// Parsed map settings (subset of options.map).
    /// </summary>
    public sealed class FmgMapSettings
    {
        [JsonPropertyName("seed")]
        public string? Seed { get; set; }

        [JsonPropertyName("graph")]
        public FmgGraphSettings? Graph { get; set; }

        [JsonPropertyName("lore")]
        public FmgLoreSettings? Lore { get; set; }

        [JsonPropertyName("labels")]
        public FmgLabelsOptions? Labels { get; set; }
    }

    /// <summary>options.map.labels — ordered label groups.</summary>
    public sealed class FmgLabelsOptions
    {
        [JsonPropertyName("groups")]
        public List<FmgLabelGroupOptions> Groups { get; set; } = new();
    }

    /// <summary>One FMG label group definition (name like "Зона", type like "added").</summary>
    public sealed class FmgLabelGroupOptions
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("isDefault")]
        public bool IsDefault { get; set; }

        [JsonPropertyName("active")]
        public bool? Active { get; set; }
    }

    /// <summary>
    /// Graph settings.
    /// </summary>
    public sealed class FmgGraphSettings
    {
        [JsonPropertyName("width")]
        public double Width { get; set; } = 1280;

        [JsonPropertyName("height")]
        public double Height { get; set; } = 800;

        [JsonPropertyName("points")]
        public int Points { get; set; } = 10000;

        [JsonPropertyName("sampling")]
        public string Sampling { get; set; } = "square";

        [JsonPropertyName("jitter")]
        public double Jitter { get; set; } = FmgConstants.DefaultJitter;
    }

    /// <summary>
    /// Lore settings.
    /// </summary>
    public sealed class FmgLoreSettings
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    /// <summary>
    /// DTO for grid general record (JSON).
    /// </summary>
    public sealed class FmgGridGeneralDto
    {
        [JsonPropertyName("spacing")]
        public double Spacing { get; set; }

        [JsonPropertyName("cellsX")]
        public int CellsX { get; set; }

        [JsonPropertyName("cellsY")]
        public int CellsY { get; set; }

        [JsonPropertyName("boundary")]
        public double[][]? Boundary { get; set; }

        [JsonPropertyName("points")]
        public double[][]? Points { get; set; }

        [JsonPropertyName("features")]
        public List<object?>? Features { get; set; }
    }

    /// <summary>
    /// Parsed river entity from pack.rivers.
    /// </summary>
    public sealed class FmgRiver
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Group { get; set; }
        public int[] Cells { get; set; } = Array.Empty<int>();
        public double[][]? Points { get; set; }
        public double Width { get; set; } = 1;
        public double SourceWidth { get; set; }
        public bool Removed { get; set; }
        public FmgLabelData? Label { get; set; }
    }

    /// <summary>FMG label types → map layers.</summary>
    public static class FmgLabelTypes
    {
        public const string State = "state";
        public const string Province = "province";
        public const string Burg = "burg";
        public const string River = "river";
        public const string Added = "added";

        public static readonly string[] All = { State, Province, Burg, River, Added };
    }
}
