using System.Text.Json.Serialization;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Корневой DTO JSON-документа карты (versioned flat format).
    /// </summary>
    public sealed class MapDataJsonDocument
    {
        /// <summary>
        /// Версия формата.
        /// </summary>
        [JsonPropertyName("version")]
        public int Version { get; set; } = XMapDataJson.CurrentVersion;

        /// <summary>
        /// Имя набора данных.
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Активный набор слоёв.
        /// </summary>
        [JsonPropertyName("activeLayerSetId")]
        public string? ActiveLayerSetId { get; set; }

        /// <summary>
        /// Корневые наборы слоёв.
        /// </summary>
        [JsonPropertyName("rootLayerSetIds")]
        public List<string> RootLayerSetIds { get; set; } = new();

        /// <summary>
        /// Стили.
        /// </summary>
        [JsonPropertyName("styles")]
        public List<MapStyleJsonDto> Styles { get; set; } = new();

        /// <summary>
        /// Поля.
        /// </summary>
        [JsonPropertyName("fields")]
        public List<MapFieldJsonDto> Fields { get; set; } = new();

        /// <summary>
        /// Слои.
        /// </summary>
        [JsonPropertyName("layers")]
        public List<MapLayerJsonDto> Layers { get; set; } = new();

        /// <summary>
        /// Наборы слоёв.
        /// </summary>
        [JsonPropertyName("layerSets")]
        public List<MapLayerSetJsonDto> LayerSets { get; set; } = new();

        /// <summary>
        /// Объекты.
        /// </summary>
        [JsonPropertyName("objects")]
        public List<MapObjectJsonDto> Objects { get; set; } = new();
    }

    /// <summary>
    /// DTO стиля.
    /// </summary>
    public sealed class MapStyleJsonDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("kind")]
        public string Kind { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("group")]
        public string? Group { get; set; }

        [JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        [JsonPropertyName("color")]
        public string? Color { get; set; }

        [JsonPropertyName("width")]
        public float? Width { get; set; }

        [JsonPropertyName("size")]
        public float? Size { get; set; }

        [JsonPropertyName("fontFamily")]
        public string? FontFamily { get; set; }

        [JsonPropertyName("fontSize")]
        public float? FontSize { get; set; }

        [JsonPropertyName("letterSpacing")]
        public float? LetterSpacing { get; set; }

        [JsonPropertyName("pattern")]
        public string? Pattern { get; set; }

        [JsonPropertyName("dashPattern")]
        public float[]? DashPattern { get; set; }

        [JsonPropertyName("dashOffset")]
        public float? DashOffset { get; set; }

        [JsonPropertyName("cap")]
        public string? Cap { get; set; }

        [JsonPropertyName("join")]
        public string? Join { get; set; }

        [JsonPropertyName("fillKind")]
        public string? FillKind { get; set; }

        [JsonPropertyName("fillPattern")]
        public string? FillPattern { get; set; }

        [JsonPropertyName("patternScale")]
        public float? PatternScale { get; set; }

        [JsonPropertyName("patternColor")]
        public string? PatternColor { get; set; }

        [JsonPropertyName("border")]
        public MapStyleJsonDto? Border { get; set; }
    }

    /// <summary>
    /// DTO логического поля.
    /// </summary>
    public sealed class MapFieldJsonDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("group")]
        public string? Group { get; set; }

        [JsonPropertyName("visible")]
        public bool Visible { get; set; } = true;

        [JsonPropertyName("transparency")]
        public int Transparency { get; set; }

        [JsonPropertyName("offsetX")]
        public double OffsetX { get; set; }

        [JsonPropertyName("offsetY")]
        public double OffsetY { get; set; }

        [JsonPropertyName("rotation")]
        public double Rotation { get; set; }

        [JsonPropertyName("voronoi")]
        public VoronoiFieldJsonDto? Voronoi { get; set; }
    }

    /// <summary>
    /// DTO геометрии Вороного.
    /// </summary>
    public sealed class VoronoiFieldJsonDto
    {
        [JsonPropertyName("width")]
        public double Width { get; set; }

        [JsonPropertyName("height")]
        public double Height { get; set; }

        [JsonPropertyName("spacing")]
        public double Spacing { get; set; }

        [JsonPropertyName("sites")]
        public List<MapVec2JsonDto> Sites { get; set; } = new();

        [JsonPropertyName("boundary")]
        public List<MapVec2JsonDto> Boundary { get; set; } = new();

        [JsonPropertyName("cells")]
        public VoronoiCellsJsonDto Cells { get; set; } = new();

        [JsonPropertyName("vertices")]
        public VoronoiVerticesJsonDto Vertices { get; set; } = new();
    }

    /// <summary>
    /// DTO топологии ячеек.
    /// </summary>
    public sealed class VoronoiCellsJsonDto
    {
        [JsonPropertyName("indexes")]
        public int[] Indexes { get; set; } = [];

        [JsonPropertyName("stableIds")]
        public int[]? StableIds { get; set; }

        [JsonPropertyName("vertexIds")]
        public int[][] VertexIds { get; set; } = [];

        [JsonPropertyName("neighbors")]
        public int[][] Neighbors { get; set; } = [];

        [JsonPropertyName("border")]
        public int[] Border { get; set; } = [];

        [JsonPropertyName("height")]
        public float[] Height { get; set; } = [];
    }

    /// <summary>
    /// DTO топологии вершин.
    /// </summary>
    public sealed class VoronoiVerticesJsonDto
    {
        [JsonPropertyName("positions")]
        public List<MapVec2JsonDto> Positions { get; set; } = new();

        [JsonPropertyName("neighborVertices")]
        public int[][] NeighborVertices { get; set; } = [];

        [JsonPropertyName("adjacentCells")]
        public int[][] AdjacentCells { get; set; } = [];
    }

    /// <summary>
    /// DTO точки 2D.
    /// </summary>
    public sealed class MapVec2JsonDto
    {
        [JsonPropertyName("x")]
        public double X { get; set; }

        [JsonPropertyName("y")]
        public double Y { get; set; }
    }

    /// <summary>
    /// DTO слоя.
    /// </summary>
    public sealed class MapLayerJsonDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("group")]
        public string? Group { get; set; }

        [JsonPropertyName("visible")]
        public bool Visible { get; set; } = true;

        [JsonPropertyName("transparency")]
        public int Transparency { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }

        [JsonPropertyName("parentSetId")]
        public string? ParentSetId { get; set; }

        [JsonPropertyName("objectIds")]
        public List<string> ObjectIds { get; set; } = new();
    }

    /// <summary>
    /// DTO набора слоёв.
    /// </summary>
    public sealed class MapLayerSetJsonDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("group")]
        public string? Group { get; set; }

        [JsonPropertyName("visible")]
        public bool Visible { get; set; } = true;

        [JsonPropertyName("transparency")]
        public int Transparency { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }

        [JsonPropertyName("parentSetId")]
        public string? ParentSetId { get; set; }

        [JsonPropertyName("children")]
        public List<MapLayerChildJsonDto> Children { get; set; } = new();
    }

    /// <summary>
    /// DTO дочернего узла набора слоёв.
    /// </summary>
    public sealed class MapLayerChildJsonDto
    {
        /// <summary>
        /// Тип: <c>layer</c> или <c>set</c>.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO объекта карты.
    /// </summary>
    public sealed class MapObjectJsonDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("geometryType")]
        public string GeometryType { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("group")]
        public string? Group { get; set; }

        [JsonPropertyName("visible")]
        public bool Visible { get; set; } = true;

        [JsonPropertyName("transparency")]
        public int Transparency { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }

        [JsonPropertyName("layerId")]
        public string? LayerId { get; set; }

        [JsonPropertyName("styleId")]
        public string? StyleId { get; set; }

        [JsonPropertyName("fillColor")]
        public string? FillColor { get; set; }

        [JsonPropertyName("strokeColor")]
        public string? StrokeColor { get; set; }

        [JsonPropertyName("parentListId")]
        public string? ParentListId { get; set; }

        [JsonPropertyName("fieldId")]
        public string? FieldId { get; set; }

        [JsonPropertyName("cellIds")]
        public int[]? CellIds { get; set; }

        [JsonPropertyName("anchor")]
        public MapAnchorJsonDto? Anchor { get; set; }

        [JsonPropertyName("anchors")]
        public List<MapAnchorJsonDto>? Anchors { get; set; }

        [JsonPropertyName("childIds")]
        public List<string>? ChildIds { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonPropertyName("offsetX")]
        public double? OffsetX { get; set; }

        [JsonPropertyName("offsetY")]
        public double? OffsetY { get; set; }

        [JsonPropertyName("fontSizePercent")]
        public float? FontSizePercent { get; set; }

        [JsonPropertyName("letterSpacing")]
        public float? LetterSpacing { get; set; }

        [JsonPropertyName("startOffsetPercent")]
        public float? StartOffsetPercent { get; set; }
    }

    /// <summary>
    /// DTO якоря Вороного.
    /// </summary>
    public sealed class MapAnchorJsonDto
    {
        [JsonPropertyName("kind")]
        public string Kind { get; set; } = string.Empty;

        [JsonPropertyName("index")]
        public int Index { get; set; }
    }
}
