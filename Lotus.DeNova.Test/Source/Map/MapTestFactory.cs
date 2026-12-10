using Lotus.Core;
using Lotus.DeNova.Map;
using Lotus.Maths;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// Фабрика минимальных данных карты для unit-тестов (без Делоне).
    /// </summary>
    public static class MapTestFactory
    {
        /// <summary>
        /// Две смежные квадратные ячейки 1×1: [0,1]×[0,1] и [1,2]×[0,1].
        /// </summary>
        public static VoronoiField CreateTwoCellVoronoi()
        {
            return new VoronoiField
            {
                Width = 2,
                Height = 1,
                Spacing = 1,
                Sites =
                [
                    new Vector2D(0.5, 0.5),
                    new Vector2D(1.5, 0.5)
                ],
                Boundary = [],
                Cells = new VoronoiCells
                {
                    Indexes = [0, 1],
                    StableIds = [0, 1],
                    VertexIds =
                    [
                        [0, 1, 2, 3],
                        [1, 4, 5, 2]
                    ],
                    Neighbors =
                    [
                        [1],
                        [0]
                    ],
                    Border = [1, 1],
                    Height = [10f, 20f]
                },
                Vertices = new VoronoiVertices
                {
                    Positions =
                    [
                        new Vector2D(0, 0),
                        new Vector2D(1, 0),
                        new Vector2D(1, 1),
                        new Vector2D(0, 1),
                        new Vector2D(2, 0),
                        new Vector2D(2, 1)
                    ],
                    NeighborVertices = [[], [], [], [], [], []],
                    AdjacentCells = [[], [], [], [], [], []]
                }
            };
        }

        /// <summary>
        /// Две ячейки с non-identity StableIds: индексы 0/1 → StableId 100/101.
        /// </summary>
        public static VoronoiField CreateTwoCellVoronoiNonIdentityStableIds()
        {
            var field = CreateTwoCellVoronoi();
            field.Cells.StableIds = [100, 101];
            field.InvalidateStableIdIndex();
            return field;
        }

        /// <summary>
        /// Собрать небольшой <see cref="MapData"/> с полем, стилями, слоями, объектами и иерархией.
        /// </summary>
        public static MapData CreateSampleMapData()
        {
            var mapData = new MapData { Name = "SampleMap" };

            var field = new MapField("field-main", CreateTwoCellVoronoi())
            {
                Name = "Main",
                OffsetX = 10,
                OffsetY = 20,
                Rotation = 15
            };
            mapData.AddField(field);

            var lineStyle = new MapStyleLine("style-line")
            {
                Name = "Line",
                Color = XColors.Red,
                Width = 2.5f,
                Pattern = TMapStrokePattern.Dashed
            };
            mapData.AddStyle(lineStyle);

            var areaStyle = new MapStyleArea("style-area")
            {
                Name = "Area",
                Color = XColors.Green,
                FillKind = TMapFillKind.Solid
            };
            areaStyle.Border.Color = XColors.Blue;
            areaStyle.Border.Width = 1.2f;
            mapData.AddStyle(areaStyle);

            var pointStyle = new MapStylePoint("style-point")
            {
                Name = "Point",
                Color = XColors.Yellow,
                Size = 3f
            };
            mapData.AddStyle(pointStyle);

            var textStyle = new MapStyleText("style-text")
            {
                Name = "Text",
                Color = XColors.Black,
                FontFamily = "serif",
                FontSize = 14f,
                LetterSpacing = 0.5f
            };
            mapData.AddStyle(textStyle);

            var layerTerrain = new MapLayer("layer-terrain")
            {
                Name = "Terrain",
                Visible = true
            };
            var layerMarks = new MapLayer("layer-marks")
            {
                Name = "Marks",
                Visible = true
            };
            mapData.AddLayer(layerTerrain);
            mapData.AddLayer(layerMarks);

            var rootSet = new MapLayerSet("set-root") { Name = "Root" };
            var nestedSet = new MapLayerSet("set-nested") { Name = "Nested" };
            mapData.AddLayerSet(rootSet);
            mapData.AddLayerSet(nestedSet);
            nestedSet.Add(layerMarks);
            rootSet.Add(layerTerrain);
            rootSet.Add(nestedSet);
            mapData.AddRootLayerSetId(rootSet.Id);
            mapData.ActiveLayerSetId = rootSet.Id;

            var area = new MapAreaObject(field, [0, 1])
            {
                Name = "BothCells",
                StyleId = areaStyle.Id
            };
            var point = new MapPointObject(field, MapVoronoiAnchor.FromCellCenter(0))
            {
                Name = "Center0",
                StyleId = pointStyle.Id
            };
            var line = new MapLineObject(field,
            [
                MapVoronoiAnchor.FromCellCenter(0),
                MapVoronoiAnchor.FromCellVertex(1),
                MapVoronoiAnchor.FromCellCenter(1)
            ])
            {
                Name = "Path",
                StyleId = lineStyle.Id
            };
            var pointText = new MapTextObject(field, "Capital",
            [
                MapVoronoiAnchor.FromCellCenter(0)
            ])
            {
                Name = "LabelPoint",
                StyleId = textStyle.Id,
                OffsetX = 0.1,
                OffsetY = -0.2,
                FontSizePercent = 120f
            };
            var pathText = new MapTextObject(field, "River",
            [
                MapVoronoiAnchor.FromCellCenter(0),
                MapVoronoiAnchor.FromCellVertex(1),
                MapVoronoiAnchor.FromCellCenter(1)
            ])
            {
                Name = "LabelPath",
                StyleId = textStyle.Id,
                StartOffsetPercent = 40f,
                LetterSpacing = 1.5f
            };
            var list = new MapListObject
            {
                Name = "Group",
                Visible = true,
                Transparency = 10
            };

            mapData.AddObject(area);
            mapData.AddObject(point);
            mapData.AddObject(line);
            mapData.AddObject(pointText);
            mapData.AddObject(pathText);
            mapData.AddObject(list);

            layerTerrain.Add(area);
            layerMarks.Add(point);
            layerMarks.Add(line);
            layerMarks.Add(pointText);
            layerMarks.Add(pathText);
            layerMarks.Add(list);
            list.Add(point);

            return mapData;
        }
    }
}
