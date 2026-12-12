using Lotus.Core;
using Lotus.DeNova.Map;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// DnD: перемещение <see cref="MapObject"/> / <see cref="MapListObject"/>.
    /// </summary>
    public sealed class WorldMapTreeMoveObjectTests
    {
        [Fact]
        public void MoveObject_DispatchesMapListObject()
        {
            var (root, layer, groupA, groupB, child) = BuildSample();
            var sourceNode = FindNode(root, groupA)!;

            var moved = sourceNode.MoveObject(groupA, groupB, TWorldMapTreeDropPosition.Into);

            Assert.True(moved);
            Assert.Same(groupB, groupA.ParentList);
            Assert.Contains(groupA, groupB.Objects);
        }

        [Fact]
        public void MoveObject_Into_List_ReparentsChild()
        {
            var (root, layer, groupA, groupB, child) = BuildSample();
            var sourceNode = FindNode(root, child)!;

            var moved = sourceNode.MoveObject(child, groupB, TWorldMapTreeDropPosition.Into);

            Assert.True(moved);
            Assert.Same(groupB, child.ParentList);
            Assert.DoesNotContain(child, groupA.Objects);
            Assert.Contains(child, groupB.Objects);
        }

        [Fact]
        public void MoveObject_SiblingReorder_SyncsListOrder()
        {
            var (root, layer, groupA, _, child) = BuildSample();
            var second = new MapListObject { Name = "Second" };
            layer.Data!.AddObject(second);
            layer.Add(second);
            groupA.Add(second);
            // Rebuild children under groupA
            var groupNode = FindNode(root, groupA)!;
            groupNode.IViewModels.Clear();
            CollectionViewModelHierarchy<WorldMapTreeNode, object>.BuildFromParent(
                groupNode, (ILotusCollectionViewModelHierarchy)root.IOwner!);

            var sourceNode = FindNode(root, second)!;
            var moved = sourceNode.MoveObject(second, child, TWorldMapTreeDropPosition.Before);

            Assert.True(moved);
            Assert.Equal(0, IndexOf(groupA, second));
            Assert.Equal(1, IndexOf(groupA, child));
        }

        private static (WorldMapTreeNode Root, MapLayer Layer, MapListObject GroupA, MapListObject GroupB, MapObject Child)
            BuildSample()
        {
            var data = new MapData();
            var layer = new MapLayer("layer") { Name = "Layer" };
            data.AddLayer(layer);

            var groupA = new MapListObject { Name = "A" };
            var groupB = new MapListObject { Name = "B" };
            var child = new MapListObject { Name = "Child" };
            data.AddObject(groupA);
            data.AddObject(groupB);
            data.AddObject(child);

            layer.Add(groupA);
            layer.Add(groupB);
            layer.Add(child);
            groupA.Add(child);

            var map = new WorldMap { Name = "Test", Data = data };
            var tree = new WorldMapTreeCollection(map);
            var root = CollectionViewModelHierarchy<WorldMapTreeNode, object>.Build(map, tree);
            tree.Add(root);
            return (root, layer, groupA, groupB, child);
        }

        private static int IndexOf(MapListObject list, MapObject item)
        {
            for (var i = 0; i < list.ObjectCount; i++)
            {
                if (ReferenceEquals(list.Objects[i], item))
                    return i;
            }

            return -1;
        }

        private static WorldMapTreeNode? FindNode(WorldMapTreeNode node, object model)
        {
            if (ReferenceEquals(node.Model, model))
                return node;

            for (var i = 0; i < node.Count; i++)
            {
                if (node[i] is WorldMapTreeNode child)
                {
                    var found = FindNode(child, model);
                    if (found != null)
                        return found;
                }
            }

            return null;
        }
    }
}
