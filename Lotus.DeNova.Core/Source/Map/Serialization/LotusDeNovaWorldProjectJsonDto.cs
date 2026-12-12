using System.Text.Json.Serialization;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Корневой DTO JSON-документа проекта карты мира.
    /// </summary>
    public sealed class WorldProjectJsonDocument
    {
        /// <summary>
        /// Версия формата.
        /// </summary>
        [JsonPropertyName("version")]
        public int Version { get; set; } = XWorldProjectJson.CurrentVersion;

        /// <summary>
        /// Имя проекта.
        /// </summary>
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Id активного набора слоёв.
        /// </summary>
        [JsonPropertyName("activeLayerPresetId")]
        public string? ActiveLayerPresetId { get; set; }

        /// <summary>
        /// Наборы слоёв.
        /// </summary>
        [JsonPropertyName("layerPresets")]
        public List<LayerPresetJsonDto> LayerPresets { get; set; } = new();

        /// <summary>
        /// Данные карты (поля, слои, объекты).
        /// </summary>
        [JsonPropertyName("mapData")]
        public MapDataJsonDocument? MapData { get; set; }
    }

    /// <summary>
    /// DTO набора слоёв.
    /// </summary>
    public sealed class LayerPresetJsonDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("entries")]
        public List<LayerPresetEntryJsonDto> Entries { get; set; } = new();
    }

    /// <summary>
    /// DTO элемента набора слоёв.
    /// </summary>
    public sealed class LayerPresetEntryJsonDto
    {
        [JsonPropertyName("layerId")]
        public string LayerId { get; set; } = string.Empty;

        [JsonPropertyName("visible")]
        public bool Visible { get; set; } = true;
    }
}
