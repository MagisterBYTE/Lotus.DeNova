using System.Windows.Media;
using System.Windows.Media.Imaging;

using Lotus.Core;
using Lotus.DeNova.Map;

using Color = System.Windows.Media.Color;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Узел обозревателя карты: видимость, тип сущности, имя, цвет.
    /// </summary>
    public sealed class WorldMapTreeNode : ViewModelHierarchy<object>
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

        private bool _syncing;
        private bool _isVisible = true;

        /// <summary>
        /// Создать узел дерева.
        /// </summary>
        public WorldMapTreeNode(object model, ILotusViewModelHierarchy? parent, string name)
            : base(model, parent, name)
        {
            IsNotify = true;
            EntityIcon = ResolveEntityIcon(model);
            ColorBrush = ResolveColorBrush(model);
            SyncVisibleFromModel();
        }

        /// <summary>
        /// Показывать ли кнопку видимости.
        /// </summary>
        public bool SupportsVisibility =>
            Model is MapLayerBase or MapObject or MapField;

        /// <summary>
        /// Иконка типа сущности (слой / группа / площадь / линия / точка).
        /// </summary>
        public ImageSource? EntityIcon { get; }

        /// <summary>
        /// Иконка видимости (вкл/выкл).
        /// </summary>
        public ImageSource VisibilityIcon =>
            _isVisible ? IconVisibleOn : IconVisibleOff;

        /// <summary>
        /// Кисть цвета объекта (заливка или обводка); <c>null</c>, если цвета нет.
        /// </summary>
        public Brush? ColorBrush { get; }

        /// <summary>
        /// Показывать ли цветовой индикатор.
        /// </summary>
        public bool HasColorSwatch => ColorBrush != null;

        /// <summary>
        /// Видимость узла (слой / объект / поле).
        /// </summary>
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible == value)
                    return;

                _isVisible = value;
                NotifyPropertyChanged(nameof(IsVisible));
                NotifyPropertyChanged(nameof(VisibilityIcon));

                if (_syncing)
                    return;

                ApplyVisibleToModel(value);
                (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            }
        }

        /// <summary>
        /// Переключить видимость.
        /// </summary>
        public void ToggleVisibility()
        {
            if (!SupportsVisibility)
                return;
            IsVisible = !IsVisible;
        }

        /// <inheritdoc />
        public override bool IsSupportViewModel(ILotusViewModelHierarchy viewModel)
        {
            if (viewModel is not WorldMapTreeNode source || ReferenceEquals(source, this))
                return false;
            if (!ReferenceEquals(source.IParent, IParent) || IParent == null)
                return false;

            return CanReorderModels(source.Model, Model);
        }

        private static bool CanReorderModels(object? source, object? target) =>
            (source is MapLayerBase && target is MapLayerBase) ||
            (source is MapObject && target is MapObject);

        /// <summary>
        /// Прочитать Visible из модели.
        /// </summary>
        public void SyncVisibleFromModel()
        {
            _syncing = true;
            try
            {
                _isVisible = Model switch
                {
                    MapLayerBase layer => layer.Visible,
                    MapObject obj => obj.Visible,
                    MapField field => field.Visible,
                    _ => true
                };
                NotifyPropertyChanged(nameof(IsVisible));
                NotifyPropertyChanged(nameof(VisibilityIcon));
                NotifyPropertyChanged(nameof(SupportsVisibility));
            }
            finally
            {
                _syncing = false;
            }
        }

        private void ApplyVisibleToModel(bool visible)
        {
            switch (Model)
            {
                case MapLayerBase layer:
                    layer.Visible = visible;
                    break;
                case MapObject obj:
                    obj.Visible = visible;
                    break;
                case MapField field:
                    field.Visible = visible;
                    break;
            }
        }

        private static ImageSource ResolveEntityIcon(object model) =>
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

        private static Brush? ResolveColorBrush(object model)
        {
            TColor? color = model switch
            {
                MapAreaObject area => area.FillColor ?? area.StrokeColor ??
                    (area.Style is MapStyleArea style ? style.Color : null),
                MapLineObject line => line.StrokeColor ??
                    (line.Style is MapStyleLine style ? style.Color : null),
                MapPointObject point => point.Style is MapStylePoint style ? style.Color : null,
                _ => null
            };

            if (!color.HasValue)
                return null;

            var c = color.Value;
            var brush = new SolidColorBrush(Color.FromArgb(c.A, c.R, c.G, c.B));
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
