using Lotus.Core;
using Lotus.DeNova.Map;

using CoreWorldMapTreeCollection = Lotus.DeNova.Map.WorldMapTreeCollection;
using CoreWorldMapTreeNode = Lotus.DeNova.Map.WorldMapTreeNode;

namespace Lotus.DeNova.Editor.Map
{
	/// <summary>
	/// WPF-коллекция дерева обозревателя: создаёт <see cref="WorldMapTreeNode"/>.
	/// </summary>
	public sealed class WorldMapTreeCollection : CoreWorldMapTreeCollection
	{
		/// <summary>
		/// Создать коллекцию для карты мира.
		/// </summary>
		public WorldMapTreeCollection(WorldMap map, Action? onInvalidate = null)
			: base(map, onInvalidate)
		{
		}

		/// <inheritdoc />
		protected override CoreWorldMapTreeNode CreateNode(
			object model,
			ILotusViewModelHierarchy? parent,
			string name) =>
			new WorldMapTreeNode(model, parent, name);
	}
}
