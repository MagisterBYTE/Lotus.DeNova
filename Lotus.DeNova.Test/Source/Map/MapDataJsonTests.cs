using Lotus.Core;
using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// Тесты JSON сохранения / загрузки <see cref="MapData"/>.
    /// </summary>
    public sealed class MapDataJsonTests
    {
        [Fact]
        public void SerializeDeserialize_RoundTrip_PreservesHierarchyAndGeometry()
        {
            var original = MapTestFactory.CreateSampleMapData();

            var json = XMapDataJson.Serialize(original);
            Assert.False(string.IsNullOrWhiteSpace(json));
            Assert.Contains("\"version\": 1", json, StringComparison.Ordinal);

            var loaded = XMapDataJson.Deserialize(json);

            Assert.Equal(original.Name, loaded.Name);
            Assert.Equal(original.FieldCount, loaded.FieldCount);
            Assert.Equal(original.LayerCount, loaded.LayerCount);
            Assert.Equal(original.LayerSetCount, loaded.LayerSetCount);
            Assert.Equal(original.ObjectCount, loaded.ObjectCount);
            Assert.Equal(original.StyleCount, loaded.StyleCount);
            Assert.Equal(original.ActiveLayerSetId, loaded.ActiveLayerSetId);
            Assert.Equal(original.RootLayerSetIds.ToArray(), loaded.RootLayerSetIds.ToArray());

            var field = loaded.FindField("field-main");
            Assert.NotNull(field);
            Assert.Equal(10, field.OffsetX);
            Assert.Equal(20, field.OffsetY);
            Assert.Equal(15, field.Rotation);
            Assert.Equal(2, field.Voronoi.CellCount);
            Assert.Equal(new[] { 0, 1 }, field.Voronoi.Cells.StableIds);
            Assert.Equal(1.0, field.Voronoi.GetCell(0).ComputeArea(), 6);

            var root = loaded.FindLayerSet("set-root");
            var nested = loaded.FindLayerSet("set-nested");
            var terrain = loaded.FindLayer("layer-terrain");
            var marks = loaded.FindLayer("layer-marks");
            Assert.NotNull(root);
            Assert.NotNull(nested);
            Assert.NotNull(terrain);
            Assert.NotNull(marks);

            Assert.Equal(2, root.ItemCount);
            Assert.True(root.Contains(terrain));
            Assert.True(root.Contains(nested));
            Assert.True(nested.Contains(marks));
            Assert.Same(nested, marks.ParentSet);
            Assert.Same(root, nested.ParentSet);

            var areaStyle = loaded.FindStyle("style-area") as MapStyleArea;
            Assert.NotNull(areaStyle);
            Assert.Equal(XColors.Green, areaStyle.Color);
            Assert.Equal(XColors.Blue, areaStyle.Border.Color);
            Assert.Equal(1.2f, areaStyle.Border.Width, 3);

            var area = loaded.Objects.OfType<MapAreaObject>().Single(o => o.Name == "BothCells");
            Assert.Equal("field-main", area.FieldId);
            Assert.Same(field, area.Field);
            Assert.Equal("style-area", area.StyleId);
            Assert.Same(areaStyle, area.Style);
            Assert.Equal("layer-terrain", area.LayerId);
            Assert.Same(terrain, area.Layer);
            Assert.Equal(2.0, area.ComputeArea(), 6);

            var point = loaded.Objects.OfType<MapPointObject>().Single(o => o.Name == "Center0");
            Assert.Equal(new Vector2D(0.5, 0.5), point.GetPosition());
            Assert.Equal(TMapVoronoiAnchorKind.CellCenter, point.AnchorKind);

            var line = loaded.Objects.OfType<MapLineObject>().Single(o => o.Name == "Path");
            Assert.Equal(3, line.PointCount);
            // (0.5,0.5)->(1,0)->(1.5,0.5) = 2 * sqrt(0.5) = sqrt(2)
            Assert.Equal(Math.Sqrt(2), line.ComputeLength(), 6);

            var textStyle = loaded.FindStyle("style-text") as MapStyleText;
            Assert.NotNull(textStyle);
            Assert.Equal("serif", textStyle.FontFamily);
            Assert.Equal(14f, textStyle.FontSize, 3);
            Assert.Equal(0.5f, textStyle.LetterSpacing, 3);

            var pointText = loaded.Objects.OfType<MapTextObject>().Single(o => o.Name == "LabelPoint");
            Assert.Equal("Capital", pointText.Text);
            Assert.False(pointText.IsPathPlacement);
            Assert.Equal(new Vector2D(0.6, 0.3), pointText.GetPosition());
            Assert.Equal(120f, pointText.FontSizePercent, 3);
            Assert.Same(textStyle, pointText.Style);
            Assert.Equal(16.8f, pointText.ResolveFontSize(), 3);

            var pathText = loaded.Objects.OfType<MapTextObject>().Single(o => o.Name == "LabelPath");
            Assert.Equal("River", pathText.Text);
            Assert.True(pathText.IsPathPlacement);
            Assert.Equal(3, pathText.GetPath().Length);
            Assert.Equal(40f, pathText.StartOffsetPercent, 3);
            Assert.Equal(1.5f, pathText.LetterSpacing, 3);

            var list = loaded.Objects.OfType<MapListObject>().Single(o => o.Name == "Group");
            Assert.Equal(10, list.Transparency);
            Assert.Equal(1, list.ObjectCount);
            Assert.Contains(point, list.Objects);
            Assert.Same(list, point.ParentList);
        }

        [Fact]
        public void SerializeDeserialize_Stream_RoundTrip()
        {
            var original = MapTestFactory.CreateSampleMapData();
            using var stream = new MemoryStream();
            XMapDataJson.Serialize(original, stream);
            stream.Position = 0;

            var loaded = XMapDataJson.Deserialize(stream);
            Assert.Equal(original.ObjectCount, loaded.ObjectCount);
            Assert.Equal(original.Name, loaded.Name);
        }

        [Fact]
        public void Deserialize_UnsupportedNewerVersion_Throws()
        {
            var json = """
                {
                  "version": 999,
                  "styles": [],
                  "fields": [],
                  "layers": [],
                  "layerSets": [],
                  "objects": []
                }
                """;

            Assert.Throws<NotSupportedException>(() => XMapDataJson.Deserialize(json));
        }

        [Fact]
        public void LayerIdAssignment_AfterLoad_StillWorks()
        {
            var original = MapTestFactory.CreateSampleMapData();
            var loaded = XMapDataJson.Deserialize(XMapDataJson.Serialize(original));

            var point = loaded.Objects.OfType<MapPointObject>().Single(o => o.Name == "Center0");
            point.LayerId = "layer-terrain";

            var terrain = loaded.FindLayer("layer-terrain");
            Assert.NotNull(terrain);
            Assert.Same(terrain, point.Layer);
            Assert.True(terrain.Contains(point));
        }
    }
}
