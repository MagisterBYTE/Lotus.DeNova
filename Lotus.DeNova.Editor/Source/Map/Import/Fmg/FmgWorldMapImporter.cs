using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;

using Lotus.Core;
using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Loads Azgaar Fantasy Map Generator <c>.map</c> / <c>.gz</c> into <see cref="WorldMap"/>.
    /// </summary>
    public static class FmgWorldMapImporter
    {
        private const string PackFieldId = "pack";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        /// <summary>
        /// Parse FMG save and map pack geometry / entities onto a <see cref="WorldMap"/>.
        /// </summary>
        public static WorldMap Load(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            var bytes = File.ReadAllBytes(path);
            var records = ParseRecords(bytes);
            if (records.Count < 10)
                throw new InvalidDataException("The file does not look like a valid FMG .map save.");

            if (string.IsNullOrWhiteSpace(records[1]))
                throw new InvalidDataException("Map settings are missing or malformed.");

            var settings = JsonSerializer.Deserialize<FmgMapSettings>(records[1], JsonOptions)
                ?? throw new InvalidDataException("Map settings are missing or malformed.");

            var width = settings.Graph?.Width ?? 1280;
            var height = settings.Graph?.Height ?? 800;
            if (settings.Graph == null)
            {
                var header = records[0].Split('|');
                if (header.Length > 4)
                    width = ParseDouble(header[4]);
                if (header.Length > 5)
                    height = ParseDouble(header[5]);
            }

            var gridDto = JsonSerializer.Deserialize<FmgGridGeneralDto>(records[6], JsonOptions)
                ?? throw new InvalidDataException("Grid general record is missing.");

            var grid = new FmgGrid
            {
                Spacing = gridDto.Spacing,
                CellsX = gridDto.CellsX,
                CellsY = gridDto.CellsY,
                Points = ToPoints(gridDto.Points),
                Boundary = ToPoints(gridDto.Boundary),
                Features = gridDto.Features ?? new List<object?>(),
                Sampling = settings.Graph?.Sampling ?? "square"
            };

            grid.Cells.Height = ParseByteCsv(records[7]);
            grid.Cells.Precipitation = ParseByteCsv(Safe(records, 8));
            grid.Cells.Feature = ParseUShortCsv(Safe(records, 9));
            grid.Cells.DistanceField = ParseSByteCsv(Safe(records, 10));
            grid.Cells.Temperature = ParseSByteCsv(Safe(records, 11));

            FmgPackPipeline.RebuildGrid(grid);

            var jitter = settings.Graph?.Jitter ?? FmgConstants.DefaultJitter;
            var (pack, packField) = FmgPackPipeline.GeneratePack(grid, jitter);
            packField.Width = width;
            packField.Height = height;

            ApplyPackEntities(pack, records);
            ApplyPackCellArrays(pack, records);

            var worldMap = new WorldMap();
            var name = settings.Lore?.Name;
            if (string.IsNullOrWhiteSpace(name))
                name = Path.GetFileNameWithoutExtension(path);
            worldMap.Name = name;

            var mapField = new MapField(PackFieldId, packField) { Name = "Pack" };
            worldMap.Data ??= new MapData();
            worldMap.Data.AddField(mapField);

            PopulateCells(worldMap, mapField, pack);
            PopulateBiomes(worldMap, mapField, pack);
            PopulateStates(worldMap, mapField, pack);
            PopulateProvinces(worldMap, mapField, pack);
            PopulateLakes(worldMap, mapField, pack);
            PopulateRivers(worldMap, mapField, pack);
            PopulateSettlements(worldMap, mapField, pack);

            worldMap.ApplyCleanStyle();
            return worldMap;
        }

        private static void PopulateCells(WorldMap worldMap, MapField field, FmgPack pack)
        {
            worldMap.ClearCells();
            var cells = pack.Cells;
            var n = cells.Indexes.Length;
            for (var i = 0; i < n; i++)
            {
                var stableId = field.GetStableId(i);
                var cell = new WorldMapCell(field, stableId);

                if (i < cells.Temperature.Length)
                    cell.Temperature = cells.Temperature[i];
                if (i < cells.Precipitation.Length)
                    cell.Moisture = cells.Precipitation[i];
                if (i < cells.Biome.Length)
                    cell.CoverTypeId = cells.Biome[i].ToString(CultureInfo.InvariantCulture);

                worldMap.AddCell(cell);
            }
        }

        private static void PopulateBiomes(WorldMap worldMap, MapField field, FmgPack pack)
        {
            foreach (var (id, cellIds) in GroupCellIds(pack.Cells.Biome, pack.Cells.Indexes.Length))
            {
                if (id == 0 && cellIds.Count == 0)
                    continue;

                var biome = new BiomeObject(
                    $"biome:{id}",
                    new MapAreaObject(field, cellIds.ToArray()))
                {
                    Name = FindEntityName(pack.Biomes, id) ?? $"Biome {id}",
                    Group = id.ToString(CultureInfo.InvariantCulture)
                };
                if (TryParseHexColor(FindEntityColor(pack.Biomes, id), out var biomeColor))
                    biome.Area!.FillColor = biomeColor;
                worldMap.AddBiome(biome);
            }
        }

        private static void PopulateStates(WorldMap worldMap, MapField field, FmgPack pack)
        {
            foreach (var (id, cellIds) in GroupCellIds(pack.Cells.State, pack.Cells.Indexes.Length))
            {
                if (id == 0)
                    continue;

                var state = new StateObject(
                    $"state:{id}",
                    new MapAreaObject(field, cellIds.ToArray()))
                {
                    Name = FindEntityName(pack.States, id) ?? $"State {id}",
                    Group = id.ToString(CultureInfo.InvariantCulture)
                };
                if (TryParseHexColor(FindEntityColor(pack.States, id), out var stateColor))
                    state.Area!.FillColor = stateColor;
                worldMap.AddState(state);
            }
        }

        private static void PopulateProvinces(WorldMap worldMap, MapField field, FmgPack pack)
        {
            foreach (var (id, cellIds) in GroupCellIds(pack.Cells.Province, pack.Cells.Indexes.Length))
            {
                if (id == 0)
                    continue;

                var province = new ProvinceObject(
                    $"province:{id}",
                    new MapAreaObject(field, cellIds.ToArray()))
                {
                    Name = FindEntityName(pack.Provinces, id) ?? $"Province {id}"
                };
                worldMap.AddProvince(province);
            }
        }

        private static void PopulateLakes(WorldMap worldMap, MapField field, FmgPack pack)
        {
            var features = pack.Features;
            if (features.Count == 0)
                return;

            var lakeFeatureIds = new HashSet<int>();
            foreach (var feature in features)
            {
                if (feature == null || feature.Removed)
                    continue;
                if (!string.Equals(feature.Type, "lake", StringComparison.OrdinalIgnoreCase))
                    continue;
                lakeFeatureIds.Add(feature.Id);
            }

            if (lakeFeatureIds.Count == 0)
                return;

            var cellsByFeature = new Dictionary<int, List<int>>();
            var featureArr = pack.Cells.Feature;
            var n = pack.Cells.Indexes.Length;
            for (var i = 0; i < n && i < featureArr.Length; i++)
            {
                var fid = featureArr[i];
                if (!lakeFeatureIds.Contains(fid))
                    continue;

                if (!cellsByFeature.TryGetValue(fid, out var list))
                {
                    list = new List<int>();
                    cellsByFeature[fid] = list;
                }

                list.Add(field.GetStableId(i));
            }

            foreach (var (featureId, cellIds) in cellsByFeature)
            {
                if (cellIds.Count == 0)
                    continue;

                var feature = features.FirstOrDefault(f => f != null && f.Id == featureId);
                var lake = new LakeObject(
                    $"lake:{featureId}",
                    new MapAreaObject(field, cellIds.ToArray()))
                {
                    Name = feature?.Name ?? $"Lake {featureId}"
                };
                worldMap.AddLake(lake);
            }
        }

        private static void PopulateRivers(WorldMap worldMap, MapField field, FmgPack pack)
        {
            foreach (var river in pack.Rivers)
            {
                if (river.Removed || river.Cells.Length == 0)
                    continue;

                var anchors = new MapVoronoiAnchor[river.Cells.Length];
                for (var i = 0; i < river.Cells.Length; i++)
                {
                    var cellIndex = river.Cells[i];
                    var stableId = cellIndex >= 0 && cellIndex < pack.Cells.Indexes.Length
                        ? field.GetStableId(cellIndex)
                        : cellIndex;
                    anchors[i] = MapVoronoiAnchor.FromCellCenter(stableId);
                }

                var riverObject = new RiverObject(
                    $"river:{river.Id}",
                    new MapLineObject(field, anchors))
                {
                    Name = river.Name ?? $"River {river.Id}"
                };
                worldMap.AddRiver(riverObject);
            }
        }

        private static void PopulateSettlements(WorldMap worldMap, MapField field, FmgPack pack)
        {
            var burgToCell = new Dictionary<int, int>();
            var burgArr = pack.Cells.Burg;
            for (var i = 0; i < burgArr.Length; i++)
            {
                var burgId = burgArr[i];
                if (burgId == 0)
                    continue;
                if (!burgToCell.ContainsKey(burgId))
                    burgToCell[burgId] = i;
            }

            foreach (var burg in pack.Burgs)
            {
                if (burg.Removed || burg.Id == 0)
                    continue;

                MapVoronoiAnchor anchor;
                if (burgToCell.TryGetValue(burg.Id, out var cellIndex))
                {
                    anchor = MapVoronoiAnchor.FromCellCenter(field.GetStableId(cellIndex));
                }
                else
                {
                    var nearest = field.Voronoi.FindNearestCell(new Vector2D(burg.X, burg.Y));
                    if (nearest is not { } cell)
                        continue;
                    anchor = MapVoronoiAnchor.FromCellCenter(cell.StableId);
                }

                var settlement = new SettlementObject(
                    $"burg:{burg.Id}",
                    new MapPointObject(field, anchor))
                {
                    Name = burg.Name ?? $"Burg {burg.Id}",
                    Group = burg.Group
                };
                worldMap.AddSettlement(settlement);
            }
        }

        private static IEnumerable<(int Id, List<int> CellIds)> GroupCellIds(byte[] values, int length)
        {
            var map = new Dictionary<int, List<int>>();
            var n = Math.Min(values.Length, length);
            for (var i = 0; i < n; i++)
            {
                var id = values[i];
                if (!map.TryGetValue(id, out var list))
                {
                    list = new List<int>();
                    map[id] = list;
                }
                list.Add(i);
            }
            return map.Select(kv => (kv.Key, kv.Value));
        }

        private static IEnumerable<(int Id, List<int> CellIds)> GroupCellIds(ushort[] values, int length)
        {
            var map = new Dictionary<int, List<int>>();
            var n = Math.Min(values.Length, length);
            for (var i = 0; i < n; i++)
            {
                var id = values[i];
                if (!map.TryGetValue(id, out var list))
                {
                    list = new List<int>();
                    map[id] = list;
                }
                list.Add(i);
            }
            return map.Select(kv => (kv.Key, kv.Value));
        }

        private static string? FindEntityName(List<FmgNamedEntity> entities, int id)
        {
            for (var i = 0; i < entities.Count; i++)
            {
                var e = entities[i];
                if (e.Id == id && !e.Removed)
                    return string.IsNullOrWhiteSpace(e.FullName) ? e.Name : e.FullName;
            }
            return null;
        }

        private static string? FindEntityColor(List<FmgNamedEntity> entities, int id)
        {
            for (var i = 0; i < entities.Count; i++)
            {
                var e = entities[i];
                if (e.Id == id && !e.Removed)
                    return e.Color;
            }

            // Fallback: FMG often stores biomes as a dense array indexed by id.
            if (id >= 0 && id < entities.Count && !entities[id].Removed)
                return entities[id].Color;

            return null;
        }

        private static bool TryParseHexColor(string? hex, out TColor color)
        {
            color = default;
            if (string.IsNullOrWhiteSpace(hex))
                return false;

            var s = hex.Trim();
            if (s.StartsWith('#'))
                s = s[1..];
            if (s.Length == 3)
                s = string.Concat(s[0], s[0], s[1], s[1], s[2], s[2]);
            if (s.Length != 6)
                return false;

            if (!byte.TryParse(s.AsSpan(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var r) ||
                !byte.TryParse(s.AsSpan(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var g) ||
                !byte.TryParse(s.AsSpan(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var b))
                return false;

            color = new TColor(r, g, b, 255);
            return true;
        }

        private static void ApplyPackEntities(FmgPack pack, IReadOnlyList<string> records)
        {
            pack.Biomes = DeserializeEntities(Safe(records, 3));
            pack.Features = DeserializeFeatures(Safe(records, 12));
            pack.Cultures = DeserializeObjectList(Safe(records, 13));
            pack.States = DeserializeEntities(Safe(records, 14));
            pack.Burgs = DeserializeBurgs(Safe(records, 15));
            pack.Religions = DeserializeObjectList(Safe(records, 29));
            pack.Provinces = DeserializeEntities(Safe(records, 30));
            pack.Rivers = DeserializeRivers(Safe(records, 32));
            pack.AddedLabels = DeserializeAddedLabels(Safe(records, 47));
        }

        private static void ApplyPackCellArrays(FmgPack pack, IReadOnlyList<string> records)
        {
            var n = pack.Cells.Indexes.Length;
            pack.Cells.Biome = Fit(ParseByteCsv(Safe(records, 16)), n);
            pack.Cells.Burg = Fit(ParseUShortCsv(Safe(records, 17)), n);
            pack.Cells.Confluence = Fit(ParseUShortCsv(Safe(records, 18)), n);
            pack.Cells.Culture = Fit(ParseUShortCsv(Safe(records, 19)), n);
            pack.Cells.Flux = Fit(ParseUShortCsv(Safe(records, 20)), n);
            pack.Cells.Population = Fit(ParseFloatCsv(Safe(records, 21)), n);
            pack.Cells.River = Fit(ParseUShortCsv(Safe(records, 22)), n);
            pack.Cells.Score = Fit(ParseShortCsv(Safe(records, 24)), n);
            pack.Cells.State = Fit(ParseUShortCsv(Safe(records, 25)), n);
            pack.Cells.Religion = Fit(ParseUShortCsv(Safe(records, 26)), n);
            pack.Cells.Province = Fit(ParseUShortCsv(Safe(records, 27)), n);

            if (pack.Cells.Biome.Length != n || pack.Cells.State.Length != n)
            {
                XLogger.LogWarning(
                    $"Pack cell attribute length mismatch (expected {n}). " +
                    "Voronoi/pack rebuild may differ from the FMG version that saved the file.");
            }
        }

        private static List<FmgFeature?> DeserializeFeatures(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json == "[]")
                return new List<FmgFeature?>();

            try
            {
                using var doc = JsonDocument.Parse(json);
                var list = new List<FmgFeature?>();
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (el.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
                    {
                        list.Add(null);
                        continue;
                    }

                    if (el.ValueKind != JsonValueKind.Object)
                    {
                        list.Add(null);
                        continue;
                    }

                    var feature = new FmgFeature
                    {
                        Id = el.TryGetProperty("i", out var i) ? i.GetInt32() : list.Count,
                        Type = el.TryGetProperty("type", out var type) ? type.GetString() ?? "" : "",
                        Land = el.TryGetProperty("land", out var land) && land.ValueKind == JsonValueKind.True,
                        Border = el.TryGetProperty("border", out var border) && border.ValueKind == JsonValueKind.True,
                        Cells = el.TryGetProperty("cells", out var cells) && cells.ValueKind == JsonValueKind.Number
                            ? cells.GetInt32()
                            : 0,
                        FirstCell = el.TryGetProperty("firstCell", out var first) ? first.GetInt32() : 0,
                        Area = el.TryGetProperty("area", out var area) ? area.GetDouble() : 0,
                        Height = el.TryGetProperty("height", out var h) ? h.GetDouble() : 0,
                        Subtype = el.TryGetProperty("subtype", out var st) ? st.GetString() : null,
                        Group = el.TryGetProperty("group", out var g) ? g.GetString() : null,
                        Name = el.TryGetProperty("name", out var name) ? name.GetString() : null,
                        Temp = el.TryGetProperty("temp", out var temp) && temp.ValueKind == JsonValueKind.Number
                            ? temp.GetDouble()
                            : 0,
                        Flux = el.TryGetProperty("flux", out var flux) && flux.ValueKind == JsonValueKind.Number
                            ? flux.GetDouble()
                            : 0,
                        Evaporation = el.TryGetProperty("evaporation", out var ev) && ev.ValueKind == JsonValueKind.Number
                            ? ev.GetDouble()
                            : 0,
                        Closed = el.TryGetProperty("closed", out var closed) && closed.ValueKind == JsonValueKind.True,
                        Note = el.TryGetProperty("note", out var note) ? note.GetString() : null,
                        Removed = el.TryGetProperty("removed", out var rem) && rem.ValueKind == JsonValueKind.True
                    };

                    if (el.TryGetProperty("outlet", out var outlet) && outlet.ValueKind == JsonValueKind.Number)
                        feature.Outlet = outlet.GetInt32();

                    if (el.TryGetProperty("vertices", out var verts) && verts.ValueKind == JsonValueKind.Array)
                        feature.Vertices = verts.EnumerateArray().Select(v => v.GetInt32()).ToArray();

                    if (el.TryGetProperty("shoreline", out var shore) && shore.ValueKind == JsonValueKind.Array)
                        feature.Shoreline = shore.EnumerateArray().Select(v => v.GetInt32()).ToArray();

                    if (el.TryGetProperty("inlets", out var inlets) && inlets.ValueKind == JsonValueKind.Array)
                        feature.Inlets = inlets.EnumerateArray()
                            .Where(x => x.ValueKind == JsonValueKind.Number)
                            .Select(x => x.GetInt32())
                            .ToArray();

                    if (el.TryGetProperty("tags", out var tags) && tags.ValueKind == JsonValueKind.Array)
                        feature.Tags = tags.EnumerateArray()
                            .Select(x => x.GetString())
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Select(x => x!)
                            .ToArray();

                    list.Add(feature);
                }
                return list;
            }
            catch (Exception ex)
            {
                XLogger.LogWarning($"Failed to parse pack.features: {ex.Message}");
                return new List<FmgFeature?>();
            }
        }

        private static List<FmgRiver> DeserializeRivers(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json == "[]")
                return new List<FmgRiver>();

            try
            {
                using var doc = JsonDocument.Parse(json);
                var list = new List<FmgRiver>();
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (el.ValueKind != JsonValueKind.Object)
                        continue;

                    var river = new FmgRiver
                    {
                        Id = el.TryGetProperty("i", out var i) ? i.GetInt32() : list.Count,
                        Name = el.TryGetProperty("name", out var n) ? n.GetString() : null,
                        Type = el.TryGetProperty("type", out var t) ? t.GetString() : null,
                        Group = el.TryGetProperty("group", out var g) ? g.GetString() : "regular",
                        Width = el.TryGetProperty("width", out var w) ? w.GetDouble() : 1,
                        SourceWidth = el.TryGetProperty("sourceWidth", out var sw) ? sw.GetDouble() : 0,
                        Removed = el.TryGetProperty("removed", out var r) && r.ValueKind == JsonValueKind.True,
                        Label = ReadLabelData(el)
                    };

                    if (el.TryGetProperty("cells", out var cells) && cells.ValueKind == JsonValueKind.Array)
                        river.Cells = cells.EnumerateArray().Select(c => c.GetInt32()).ToArray();

                    if (el.TryGetProperty("points", out var points) && points.ValueKind == JsonValueKind.Array)
                    {
                        river.Points = points.EnumerateArray()
                            .Where(p => p.ValueKind == JsonValueKind.Array)
                            .Select(p => p.EnumerateArray().Select(x => x.GetDouble()).ToArray())
                            .ToArray();
                    }

                    list.Add(river);
                }
                return list;
            }
            catch (Exception ex)
            {
                XLogger.LogWarning($"Failed to parse rivers: {ex.Message}");
                return new List<FmgRiver>();
            }
        }

        private static List<FmgNamedEntity> DeserializeEntities(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json == "[]")
                return new List<FmgNamedEntity>();

            try
            {
                using var doc = JsonDocument.Parse(json);
                var list = new List<FmgNamedEntity>();
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (el.ValueKind != JsonValueKind.Object)
                    {
                        list.Add(new FmgNamedEntity { Id = list.Count, Removed = true });
                        continue;
                    }

                    list.Add(new FmgNamedEntity
                    {
                        Id = el.TryGetProperty("i", out var i) ? i.GetInt32() : list.Count,
                        Name = el.TryGetProperty("name", out var n) ? n.GetString() : null,
                        FullName = el.TryGetProperty("fullName", out var fn) ? fn.GetString() : null,
                        Color = el.TryGetProperty("color", out var c) ? c.GetString() : null,
                        Removed = el.TryGetProperty("removed", out var r) && r.ValueKind == JsonValueKind.True,
                        Center = el.TryGetProperty("center", out var center) ? center.GetInt32() : 0,
                        State = el.TryGetProperty("state", out var st) ? st.GetInt32() : 0,
                        Cells = el.TryGetProperty("cells", out var cells) && cells.ValueKind == JsonValueKind.Number
                            ? cells.GetInt32()
                            : 0,
                        Pole = el.TryGetProperty("pole", out var pole) && pole.ValueKind == JsonValueKind.Array
                            ? pole.EnumerateArray().Select(x => x.GetDouble()).ToArray()
                            : null,
                        Label = ReadLabelData(el)
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                XLogger.LogWarning($"Failed to parse entity array: {ex.Message}");
                return new List<FmgNamedEntity>();
            }
        }

        private static List<FmgBurg> DeserializeBurgs(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json == "[]")
                return new List<FmgBurg>();

            try
            {
                using var doc = JsonDocument.Parse(json);
                var list = new List<FmgBurg>();
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (el.ValueKind != JsonValueKind.Object)
                    {
                        list.Add(new FmgBurg { Id = list.Count, Removed = true });
                        continue;
                    }

                    list.Add(new FmgBurg
                    {
                        Id = el.TryGetProperty("i", out var i) ? i.GetInt32() : list.Count,
                        Name = el.TryGetProperty("name", out var n) ? n.GetString() : null,
                        X = el.TryGetProperty("x", out var x) && x.ValueKind == JsonValueKind.Number ? x.GetDouble() : 0,
                        Y = el.TryGetProperty("y", out var y) && y.ValueKind == JsonValueKind.Number ? y.GetDouble() : 0,
                        Group = el.TryGetProperty("group", out var g) ? g.GetString() : "towns",
                        Capital = el.TryGetProperty("capital", out var cap) &&
                                  (cap.ValueKind == JsonValueKind.True ||
                                   (cap.ValueKind == JsonValueKind.Number && cap.GetInt32() != 0)),
                        Removed = el.TryGetProperty("removed", out var r) && r.ValueKind == JsonValueKind.True,
                        Label = ReadLabelData(el)
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                XLogger.LogWarning($"Failed to parse burgs: {ex.Message}");
                return new List<FmgBurg>();
            }
        }

        private static List<FmgAddedLabel> DeserializeAddedLabels(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json is "[]" or "null")
                return new List<FmgAddedLabel>();

            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Array)
                    return new List<FmgAddedLabel>();

                var list = new List<FmgAddedLabel>();
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (el.ValueKind != JsonValueKind.Object)
                        continue;

                    var label = ReadLabelData(el) ?? new FmgLabelData();
                    if (string.IsNullOrWhiteSpace(label.Text) &&
                        el.TryGetProperty("text", out var text))
                        label.Text = text.GetString();

                    list.Add(new FmgAddedLabel
                    {
                        Id = el.TryGetProperty("i", out var i) ? i.GetInt32() : list.Count,
                        X = el.TryGetProperty("x", out var x) && x.ValueKind == JsonValueKind.Number ? x.GetDouble() : 0,
                        Y = el.TryGetProperty("y", out var y) && y.ValueKind == JsonValueKind.Number ? y.GetDouble() : 0,
                        Label = label,
                        Note = el.TryGetProperty("note", out var note) ? note.GetString() : null
                    });
                }
                return list;
            }
            catch (Exception ex)
            {
                XLogger.LogWarning($"Failed to parse addedLabels: {ex.Message}");
                return new List<FmgAddedLabel>();
            }
        }

        private static FmgLabelData? ReadLabelData(JsonElement entity)
        {
            if (!entity.TryGetProperty("label", out var labelEl))
                return null;
            if (labelEl.ValueKind == JsonValueKind.Object)
                return ReadLabelDataFromObject(labelEl);
            return null;
        }

        private static FmgLabelData? ReadLabelDataFromObject(JsonElement labelEl)
        {
            if (labelEl.ValueKind != JsonValueKind.Object)
                return null;

            var data = new FmgLabelData
            {
                Text = labelEl.TryGetProperty("text", out var text) ? text.GetString() : null,
                Group = labelEl.TryGetProperty("group", out var group) ? group.GetString() : null,
                Hidden = labelEl.TryGetProperty("hidden", out var hidden) && hidden.ValueKind == JsonValueKind.True,
                Dx = labelEl.TryGetProperty("dx", out var dx) && dx.ValueKind == JsonValueKind.Number ? dx.GetDouble() : null,
                Dy = labelEl.TryGetProperty("dy", out var dy) && dy.ValueKind == JsonValueKind.Number ? dy.GetDouble() : null,
                FontSize = labelEl.TryGetProperty("fontSize", out var fs) && fs.ValueKind == JsonValueKind.Number
                    ? fs.GetSingle()
                    : null,
                LetterSpacing = labelEl.TryGetProperty("letterSpacing", out var ls) && ls.ValueKind == JsonValueKind.Number
                    ? ls.GetSingle()
                    : null,
                StartOffset = labelEl.TryGetProperty("startOffset", out var so) && so.ValueKind == JsonValueKind.Number
                    ? so.GetSingle()
                    : null
            };

            if (labelEl.TryGetProperty("pathPoints", out var path) && path.ValueKind == JsonValueKind.Array)
            {
                data.PathPoints = path.EnumerateArray()
                    .Where(p => p.ValueKind == JsonValueKind.Array)
                    .Select(p => p.EnumerateArray().Select(v => v.GetDouble()).ToArray())
                    .ToArray();
            }

            return data;
        }

        private static List<object?> DeserializeObjectList(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<object?>();
            try
            {
                return JsonSerializer.Deserialize<List<object?>>(json, JsonOptions) ?? new List<object?>();
            }
            catch
            {
                return new List<object?>();
            }
        }

        private static List<string> ParseRecords(byte[] bytes)
        {
            if (bytes.Length >= 2 && bytes[0] == 0x1f && bytes[1] == 0x8b)
            {
                var uncompressed = TryGunzip(bytes)
                    ?? throw new InvalidDataException("Failed to decompress gzip .map file.");
                return ParseRecordsFromText(Encoding.UTF8.GetString(uncompressed));
            }

            try
            {
                return ParseRecordsFromText(Encoding.UTF8.GetString(bytes));
            }
            catch
            {
                var uncompressed = TryGunzip(bytes);
                if (uncompressed != null)
                    return ParseRecordsFromText(Encoding.UTF8.GetString(uncompressed));
                throw;
            }
        }

        private static List<string> ParseRecordsFromText(string content)
        {
            var head = content.Length > 10 ? content[..10] : content;
            if (!head.Contains('|'))
            {
                try
                {
                    content = Uri.UnescapeDataString(Encoding.UTF8.GetString(Convert.FromBase64String(content.Trim())));
                }
                catch (Exception ex)
                {
                    throw new InvalidDataException("Cannot parse map file content.", ex);
                }
            }

            var svg = System.Text.RegularExpressions.Regex.Match(content, "<svg[^>]*id=\"map\"[\\s\\S]*?</svg>");
            if (svg.Success && svg.Value.Contains("\r\n"))
                content = content.Replace(svg.Value, svg.Value.Replace("\r\n", "\n"));

            var records = content.Split(["\r\n"], StringSplitOptions.None).ToList();
            if (records.Count < 10)
                throw new InvalidDataException("Invalid FMG record layout.");
            return records;
        }

        private static byte[]? TryGunzip(byte[] data)
        {
            try
            {
                using var input = new MemoryStream(data);
                using var gzip = new GZipStream(input, CompressionMode.Decompress);
                using var output = new MemoryStream();
                gzip.CopyTo(output);
                return output.ToArray();
            }
            catch
            {
                return null;
            }
        }

        private static FmgPoint[] ToPoints(double[][]? source)
        {
            if (source == null || source.Length == 0)
                return Array.Empty<FmgPoint>();

            var result = new FmgPoint[source.Length];
            for (var i = 0; i < source.Length; i++)
            {
                var p = source[i];
                result[i] = new FmgPoint(p.Length > 0 ? p[0] : 0, p.Length > 1 ? p[1] : 0);
            }
            return result;
        }

        private static string Safe(IReadOnlyList<string> records, int index)
            => index < records.Count ? records[index] : "";

        private static byte[] ParseByteCsv(string csv) => ParseCsv(csv, s =>
        {
            var v = int.Parse(s, CultureInfo.InvariantCulture);
            return (byte)Math.Clamp(v, 0, 255);
        });

        private static sbyte[] ParseSByteCsv(string csv) => ParseCsv(csv, s =>
        {
            var v = int.Parse(s, CultureInfo.InvariantCulture);
            return (sbyte)Math.Clamp(v, sbyte.MinValue, sbyte.MaxValue);
        });

        private static ushort[] ParseUShortCsv(string csv) => ParseCsv(csv, s =>
        {
            var v = int.Parse(s, CultureInfo.InvariantCulture);
            return (ushort)Math.Clamp(v, 0, ushort.MaxValue);
        });

        private static short[] ParseShortCsv(string csv) => ParseCsv(csv, s =>
        {
            var v = int.Parse(s, CultureInfo.InvariantCulture);
            return (short)Math.Clamp(v, short.MinValue, short.MaxValue);
        });

        private static float[] ParseFloatCsv(string csv) => ParseCsv(csv, s => float.Parse(s, CultureInfo.InvariantCulture));

        private static T[] ParseCsv<T>(string csv, Func<string, T> parse)
        {
            if (string.IsNullOrWhiteSpace(csv) || csv is "[]" or "")
                return Array.Empty<T>();

            var parts = csv.Split(',', StringSplitOptions.RemoveEmptyEntries);
            var result = new T[parts.Length];
            for (var i = 0; i < parts.Length; i++)
                result[i] = parse(parts[i].Trim());
            return result;
        }

        private static T[] Fit<T>(T[] source, int length)
        {
            if (source.Length == length)
                return source;
            var result = new T[length];
            var copy = Math.Min(source.Length, length);
            Array.Copy(source, result, copy);
            return result;
        }

        private static double ParseDouble(string value)
            => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : 0;
    }
}
