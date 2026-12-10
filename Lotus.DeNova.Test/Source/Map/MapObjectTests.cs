using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// Тесты объектов карты и иерархии слоёв.
    /// </summary>
    public sealed class MapObjectTests
    {
        [Fact]
        public void AreaObject_ComputesMetricsFromCells()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            var area = new MapAreaObject(field, [0, 1]);

            Assert.Equal(TMapObjectGeometryType.Area, area.GeometryType);
            Assert.Equal(2, area.CellCount);
            Assert.Equal(2.0, area.ComputeArea(), 6);
            Assert.Equal(6.0, area.ComputePerimeter(), 6);
        }

        [Fact]
        public void PointObject_ResolvesCenterAndVertex()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            var center = new MapPointObject(field, MapVoronoiAnchor.FromCellCenter(0));
            var corner = new MapPointObject(field, MapVoronoiAnchor.FromCellVertex(4));

            Assert.Equal(new Vector2D(0.5, 0.5), center.GetPosition());
            Assert.Equal(new Vector2D(2, 0), corner.GetPosition());
        }

        [Fact]
        public void LineObject_ComputesLength()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            var line = new MapLineObject(field,
            [
                MapVoronoiAnchor.FromCellCenter(0),
                MapVoronoiAnchor.FromCellCenter(1)
            ]);

            Assert.Equal(TMapObjectGeometryType.Linear, line.GeometryType);
            Assert.Equal(1.0, line.ComputeLength(), 6);
            Assert.Equal(2, line.GetPolyline().Length);
        }

        [Fact]
        public void TextObject_PointPlacement_ResolvesPositionWithOffset()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            var text = new MapTextObject(field, "City",
            [
                MapVoronoiAnchor.FromCellCenter(0)
            ])
            {
                OffsetX = 0.25,
                OffsetY = -0.5
            };

            Assert.Equal(TMapObjectGeometryType.Text, text.GeometryType);
            Assert.False(text.IsPathPlacement);
            Assert.Equal(new Vector2D(0.75, 0.0), text.GetPosition());
            Assert.Empty(text.GetPath());
        }

        [Fact]
        public void AreaAndPoint_ResolveNonIdentityStableIds()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoiNonIdentityStableIds());
            var area = new MapAreaObject(field, [100, 101]);
            var point = new MapPointObject(field, MapVoronoiAnchor.FromCellCenter(101));

            Assert.True(area.Contains(100));
            Assert.False(area.Contains(0));
            Assert.Equal(2, area.GetCells().Length);
            Assert.Equal(100, area.GetCells()[0].StableId);
            Assert.Equal(0, area.GetCells()[0].Id);
            Assert.Equal(2.0, area.ComputeArea(), 6);
            Assert.Equal(new Vector2D(1.5, 0.5), point.GetPosition());
        }

        [Fact]
        public void TextObject_PathPlacement_ReturnsPolyline()
        {
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            var style = new MapStyleText("style-text") { FontSize = 10f };
            var text = new MapTextObject(field, "River",
            [
                MapVoronoiAnchor.FromCellCenter(0),
                MapVoronoiAnchor.FromCellCenter(1)
            ])
            {
                Style = style,
                FontSizePercent = 150f,
                StartOffsetPercent = 25f
            };

            Assert.True(text.IsPathPlacement);
            Assert.Equal(2, text.GetPath().Length);
            Assert.Equal(new Vector2D(0.5, 0.5), text.GetPath()[0]);
            Assert.Equal(new Vector2D(1.5, 0.5), text.GetPath()[1]);
            Assert.Equal(15f, text.ResolveFontSize(), 3);
            Assert.Equal(25f, text.StartOffsetPercent);
        }

        [Fact]
        public void ListObject_GroupsChildren_AndBlocksCycles()
        {
            var list = new MapListObject();
            var child = new MapListObject();
            list.Add(child);

            Assert.Equal(1, list.ObjectCount);
            Assert.Same(list, child.ParentList);
            Assert.Throws<ArgumentException>(() => child.Add(list));
        }

        [Fact]
        public void Layer_And_LayerSet_MaintainHierarchy()
        {
            var layer = new MapLayer("l1");
            var nested = new MapLayerSet("s-nested");
            var root = new MapLayerSet("s-root");

            nested.Add(layer);
            root.Add(nested);

            Assert.Same(nested, layer.ParentSet);
            Assert.Same(root, nested.ParentSet);
            Assert.Throws<ArgumentException>(() => nested.Add(root));
        }

        [Fact]
        public void MapData_ResolvesLayerIdAndStyleId()
        {
            var mapData = new MapData();
            var field = new MapField("f", MapTestFactory.CreateTwoCellVoronoi());
            mapData.AddField(field);

            var style = new MapStyleArea("style-a");
            mapData.AddStyle(style);

            var layer = new MapLayer("layer-a");
            mapData.AddLayer(layer);

            var area = new MapAreaObject(field, [0])
            {
                LayerId = "layer-a",
                StyleId = "style-a"
            };
            mapData.AddObject(area);

            Assert.Same(layer, area.Layer);
            Assert.Same(style, area.Style);
            Assert.True(layer.Contains(area));
        }

        [Fact]
        public void MapData_DuplicateIds_Throw()
        {
            var mapData = new MapData();
            mapData.AddLayer(new MapLayer("same"));
            Assert.Throws<ArgumentException>(() => mapData.AddLayer(new MapLayer("same")));
        }
    }
}
