using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Узел обозревателя карты мира: видимость, тип сущности, имя, цвет.
    /// Платформо-независимая база; WPF-обёртка задаёт иконки как <see cref="object"/>.
    /// </summary>
    public class WorldMapTreeNode : ViewModelHierarchy<object>
    {
        #region Fields
        /// <summary>
        /// Подавление записи Visible обратно в модель при синхронизации.
        /// </summary>
        private bool _syncing;

        /// <summary>
        /// Видимость узла.
        /// </summary>
        private bool _isVisible = true;

        /// <summary>
        /// Иконка «видимость вкл» (платформенный ресурс).
        /// </summary>
        private object? _iconVisibleOn;

        /// <summary>
        /// Иконка «видимость выкл» (платформенный ресурс).
        /// </summary>
        private object? _iconVisibleOff;
        #endregion

        #region Properties
        /// <summary>
        /// Показывать ли управление видимостью.
        /// </summary>
        public bool SupportsVisibility =>
            Model is MapLayerBase or MapObject or MapField;

        /// <summary>
        /// Иконка типа сущности (платформенный объект, например ImageSource).
        /// </summary>
        public object? EntityIcon { get; protected set; }

        /// <summary>
        /// Иконка видимости (вкл/выкл).
        /// </summary>
        public object? VisibilityIcon =>
            _isVisible ? _iconVisibleOn : _iconVisibleOff;

        /// <summary>
        /// Цвет объекта (заливка или обводка); <c>null</c>, если цвета нет.
        /// </summary>
        public TColor? Color { get; protected set; }

        /// <summary>
        /// Показывать ли цветовой индикатор.
        /// </summary>
        public bool HasColorSwatch => Color.HasValue;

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
        #endregion

        #region Constructors
        /// <summary>
        /// Создать узел дерева.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        /// <param name="parent">Родительский узел.</param>
        /// <param name="name">Отображаемое имя.</param>
        public WorldMapTreeNode(object model, ILotusViewModelHierarchy? parent, string name)
            : base(model, parent, name)
        {
            IsNotify = true;
            EntityIcon = ResolveEntityIcon(model);
            Color = ResolveColor(model);
            SyncVisibleFromModel();
        }
        #endregion

        #region Main methods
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

        /// <summary>
        /// Задать иконки видимости (вызывается WPF-обёрткой).
        /// </summary>
        /// <param name="visibleOn">Иконка «вкл».</param>
        /// <param name="visibleOff">Иконка «выкл».</param>
        public void SetVisibilityIcons(object? visibleOn, object? visibleOff)
        {
            _iconVisibleOn = visibleOn;
            _iconVisibleOff = visibleOff;
            NotifyPropertyChanged(nameof(VisibilityIcon));
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Разрешить иконку типа сущности. В Core по умолчанию <c>null</c>;
        /// WPF-наследник переопределяет и возвращает ImageSource.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        protected virtual object? ResolveEntityIcon(object model) => null;

        /// <summary>
        /// Цвет из модели объекта карты.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        protected virtual TColor? ResolveColor(object model) =>
            model switch
            {
                MapAreaObject area => area.FillColor ?? area.StrokeColor ??
                    (area.Style is MapStyleArea style ? style.Color : null),
                MapLineObject line => line.StrokeColor ??
                    (line.Style is MapStyleLine style ? style.Color : null),
                MapPointObject point => point.Style is MapStylePoint style ? style.Color : null,
                _ => null
            };

        /// <summary>
        /// Можно ли менять порядок source относительно target на одном уровне.
        /// </summary>
        protected static bool CanReorderModels(object? source, object? target) =>
            (source is MapLayerBase && target is MapLayerBase) ||
            (source is MapObject && target is MapObject);

        /// <summary>
        /// Записать видимость в модель.
        /// </summary>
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
        #endregion
    }
}
