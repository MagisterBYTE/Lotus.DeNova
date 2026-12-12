using System.Windows.Media;
using System.Windows.Media.Imaging;

using Lotus.Core;
using Lotus.DeNova.Map;

using CoreWorldMapTreeNode = Lotus.DeNova.Map.WorldMapTreeNode;
using Color = System.Windows.Media.Color;

namespace Lotus.DeNova.Editor.Map
{
	/// <summary>
	/// WPF-узел обозревателя: иконки и кисть цвета поверх Core.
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
