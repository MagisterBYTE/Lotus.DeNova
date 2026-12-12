using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// JSON сериализация / десериализация <see cref="WorldProject"/>.
    /// </summary>
    public static class XWorldProjectJson
    {
        #region Const
        /// <summary>
        /// Текущая версия формата документа проекта.
        /// </summary>
        public const int CurrentVersion = 1;
        #endregion

        #region Static fields
        /// <summary>
        /// Общие опции JSON.
        /// </summary>
        private static readonly JsonSerializerOptions JsonOptions = CreateOptions();
        #endregion

        #region Static methods
        /// <summary>
        /// Создать опции сериализации.
        /// </summary>
        private static JsonSerializerOptions CreateOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        /// <summary>
        /// Сериализовать проект в JSON-строку.
        /// </summary>
        public static string Serialize(WorldProject project)
        {
            ArgumentNullException.ThrowIfNull(project);
            return JsonSerializer.Serialize(ToDocument(project), JsonOptions);
        }

        /// <summary>
        /// Сериализовать проект в поток.
        /// </summary>
        public static void Serialize(WorldProject project, Stream stream)
        {
            ArgumentNullException.ThrowIfNull(project);
            ArgumentNullException.ThrowIfNull(stream);
            JsonSerializer.Serialize(stream, ToDocument(project), JsonOptions);
        }

        /// <summary>
        /// Десериализовать проект из JSON-строки (без RebuildTree).
        /// </summary>
        public static WorldProject Deserialize(string json)
        {
            ArgumentNullException.ThrowIfNull(json);
            var document = JsonSerializer.Deserialize<WorldProjectJsonDocument>(json, JsonOptions)
                ?? throw new InvalidOperationException("WorldProject JSON document is empty.");
            return FromDocument(document);
        }

        /// <summary>
        /// Десериализовать проект из потока (без RebuildTree).
        /// </summary>
        public static WorldProject Deserialize(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            var document = JsonSerializer.Deserialize<WorldProjectJsonDocument>(stream, JsonOptions)
                ?? throw new InvalidOperationException("WorldProject JSON document is empty.");
            return FromDocument(document);
        }

        /// <summary>
        /// Построить DTO из проекта.
        /// </summary>
        public static WorldProjectJsonDocument ToDocument(WorldProject project)
        {
            ArgumentNullException.ThrowIfNull(project);

            var document = new WorldProjectJsonDocument
            {
                Version = CurrentVersion,
                Name = project.Name,
                ActiveLayerPresetId = project.ActiveLayerPresetId,
            };

            for (var i = 0; i < project.LayerPresets.Count; i++)
            {
                var preset = project.LayerPresets[i];
                var dto = new LayerPresetJsonDto
                {
                    Id = preset.Id,
                    Name = preset.Name,
                };
                for (var e = 0; e < preset.Entries.Count; e++)
                {
                    var entry = preset.Entries[e];
                    dto.Entries.Add(new LayerPresetEntryJsonDto
                    {
                        LayerId = entry.LayerId,
                        Visible = entry.Visible
                    });
                }

                document.LayerPresets.Add(dto);
            }

            if (project.Map.Data != null)
                document.MapData = XMapDataJson.ToDocument(project.Map.Data);

            return document;
        }

        /// <summary>
        /// Восстановить проект из DTO (без RebuildTree / Apply).
        /// </summary>
        public static WorldProject FromDocument(WorldProjectJsonDocument document)
        {
            ArgumentNullException.ThrowIfNull(document);
            if (document.Version > CurrentVersion)
            {
                throw new NotSupportedException(
                    $"WorldProject JSON version {document.Version} is newer than supported {CurrentVersion}.");
            }

            var map = new WorldMap { Name = document.Name };
            if (document.MapData != null)
                map.Data = XMapDataJson.FromDocument(document.MapData);

            var project = WorldProject.Create(map, document.Name, rebuildTree: false);

            var presets = new List<LayerPreset>();
            for (var i = 0; i < document.LayerPresets.Count; i++)
            {
                var dto = document.LayerPresets[i];
                if (string.IsNullOrWhiteSpace(dto.Id))
                    continue;

                var entries = new List<LayerPresetEntry>(dto.Entries.Count);
                for (var e = 0; e < dto.Entries.Count; e++)
                {
                    var entryDto = dto.Entries[e];
                    if (string.IsNullOrWhiteSpace(entryDto.LayerId))
                        continue;
                    entries.Add(new LayerPresetEntry(entryDto.LayerId, entryDto.Visible));
                }

                presets.Add(new LayerPreset(dto.Id, dto.Name, entries));
            }

            project.SetLayerPresetsFromLoad(presets, document.ActiveLayerPresetId);
            return project;
        }
        #endregion
    }
}
