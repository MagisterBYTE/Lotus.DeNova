using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

using Lotus.Core;
using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// JSON сериализация / десериализация <see cref="MapData"/> (flat tables + Id links).
    /// </summary>
    public static class XMapDataJson
    {
        #region Const
        /// <summary>
        /// Текущая версия формата документа.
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
        /// Сериализовать <see cref="MapData"/> в JSON-строку.
        /// </summary>
        /// <param name="mapData">Данные карты.</param>
        /// <returns>JSON.</returns>
        public static string Serialize(MapData mapData)
        {
            ArgumentNullException.ThrowIfNull(mapData);
            var document = ToDocument(mapData);
            return JsonSerializer.Serialize(document, JsonOptions);
        }

        /// <summary>
        /// Сериализовать <see cref="MapData"/> в поток.
        /// </summary>
        /// <param name="mapData">Данные карты.</param>
        /// <param name="stream">Целевой поток.</param>
        public static void Serialize(MapData mapData, Stream stream)
        {
            ArgumentNullException.ThrowIfNull(mapData);
            ArgumentNullException.ThrowIfNull(stream);
            var document = ToDocument(mapData);
            JsonSerializer.Serialize(stream, document, JsonOptions);
        }

        /// <summary>
        /// Десериализовать <see cref="MapData"/> из JSON-строки.
        /// </summary>
        /// <param name="json">JSON.</param>
        /// <returns>Данные карты.</returns>
        public static MapData Deserialize(string json)
        {
            ArgumentNullException.ThrowIfNull(json);
            var document = JsonSerializer.Deserialize<MapDataJsonDocument>(json, JsonOptions)
                ?? throw new InvalidOperationException("Map JSON document is empty.");
            return FromDocument(document);
        }

        /// <summary>
        /// Десериализовать <see cref="MapData"/> из потока.
        /// </summary>
        /// <param name="stream">Исходный поток.</param>
        /// <returns>Данные карты.</returns>
        public static MapData Deserialize(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            var document = JsonSerializer.Deserialize<MapDataJsonDocument>(stream, JsonOptions)
                ?? throw new InvalidOperationException("Map JSON document is empty.");
            return FromDocument(document);
        }

        /// <summary>
        /// Построить DTO-документ из <see cref="MapData"/>.
        /// </summary>
        /// <param name="mapData">Данные карты.</param>
        /// <returns>DTO.</returns>
        public static MapDataJsonDocument ToDocument(MapData mapData)
        {
            ArgumentNullException.ThrowIfNull(mapData);

            var document = new MapDataJsonDocument
            {
                Version = CurrentVersion,
                Name = mapData.Name,
                ActiveLayerSetId = mapData.ActiveLayerSetId
            };

            for (var i = 0; i < mapData.RootLayerSetIds.Count; i++)
                document.RootLayerSetIds.Add(mapData.RootLayerSetIds[i]);

            for (var i = 0; i < mapData.Styles.Count; i++)
                document.Styles.Add(ToStyleDto(mapData.Styles[i]));

            for (var i = 0; i < mapData.Fields.Count; i++)
                document.Fields.Add(ToFieldDto(mapData.Fields[i]));

            for (var i = 0; i < mapData.Layers.Count; i++)
                document.Layers.Add(ToLayerDto(mapData.Layers[i]));

            for (var i = 0; i < mapData.LayerSets.Count; i++)
                document.LayerSets.Add(ToLayerSetDto(mapData.LayerSets[i]));

            for (var i = 0; i < mapData.Objects.Count; i++)
                document.Objects.Add(ToObjectDto(mapData.Objects[i]));

            return document;
        }

        /// <summary>
        /// Восстановить <see cref="MapData"/> из DTO-документа.
        /// </summary>
        /// <param name="document">DTO.</param>
        /// <returns>Данные карты.</returns>
        public static MapData FromDocument(MapDataJsonDocument document)
        {
            ArgumentNullException.ThrowIfNull(document);
            if (document.Version > CurrentVersion)
            {
                throw new NotSupportedException(
                    $"Map JSON version <{document.Version}> is newer than supported <{CurrentVersion}>.");
            }

            var mapData = new MapData
            {
                Name = document.Name
            };

            mapData.SuspendReferenceResolve();
            try
            {
                for (var i = 0; i < document.Styles.Count; i++)
                    mapData.AddStyle(FromStyleDto(document.Styles[i]));

                for (var i = 0; i < document.Fields.Count; i++)
                    mapData.AddField(FromFieldDto(document.Fields[i]));

                for (var i = 0; i < document.Layers.Count; i++)
                {
                    var layerDto = document.Layers[i];
                    var layer = new MapLayer(layerDto.Id)
                    {
                        Name = layerDto.Name,
                        Group = layerDto.Group,
                        Visible = layerDto.Visible,
                        Transparency = layerDto.Transparency,
                        Order = layerDto.Order,
                        ParentSetId = layerDto.ParentSetId
                    };
                    mapData.AddLayer(layer);
                }

                for (var i = 0; i < document.LayerSets.Count; i++)
                {
                    var setDto = document.LayerSets[i];
                    var set = new MapLayerSet(setDto.Id)
                    {
                        Name = setDto.Name,
                        Group = setDto.Group,
                        Visible = setDto.Visible,
                        Transparency = setDto.Transparency,
                        Order = setDto.Order,
                        ParentSetId = setDto.ParentSetId
                    };
                    mapData.AddLayerSet(set);
                }

                for (var i = 0; i < document.Objects.Count; i++)
                    mapData.AddObject(FromObjectDto(document.Objects[i]));

                // Иерархия LayerSet.children
                for (var i = 0; i < document.LayerSets.Count; i++)
                {
                    var setDto = document.LayerSets[i];
                    var set = mapData.FindLayerSet(setDto.Id);
                    if (set == null)
                        continue;

                    for (var c = 0; c < setDto.Children.Count; c++)
                    {
                        var child = setDto.Children[c];
                        if (string.Equals(child.Type, "layer", StringComparison.OrdinalIgnoreCase))
                        {
                            var layer = mapData.FindLayer(child.Id);
                            if (layer != null)
                                set.Add(layer);
                        }
                        else if (string.Equals(child.Type, "set", StringComparison.OrdinalIgnoreCase))
                        {
                            var childSet = mapData.FindLayerSet(child.Id);
                            if (childSet != null)
                                set.Add(childSet);
                        }
                    }
                }

                // Членство объектов в слоях (порядок)
                for (var i = 0; i < document.Layers.Count; i++)
                {
                    var layerDto = document.Layers[i];
                    var layer = mapData.FindLayer(layerDto.Id);
                    if (layer == null)
                        continue;

                    for (var o = 0; o < layerDto.ObjectIds.Count; o++)
                    {
                        if (!Guid.TryParse(layerDto.ObjectIds[o], out var objectId))
                            continue;
                        var mapObject = mapData.FindObject(objectId);
                        if (mapObject != null)
                            layer.Add(mapObject);
                    }
                }

                // Членство в MapListObject
                for (var i = 0; i < document.Objects.Count; i++)
                {
                    var objectDto = document.Objects[i];
                    if (objectDto.ChildIds == null || objectDto.ChildIds.Count == 0)
                        continue;
                    if (!Guid.TryParse(objectDto.Id, out var listId))
                        continue;
                    if (mapData.FindObject(listId) is not MapListObject listObject)
                        continue;

                    for (var c = 0; c < objectDto.ChildIds.Count; c++)
                    {
                        if (!Guid.TryParse(objectDto.ChildIds[c], out var childId))
                            continue;
                        var child = mapData.FindObject(childId);
                        if (child != null)
                            listObject.Add(child);
                    }
                }

                for (var i = 0; i < document.RootLayerSetIds.Count; i++)
                    mapData.AddRootLayerSetId(document.RootLayerSetIds[i]);

                mapData.ActiveLayerSetId = document.ActiveLayerSetId;
                mapData.SortLayersByOrder();
            }
            finally
            {
                mapData.ResumeReferenceResolve();
            }

            mapData.ResolveAllReferences();
            return mapData;
        }
        #endregion

        #region Style mapping
        /// <summary>
        /// Стиль → DTO.
        /// </summary>
        private static MapStyleJsonDto ToStyleDto(MapStyleBase style)
        {
            var dto = new MapStyleJsonDto
            {
                Id = style.Id,
                Name = style.Name,
                Group = style.Group
            };

            switch (style)
            {
                case MapStylePoint point:
                    dto.Kind = "point";
                    dto.Color = ColorToString(point.Color);
                    dto.Size = point.Size;
                    dto.Pattern = point.Pattern.ToString();
                    break;

                case MapStyleLine line:
                    dto.Kind = "line";
                    WriteLineStyle(dto, line);
                    break;

                case MapStyleArea area:
                    dto.Kind = "area";
                    dto.Color = ColorToString(area.Color);
                    dto.FillKind = area.FillKind.ToString();
                    dto.FillPattern = area.Pattern.ToString();
                    dto.PatternScale = area.PatternScale;
                    if (area.PatternColor.HasValue)
                        dto.PatternColor = ColorToString(area.PatternColor.Value);
                    dto.Border = ToStyleDto(area.Border);
                    dto.Border.Kind = "line";
                    break;

                case MapStyleText text:
                    dto.Kind = "text";
                    dto.Color = ColorToString(text.Color);
                    dto.FontFamily = text.FontFamily;
                    dto.FontSize = text.FontSize;
                    dto.LetterSpacing = text.LetterSpacing;
                    break;

                default:
                    dto.Kind = style.GetType().Name;
                    break;
            }

            return dto;
        }

        /// <summary>
        /// Записать поля линейного стиля в DTO.
        /// </summary>
        private static void WriteLineStyle(MapStyleJsonDto dto, MapStyleLine line)
        {
            dto.Enabled = line.Enabled;
            dto.Color = ColorToString(line.Color);
            dto.Width = line.Width;
            dto.Pattern = line.Pattern.ToString();
            dto.DashPattern = line.DashPattern;
            dto.DashOffset = line.DashOffset;
            dto.Cap = line.Cap.ToString();
            dto.Join = line.Join.ToString();
        }

        /// <summary>
        /// DTO → стиль.
        /// </summary>
        private static MapStyleBase FromStyleDto(MapStyleJsonDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Id))
                throw new InvalidOperationException("Style id is required.");

            var kind = dto.Kind?.Trim().ToLowerInvariant() ?? string.Empty;
            switch (kind)
            {
                case "point":
                {
                    var point = new MapStylePoint(dto.Id)
                    {
                        Name = dto.Name,
                        Group = dto.Group,
                        Size = dto.Size ?? 4f
                    };
                    if (!string.IsNullOrEmpty(dto.Color))
                        point.Color = ColorFromString(dto.Color);
                    if (Enum.TryParse<TMapStrokePattern>(dto.Pattern, true, out var pattern))
                        point.Pattern = pattern;
                    return point;
                }

                case "line":
                {
                    var line = new MapStyleLine(dto.Id)
                    {
                        Name = dto.Name,
                        Group = dto.Group
                    };
                    ReadLineStyle(dto, line);
                    return line;
                }

                case "area":
                {
                    MapStyleLine border;
                    if (dto.Border != null)
                    {
                        border = dto.Border.Id.Length > 0
                            ? new MapStyleLine(dto.Border.Id)
                            : new MapStyleLine(dto.Id + ".border");
                        border.Name = dto.Border.Name;
                        border.Group = dto.Border.Group;
                        ReadLineStyle(dto.Border, border);
                    }
                    else
                    {
                        border = new MapStyleLine(dto.Id + ".border");
                    }

                    var area = new MapStyleArea(dto.Id, border)
                    {
                        Name = dto.Name,
                        Group = dto.Group,
                        PatternScale = dto.PatternScale ?? 8f
                    };
                    if (!string.IsNullOrEmpty(dto.Color))
                        area.Color = ColorFromString(dto.Color);
                    if (Enum.TryParse<TMapFillKind>(dto.FillKind, true, out var fillKind))
                        area.FillKind = fillKind;
                    if (Enum.TryParse<TMapFillPattern>(dto.FillPattern, true, out var fillPattern))
                        area.Pattern = fillPattern;
                    if (!string.IsNullOrEmpty(dto.PatternColor))
                        area.PatternColor = ColorFromString(dto.PatternColor);
                    return area;
                }

                case "text":
                {
                    var text = new MapStyleText(dto.Id)
                    {
                        Name = dto.Name,
                        Group = dto.Group,
                        FontFamily = dto.FontFamily ?? MapStyleText.DefaultFontFamily,
                        FontSize = dto.FontSize ?? MapStyleText.DefaultFontSize,
                        LetterSpacing = dto.LetterSpacing ?? 0f
                    };
                    if (!string.IsNullOrEmpty(dto.Color))
                        text.Color = ColorFromString(dto.Color);
                    return text;
                }

                default:
                    throw new NotSupportedException($"Unknown style kind <{dto.Kind}>.");
            }
        }

        /// <summary>
        /// Прочитать поля линейного стиля из DTO.
        /// </summary>
        private static void ReadLineStyle(MapStyleJsonDto dto, MapStyleLine line)
        {
            if (dto.Enabled.HasValue)
                line.Enabled = dto.Enabled.Value;
            if (!string.IsNullOrEmpty(dto.Color))
                line.Color = ColorFromString(dto.Color);
            if (dto.Width.HasValue)
                line.Width = dto.Width.Value;
            if (Enum.TryParse<TMapStrokePattern>(dto.Pattern, true, out var pattern))
                line.Pattern = pattern;
            line.DashPattern = dto.DashPattern;
            if (dto.DashOffset.HasValue)
                line.DashOffset = dto.DashOffset.Value;
            if (Enum.TryParse<TMapLineCap>(dto.Cap, true, out var cap))
                line.Cap = cap;
            if (Enum.TryParse<TMapLineJoin>(dto.Join, true, out var join))
                line.Join = join;
        }
        #endregion

        #region Field mapping
        /// <summary>
        /// Поле → DTO.
        /// </summary>
        private static MapFieldJsonDto ToFieldDto(MapField field)
        {
            return new MapFieldJsonDto
            {
                Id = field.Id,
                Name = field.Name,
                Group = field.Group,
                Visible = field.Visible,
                Transparency = field.Transparency,
                OffsetX = field.OffsetX,
                OffsetY = field.OffsetY,
                Rotation = field.Rotation,
                Voronoi = ToVoronoiDto(field.Voronoi)
            };
        }

        /// <summary>
        /// DTO → поле.
        /// </summary>
        private static MapField FromFieldDto(MapFieldJsonDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Id))
                throw new InvalidOperationException("Field id is required.");

            var voronoi = dto.Voronoi != null ? FromVoronoiDto(dto.Voronoi) : new VoronoiField();
            return new MapField(dto.Id, voronoi)
            {
                Name = dto.Name,
                Group = dto.Group,
                Visible = dto.Visible,
                Transparency = dto.Transparency,
                OffsetX = dto.OffsetX,
                OffsetY = dto.OffsetY,
                Rotation = dto.Rotation
            };
        }

        /// <summary>
        /// Voronoi → DTO.
        /// </summary>
        private static VoronoiFieldJsonDto ToVoronoiDto(VoronoiField voronoi)
        {
            voronoi.EnsureStableIds();
            var dto = new VoronoiFieldJsonDto
            {
                Width = voronoi.Width,
                Height = voronoi.Height,
                Spacing = voronoi.Spacing,
                Cells = new VoronoiCellsJsonDto
                {
                    Indexes = voronoi.Cells.Indexes,
                    StableIds = voronoi.Cells.StableIds,
                    VertexIds = voronoi.Cells.VertexIds,
                    Neighbors = voronoi.Cells.Neighbors,
                    Border = voronoi.Cells.Border,
                    Height = voronoi.Cells.Height
                },
                Vertices = new VoronoiVerticesJsonDto
                {
                    NeighborVertices = voronoi.Vertices.NeighborVertices,
                    AdjacentCells = voronoi.Vertices.AdjacentCells
                }
            };

            for (var i = 0; i < voronoi.Sites.Length; i++)
                dto.Sites.Add(ToVec2(voronoi.Sites[i]));
            for (var i = 0; i < voronoi.Boundary.Length; i++)
                dto.Boundary.Add(ToVec2(voronoi.Boundary[i]));
            for (var i = 0; i < voronoi.Vertices.Positions.Length; i++)
                dto.Vertices.Positions.Add(ToVec2(voronoi.Vertices.Positions[i]));

            return dto;
        }

        /// <summary>
        /// DTO → Voronoi.
        /// </summary>
        private static VoronoiField FromVoronoiDto(VoronoiFieldJsonDto dto)
        {
            var sites = new Vector2D[dto.Sites.Count];
            for (var i = 0; i < dto.Sites.Count; i++)
                sites[i] = FromVec2(dto.Sites[i]);

            var boundary = new Vector2D[dto.Boundary.Count];
            for (var i = 0; i < dto.Boundary.Count; i++)
                boundary[i] = FromVec2(dto.Boundary[i]);

            var positions = new Vector2D[dto.Vertices.Positions.Count];
            for (var i = 0; i < dto.Vertices.Positions.Count; i++)
                positions[i] = FromVec2(dto.Vertices.Positions[i]);

            var field = new VoronoiField
            {
                Width = dto.Width,
                Height = dto.Height,
                Spacing = dto.Spacing,
                Sites = sites,
                Boundary = boundary,
                Cells = new VoronoiCells
                {
                    Indexes = dto.Cells.Indexes ?? [],
                    StableIds = dto.Cells.StableIds ?? [],
                    VertexIds = dto.Cells.VertexIds ?? [],
                    Neighbors = dto.Cells.Neighbors ?? [],
                    Border = dto.Cells.Border ?? [],
                    Height = dto.Cells.Height ?? []
                },
                Vertices = new VoronoiVertices
                {
                    Positions = positions,
                    NeighborVertices = dto.Vertices.NeighborVertices ?? [],
                    AdjacentCells = dto.Vertices.AdjacentCells ?? []
                }
            };
            field.EnsureStableIds();
            return field;
        }
        #endregion

        #region Layer mapping
        /// <summary>
        /// Слой → DTO.
        /// </summary>
        private static MapLayerJsonDto ToLayerDto(MapLayer layer)
        {
            var dto = new MapLayerJsonDto
            {
                Id = layer.Id,
                Name = layer.Name,
                Group = layer.Group,
                Visible = layer.Visible,
                Transparency = layer.Transparency,
                Order = layer.Order,
                ParentSetId = layer.ParentSetId
            };

            for (var i = 0; i < layer.Objects.Count; i++)
                dto.ObjectIds.Add(layer.Objects[i].Id.ToString("D"));

            return dto;
        }

        /// <summary>
        /// Набор слоёв → DTO.
        /// </summary>
        private static MapLayerSetJsonDto ToLayerSetDto(MapLayerSet layerSet)
        {
            var dto = new MapLayerSetJsonDto
            {
                Id = layerSet.Id,
                Name = layerSet.Name,
                Group = layerSet.Group,
                Visible = layerSet.Visible,
                Transparency = layerSet.Transparency,
                Order = layerSet.Order,
                ParentSetId = layerSet.ParentSetId
            };

            for (var i = 0; i < layerSet.Items.Count; i++)
            {
                var item = layerSet.Items[i];
                dto.Children.Add(new MapLayerChildJsonDto
                {
                    Type = item is MapLayerSet ? "set" : "layer",
                    Id = item.Id
                });
            }

            return dto;
        }
        #endregion

        #region Object mapping
        /// <summary>
        /// Объект → DTO.
        /// </summary>
        private static MapObjectJsonDto ToObjectDto(MapObject mapObject)
        {
            var dto = new MapObjectJsonDto
            {
                Id = mapObject.Id.ToString("D"),
                GeometryType = mapObject.GeometryType.ToString(),
                Name = mapObject.Name,
                Group = mapObject.Group,
                Visible = mapObject.Visible,
                Transparency = mapObject.Transparency,
                Order = mapObject.Order,
                LayerId = mapObject.LayerId,
                StyleId = mapObject.StyleId,
                ParentListId = mapObject.ParentListId
            };

            switch (mapObject)
            {
                case MapAreaObject area:
                    dto.FieldId = area.FieldId;
                    dto.CellIds = area.CellIds;
                    if (area.FillColor.HasValue)
                        dto.FillColor = ColorToString(area.FillColor.Value);
                    if (area.StrokeColor.HasValue)
                        dto.StrokeColor = ColorToString(area.StrokeColor.Value);
                    break;

                case MapPointObject point:
                    dto.FieldId = point.FieldId;
                    dto.Anchor = ToAnchorDto(point.Anchor);
                    break;

                case MapLineObject line:
                    dto.FieldId = line.FieldId;
                    if (line.StrokeColor.HasValue)
                        dto.StrokeColor = ColorToString(line.StrokeColor.Value);
                    dto.Anchors = new List<MapAnchorJsonDto>(line.Anchors.Length);
                    for (var i = 0; i < line.Anchors.Length; i++)
                        dto.Anchors.Add(ToAnchorDto(line.Anchors[i]));
                    break;

                case MapTextObject text:
                    dto.FieldId = text.FieldId;
                    dto.Text = text.Text;
                    dto.OffsetX = text.OffsetX;
                    dto.OffsetY = text.OffsetY;
                    dto.FontSizePercent = text.FontSizePercent;
                    dto.LetterSpacing = text.LetterSpacing;
                    dto.StartOffsetPercent = text.StartOffsetPercent;
                    dto.Anchors = new List<MapAnchorJsonDto>(text.Anchors.Length);
                    for (var i = 0; i < text.Anchors.Length; i++)
                        dto.Anchors.Add(ToAnchorDto(text.Anchors[i]));
                    break;

                case MapListObject list:
                    dto.ChildIds = new List<string>(list.ObjectCount);
                    for (var i = 0; i < list.Objects.Count; i++)
                        dto.ChildIds.Add(list.Objects[i].Id.ToString("D"));
                    break;
            }

            return dto;
        }

        /// <summary>
        /// DTO → объект (без членства в слое/списке; Id-ссылки как строки).
        /// </summary>
        private static MapObject FromObjectDto(MapObjectJsonDto dto)
        {
            if (!Guid.TryParse(dto.Id, out var id))
                throw new InvalidOperationException($"Invalid object id <{dto.Id}>.");

            if (!Enum.TryParse<TMapObjectGeometryType>(dto.GeometryType, true, out var geometryType))
                throw new NotSupportedException($"Unknown geometry type <{dto.GeometryType}>.");

            MapObject mapObject = geometryType switch
            {
                TMapObjectGeometryType.Area => CreateAreaObject(id, dto),
                TMapObjectGeometryType.Point => CreatePointObject(id, dto),
                TMapObjectGeometryType.Linear => CreateLineObject(id, dto),
                TMapObjectGeometryType.Text => CreateTextObject(id, dto),
                TMapObjectGeometryType.List => new MapListObject(id),
                _ => throw new NotSupportedException($"Unsupported geometry type <{geometryType}>.")
            };

            mapObject.Name = dto.Name;
            mapObject.Group = dto.Group;
            mapObject.Visible = dto.Visible;
            mapObject.Transparency = dto.Transparency;
            mapObject.Order = dto.Order;
            mapObject.LayerId = dto.LayerId;
            mapObject.StyleId = dto.StyleId;
            mapObject.ParentListId = dto.ParentListId;
            return mapObject;
        }

        /// <summary>
        /// Создать площадной объект из DTO.
        /// </summary>
        private static MapAreaObject CreateAreaObject(Guid id, MapObjectJsonDto dto)
        {
            var cellIds = dto.CellIds ?? [];
            if (string.IsNullOrWhiteSpace(dto.FieldId))
                throw new InvalidOperationException($"Area object <{id}> requires fieldId.");
            var area = new MapAreaObject(id, dto.FieldId, cellIds);
            if (!string.IsNullOrWhiteSpace(dto.FillColor))
                area.FillColor = ColorFromString(dto.FillColor);
            if (!string.IsNullOrWhiteSpace(dto.StrokeColor))
                area.StrokeColor = ColorFromString(dto.StrokeColor);
            return area;
        }

        /// <summary>
        /// Создать точечный объект из DTO.
        /// </summary>
        private static MapPointObject CreatePointObject(Guid id, MapObjectJsonDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FieldId))
                throw new InvalidOperationException($"Point object <{id}> requires fieldId.");
            if (dto.Anchor == null)
                throw new InvalidOperationException($"Point object <{id}> requires anchor.");
            return new MapPointObject(id, dto.FieldId, FromAnchorDto(dto.Anchor));
        }

        /// <summary>
        /// Создать линейный объект из DTO.
        /// </summary>
        private static MapLineObject CreateLineObject(Guid id, MapObjectJsonDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FieldId))
                throw new InvalidOperationException($"Line object <{id}> requires fieldId.");

            var anchors = Array.Empty<MapVoronoiAnchor>();
            if (dto.Anchors != null && dto.Anchors.Count > 0)
            {
                anchors = new MapVoronoiAnchor[dto.Anchors.Count];
                for (var i = 0; i < dto.Anchors.Count; i++)
                    anchors[i] = FromAnchorDto(dto.Anchors[i]);
            }

            var line = new MapLineObject(id, dto.FieldId, anchors);
            if (!string.IsNullOrWhiteSpace(dto.StrokeColor))
                line.StrokeColor = ColorFromString(dto.StrokeColor);
            return line;
        }

        /// <summary>
        /// Создать текстовый объект из DTO.
        /// </summary>
        private static MapTextObject CreateTextObject(Guid id, MapObjectJsonDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.FieldId))
                throw new InvalidOperationException($"Text object <{id}> requires fieldId.");
            if (dto.Anchors == null || dto.Anchors.Count < 1)
                throw new InvalidOperationException($"Text object <{id}> requires at least one anchor.");

            var anchors = new MapVoronoiAnchor[dto.Anchors.Count];
            for (var i = 0; i < dto.Anchors.Count; i++)
                anchors[i] = FromAnchorDto(dto.Anchors[i]);

            var text = new MapTextObject(id, dto.FieldId, dto.Text ?? string.Empty, anchors);
            if (dto.OffsetX.HasValue)
                text.OffsetX = dto.OffsetX.Value;
            if (dto.OffsetY.HasValue)
                text.OffsetY = dto.OffsetY.Value;
            if (dto.FontSizePercent.HasValue)
                text.FontSizePercent = dto.FontSizePercent.Value;
            if (dto.LetterSpacing.HasValue)
                text.LetterSpacing = dto.LetterSpacing.Value;
            if (dto.StartOffsetPercent.HasValue)
                text.StartOffsetPercent = dto.StartOffsetPercent.Value;
            return text;
        }

        /// <summary>
        /// Якорь → DTO.
        /// </summary>
        private static MapAnchorJsonDto ToAnchorDto(MapVoronoiAnchor anchor) =>
            new()
            {
                Kind = anchor.Kind.ToString(),
                Index = anchor.Index
            };

        /// <summary>
        /// DTO → якорь.
        /// </summary>
        private static MapVoronoiAnchor FromAnchorDto(MapAnchorJsonDto dto)
        {
            if (!Enum.TryParse<TMapVoronoiAnchorKind>(dto.Kind, true, out var kind))
                throw new NotSupportedException($"Unknown anchor kind <{dto.Kind}>.");
            return new MapVoronoiAnchor(kind, dto.Index);
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Вектор → DTO.
        /// </summary>
        private static MapVec2JsonDto ToVec2(Vector2D value) =>
            new() { X = value.X, Y = value.Y };

        /// <summary>
        /// DTO → вектор.
        /// </summary>
        private static Vector2D FromVec2(MapVec2JsonDto value) =>
            new(value.X, value.Y);

        /// <summary>
        /// Цвет → строка <c>R,G,B,A</c>.
        /// </summary>
        private static string ColorToString(TColor color) =>
            color.SerializeToString();

        /// <summary>
        /// Строка → цвет.
        /// </summary>
        private static TColor ColorFromString(string value)
        {
            if (value.Contains(',', StringComparison.Ordinal))
                return TColor.DeserializeFromString(value);

            // fallback: hex RGBA
            var hex = value.Trim().TrimStart('#');
            if (hex.Length == 8 &&
                uint.TryParse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var rgba))
            {
                var r = (byte)((rgba >> 24) & 0xFF);
                var g = (byte)((rgba >> 16) & 0xFF);
                var b = (byte)((rgba >> 8) & 0xFF);
                var a = (byte)(rgba & 0xFF);
                return new TColor(r, g, b, a);
            }

            throw new FormatException($"Invalid color value <{value}>.");
        }
        #endregion
    }
}
