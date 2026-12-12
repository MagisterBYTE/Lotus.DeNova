using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

using Lotus.Core;
using Lotus.DeNova.Map;
using Lotus.Windows;

using CoreWorldMapTreeNode = Lotus.DeNova.Map.WorldMapTreeNode;

namespace Lotus.DeNova.Editor.Map
{
	/// <summary>
	/// WPF-узел обозревателя: иконки, кисть цвета и контекстное меню.
	/// </summary>
	public sealed class WorldMapTreeNode : CoreWorldMapTreeNode
	{
		private const string DrawingPack =
			"pack://application:,,,/Lotus.Windows;component/Resources/Icons/Drawing/";

		private static readonly ImageSource IconVisibleOn = LoadIcon("Fatcow_visiblemode_on_32.png");
		private static readonly ImageSource IconVisibleOff = LoadIcon("Fatcow_visiblemode_off_32.png");
		private static readonly ImageSource IconLayer = LoadIcon("Fatcow_layers_map_16.png");
		private static readonly ImageSource IconLayerSet = LoadIcon("Fatcow_soil_layers_16.png");
		private static readonly ImageSource IconGroup = LoadIcon("Fatcow_dit_group_32.png");
		private static readonly ImageSource IconArea = LoadIcon("Fatcow_reate_polygon_32.png");
		private static readonly ImageSource IconLine = LoadIcon("Fatcow_reate_polyline_32.png");
		private static readonly ImageSource IconPoint = LoadIcon("Fatcow_reate_ellipse_32.png");
		private static readonly ImageSource IconField = LoadIcon("Fatcow_soil_layers_16.png");
		private static readonly ImageSource IconMap = LoadIcon("Fatcow_layers_map_16.png");
		private static readonly ImageSource IconText = LoadIcon("Fatcow_reate_text_32.png");

		/// <summary>
		/// Создать узел дерева.
		/// </summary>
		public WorldMapTreeNode(object model, ILotusViewModelHierarchy? parent, string name)
			: base(model, parent, name)
		{
			SetVisibilityIcons(IconVisibleOn, IconVisibleOff);
			ColorBrush = CreateColorBrush(Color);
			SetContextMenu();
		}

		/// <summary>
		/// Кисть цвета объекта; <c>null</c>, если цвета нет.
		/// </summary>
		public Brush? ColorBrush { get; }

		/// <inheritdoc />
		protected override object? ResolveEntityIcon(object model) =>
			model switch
			{
				WorldMap => IconMap,
				MapField => IconField,
				MapLayerSet => IconLayerSet,
				MapLayer => IconLayer,
				MapListObject => IconGroup,
				MapAreaObject => IconArea,
				MapLineObject => IconLine,
				MapPointObject => IconPoint,
				MapTextObject => IconText,
				_ => IconGroup
			};

		/// <inheritdoc />
		public override void OpenContextMenu(object contextMenu)
		{
			if (contextMenu is not ContextMenu windowContextMenu ||
			    _contextMenuUI is not CUIContextMenuWindows windowsMenu)
				return;

			// CUIContextMenu.IsCreatedItems — bool?; null != false, поэтому пункты
			// никогда не попадали в ContextMenu без явной инициализации.
			if (windowsMenu.IsCreatedItems != true)
				windowsMenu.IsCreatedItems = false;

			windowsMenu.SetCommandsDefault(windowContextMenu);
		}

		private void SetContextMenu()
		{
			switch (Model)
			{
				case MapLayer:
					_contextMenuUI = CreateLayerMenu();
					break;
				case MapLayerSet:
					_contextMenuUI = CreateLayerSetMenu();
					break;
				default:
					_contextMenuUI = new CUIContextMenuWindows { ViewModel = this };
					break;
			}
		}

		private CUIContextMenuWindows CreateLayerMenu()
		{
			var menu = new CUIContextMenuWindows { ViewModel = this };
			menu.AddItem("Создать группу слоёв", _ => CreateLayerGroupUnderLayer());
			menu.AddItem("Создать группу объектов", _ => CreateObjectGroupUnderLayer());
			return menu;
		}

		private CUIContextMenuWindows CreateLayerSetMenu()
		{
			var menu = new CUIContextMenuWindows { ViewModel = this };
			menu.AddItem("Создать группу слоёв", _ => CreateLayerGroupUnderLayerSet());
			return menu;
		}

		private void CreateLayerGroupUnderLayer()
		{
			if (Model is not MapLayer layer)
				return;

			var data = layer.Data;
			if (data == null)
				return;

			var set = new MapLayerSet(NewLayerSetId()) { Name = "Новая группа слоёв" };
			data.AddLayerSet(set);

			// Группа — сосед ниже слоя в родителе (MapLayerSet или корень MapData).
			if (layer.ParentSet != null)
			{
				var parentSet = layer.ParentSet;
				var index = IndexOfItem(parentSet, layer);
				parentSet.Insert(index >= 0 ? index + 1 : parentSet.ItemCount, set);
				if (IParent != null)
					RebuildChildren(IParent);
			}
			else
			{
				data.AddRootLayerSetId(set.Id);
				if (IParent != null)
					RebuildChildren(IParent);
			}
		}

		private void CreateObjectGroupUnderLayer()
		{
			if (Model is not MapLayer layer)
				return;

			var group = new MapListObject { Name = "Новая группа объектов" };
			layer.Data?.AddObject(group);
			layer.Insert(0, group);
			RebuildChildren(this);
			IsExpanded = true;
		}

		private void CreateLayerGroupUnderLayerSet()
		{
			if (Model is not MapLayerSet parentSet)
				return;

			var data = parentSet.Data;
			if (data == null)
				return;

			var set = new MapLayerSet(NewLayerSetId()) { Name = "Новая группа слоёв" };
			data.AddLayerSet(set);
			parentSet.Add(set);
			RebuildChildren(this);
			IsExpanded = true;
		}

		private static int IndexOfItem(MapLayerSet parent, MapLayerBase item)
		{
			for (var i = 0; i < parent.ItemCount; i++)
			{
				if (ReferenceEquals(parent.Items[i], item))
					return i;
			}

			return -1;
		}

		private void RebuildChildren(ILotusViewModelHierarchy node)
		{
			if (node is CoreWorldMapTreeNode coreNode)
			{
				RebuildChildrenPreservingExpansion(coreNode);
				return;
			}

			if (node.IOwner is not ILotusCollectionViewModelHierarchy owner)
				return;

			node.IViewModels.Clear();
			CollectionViewModelHierarchy<CoreWorldMapTreeNode, object>.BuildFromParent(node, owner);
		}

		private static string NewLayerSetId() => $"layer-set-{Guid.NewGuid():N}";

		private static Brush? CreateColorBrush(TColor? color)
		{
			if (!color.HasValue)
				return null;

			var c = color.Value;
			var brush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(c.A, c.R, c.G, c.B));
			brush.Freeze();
			return brush;
		}

		private static ImageSource LoadIcon(string fileName)
		{
			var image = new BitmapImage();
			image.BeginInit();
			image.UriSource = new Uri(DrawingPack + fileName, UriKind.Absolute);
			image.CacheOption = BitmapCacheOption.OnLoad;
			image.EndInit();
			image.Freeze();
			return image;
		}
	}
}
