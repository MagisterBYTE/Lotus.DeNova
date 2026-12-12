using Lotus.DeNova.Map;

using CoreWorldMapTreeCollection = Lotus.DeNova.Map.WorldMapTreeCollection;
using CoreWorldProject = Lotus.DeNova.Map.WorldProject;

namespace Lotus.DeNova.Editor.Map
{
	/// <summary>
	/// WPF-проект карты: дерево с Editor-<see cref="WorldMapTreeNode"/>.
	/// </summary>
	public sealed class WorldProject : CoreWorldProject
	{
		private WorldProject(WorldMap map, string? name = null)
			: base(map, name)
		{
		}

		/// <summary>
		/// Создать проект вокруг уже собранной карты (например после FMG-импорта).
		/// </summary>
		public new static WorldProject Create(WorldMap map, string? name = null, bool rebuildTree = true)
		{
			var project = new WorldProject(map, name);
			if (rebuildTree)
				project.RebuildTree();
			return project;
		}

		/// <summary>
		/// Создать пустой проект с новой картой мира.
		/// </summary>
		public new static WorldProject CreateEmpty(string? name = null, bool rebuildTree = true) =>
			Create(new WorldMap { Name = name }, name, rebuildTree);

		/// <inheritdoc />
		protected override CoreWorldMapTreeCollection CreateTreeCollection(WorldMap map) =>
			new WorldMapTreeCollection(map, OnInvalidate);
	}
}
