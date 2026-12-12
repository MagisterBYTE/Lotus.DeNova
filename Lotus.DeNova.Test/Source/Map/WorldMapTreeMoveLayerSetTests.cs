using Lotus.Core;
using Lotus.DeNova.Map;

namespace Lotus.DeNova.Test.Map
{
    /// <summary>
    /// DnD: перемещение <see cref="MapLayerSet"/> в дереве обозревателя.
    /// </summary>
    public sealed class WorldMapTreeMoveLayerSetTests
    {
        [Fact]
        public void MoveLayerSet_Into_CousinSet_Reparents()
        {
            // 1
            //   1.1
            //     1.1.1
            //   1.2
            //     1.2.1  → into 1.1.1
            var (root, s111, s12, s121) = BuildSampleTree();

            var sourceNode = FindNode(root, s121);
            Assert.NotNull(sourceNode);

            var moved = sourceNode!.MoveLayerSet(s121, s111, TWorldMapTreeDropPosition.Into);

            Assert.True(moved);
            Assert.Same(s111, s121.ParentSet);
            Assert.Contains(s121, s111.Items);
            Assert.DoesNotContain(s121, s12.Items);

            var rebuiltSource = FindNode(root, s121);
            Assert.NotNull(rebuiltSource);
            Assert.Same(s111, ((WorldMapTreeNode)rebuiltSource!.IParent!).Model);
        }

        [Fact]
        public void MoveLayerSet_Before_CousinSet_ReparentsNextTo()
        {
            // 1.2.1 → before 1.1.1  ⇒ оба под 1.1, порядок 1.2.1, 1.1.1
            var (root, s111, s12, s121) = BuildSampleTree();
            var s11 = (MapLayerSet)((WorldMapTreeNode)FindNode(root, s111)!.IParent!).Model!;

            var sourceNode = FindNode(root, s121);
            Assert.NotNull(sourceNode);

            var moved = sourceNode!.MoveLayerSet(s121, s111, TWorldMapTreeDropPosition.Before);

            Assert.True(moved);
            Assert.Same(s11, s121.ParentSet);
            Assert.DoesNotContain(s121, s12.Items);
            Assert.Equal(0, IndexOf(s11, s121));
            Assert.Equal(1, IndexOf(s11, s111));
        }

        [Fact]
        public void CanAcceptChild_AllowsLayerSetIntoOtherBranch()
        {
            var (root, s111, _, s121) = BuildSampleTree();
            var targetNode = FindNode(root, s111)!;
            var sourceNode = FindNode(root, s121)!;

            Assert.True(targetNode.CanAcceptChildViewModel(sourceNode));
            Assert.True(targetNode.IsSupportViewModel(sourceNode));
        }

        private static (WorldMapTreeNode Root, MapLayerSet S111, MapLayerSet S12, MapLayerSet S121) BuildSampleTree()
        {
            var data = new MapData();
            var s1 = new MapLayerSet("1") { Name = "1" };
            var s11 = new MapLayerSet("1.1") { Name = "1.1" };
            var s111 = new MapLayerSet("1.1.1") { Name = "1.1.1" };
            var s12 = new MapLayerSet("1.2") { Name = "1.2" };
            var s121 = new MapLayerSet("1.2.1") { Name = "1.2.1" };

            foreach (var set in new[] { s1, s11, s111, s12, s121 })
                data.AddLayerSet(set);

            s1.Add(s11);
            s1.Add(s12);
            s11.Add(s111);
            s12.Add(s121);
            data.AddRootLayerSetId(s1.Id);

            var map = new WorldMap { Name = "Test", Data = data };
            var tree = new WorldMapTreeCollection(map);
            var root = CollectionViewModelHierarchy<WorldMapTreeNode, object>.Build(map, tree);
            tree.Add(root);
            return (root, s111, s12, s121);
        }

        private static int IndexOf(MapLayerSet set, MapLayerBase item)
        {
            for (var i = 0; i < set.ItemCount; i++)
            {
                if (ReferenceEquals(set.Items[i], item))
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
