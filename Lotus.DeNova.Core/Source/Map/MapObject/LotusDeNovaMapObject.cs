using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Базовый объект карты: идентификатор, отображение и тип геометрии.
    /// </summary>
    public abstract class MapObject : PropertyChangedBase, ILotusIdentifierGlobal
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления объекта карты.
        /// </summary>
        private const string ToStringFormat = "{0} [{1}]";

        /// <summary>
        /// Минимальная прозрачность.
        /// </summary>
        public const int TransparencyMin = 0;

        /// <summary>
        /// Максимальная прозрачность.
        /// </summary>
        public const int TransparencyMax = 100;
        #endregion

        #region Fields
        /// <summary>
        /// Уникальный идентификатор объекта.
        /// </summary>
        private Guid _id;

        /// <summary>
        /// Владеющий набор данных (для резолва Id → объекты).
        /// </summary>
        private MapData? _data;

        /// <summary>
        /// Необязательное имя.
        /// </summary>
        private string? _name;

        /// <summary>
        /// Необязательная группа.
        /// </summary>
        private string? _group;

        /// <summary>
        /// Идентификатор слоя.
        /// </summary>
        private string? _layerId;

        /// <summary>
        /// Слой отображения.
        /// </summary>
        private MapLayer? _layer;

        /// <summary>
        /// Идентификатор стиля.
        /// </summary>
        private string? _styleId;

        /// <summary>
        /// Стиль отображения.
        /// </summary>
        private MapStyleBase? _style;

        /// <summary>
        /// Идентификатор родительского списка (Guid строкой).
        /// </summary>
        private string? _parentListId;

        /// <summary>
        /// Родительский группирующий объект.
        /// </summary>
        private MapListObject? _parentList;

        /// <summary>
        /// Статус видимости.
        /// </summary>
        private bool _visible = true;

        /// <summary>
        /// Порядок отображения внутри слоя/группы (меньше — ниже / рисуется раньше).
        /// </summary>
        private int _order;

        /// <summary>
        /// Прозрачность от 0 до 100.
        /// </summary>
        private int _transparency;

        /// <summary>
        /// Подавление взаимных обновлений Id/ссылок.
        /// </summary>
        private bool _suppressLinkSync;
        #endregion

        #region Properties
        /// <summary>
        /// Уникальный идентификатор объекта.
        /// </summary>
        public Guid Id
        {
            get => _id;
            set
            {
                if (_id == value)
                    return;
                _id = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Владеющий <see cref="MapData"/> (задаётся при добавлении в реестр).
        /// </summary>
        public MapData? Data
        {
            get => _data;
            internal set
            {
                if (ReferenceEquals(_data, value))
                    return;
                _data = value;
                OnPropertyChanged();
                if (value != null && !value.IsReferenceResolveSuspended)
                    ResolveReferences();
            }
        }

        /// <summary>
        /// Необязательное имя.
        /// </summary>
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value)
                    return;
                _name = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Необязательная группа.
        /// </summary>
        public string? Group
        {
            get => _group;
            set
            {
                if (_group == value)
                    return;
                _group = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Идентификатор слоя (можно задать до появления ссылки; резолв через <see cref="Data"/>).
        /// </summary>
        public string? LayerId
        {
            get => _layerId;
            set
            {
                if (string.Equals(_layerId, value, StringComparison.Ordinal))
                    return;

                _layerId = value;
                if (!_suppressLinkSync)
                    ApplyLayerId(value);

                OnPropertyChanged();
                OnPropertyChanged(nameof(Layer));
            }
        }

        /// <summary>
        /// Слой отображения.
        /// </summary>
        public MapLayer? Layer
        {
            get => _layer;
            set
            {
                if (ReferenceEquals(_layer, value))
                    return;

                _layer = value;
                if (!_suppressLinkSync)
                {
                    _suppressLinkSync = true;
                    _layerId = value?.Id;
                    _suppressLinkSync = false;
                    OnPropertyChanged(nameof(LayerId));
                }

                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Идентификатор стиля (резолв через <see cref="Data"/>).
        /// </summary>
        public string? StyleId
        {
            get => _styleId;
            set
            {
                if (string.Equals(_styleId, value, StringComparison.Ordinal))
                    return;

                _styleId = value;
                if (!_suppressLinkSync)
                    ApplyStyleId(value);

                OnPropertyChanged();
                OnPropertyChanged(nameof(Style));
            }
        }

        /// <summary>
        /// Стиль отображения.
        /// </summary>
        public MapStyleBase? Style
        {
            get => _style;
            set
            {
                if (ReferenceEquals(_style, value))
                    return;

                _style = value;
                if (!_suppressLinkSync)
                {
                    _suppressLinkSync = true;
                    _styleId = value?.Id;
                    _suppressLinkSync = false;
                    OnPropertyChanged(nameof(StyleId));
                }

                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Идентификатор родительского <see cref="MapListObject"/> (Guid в строке).
        /// </summary>
        public string? ParentListId
        {
            get => _parentListId;
            set
            {
                if (string.Equals(_parentListId, value, StringComparison.Ordinal))
                    return;

                _parentListId = value;
                if (!_suppressLinkSync)
                    ApplyParentListId(value);

                OnPropertyChanged();
                OnPropertyChanged(nameof(ParentList));
            }
        }

        /// <summary>
        /// Родительский группирующий объект.
        /// </summary>
        public MapListObject? ParentList
        {
            get => _parentList;
            set
            {
                if (ReferenceEquals(_parentList, value))
                    return;

                _parentList = value;
                if (!_suppressLinkSync)
                {
                    _suppressLinkSync = true;
                    _parentListId = value?.Id.ToString("D");
                    _suppressLinkSync = false;
                    OnPropertyChanged(nameof(ParentListId));
                }

                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Статус видимости.
        /// </summary>
        public bool Visible
        {
            get => _visible;
            set
            {
                if (_visible == value)
                    return;
                _visible = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Порядок отображения (меньшее значение — ниже).
        /// </summary>
        public int Order
        {
            get => _order;
            set
            {
                if (_order == value)
                    return;
                _order = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Степень прозрачности от <see cref="TransparencyMin"/> до <see cref="TransparencyMax"/>.
        /// </summary>
        public int Transparency
        {
            get => _transparency;
            set
            {
                var clamped = value;
                if (clamped < TransparencyMin)
                    clamped = TransparencyMin;
                else if (clamped > TransparencyMax)
                    clamped = TransparencyMax;

                if (_transparency == clamped)
                    return;
                _transparency = clamped;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Эффективная видимость: свой <see cref="Visible"/>, цепочка <see cref="ParentList"/>
        /// и <see cref="Layer"/>.<see cref="MapLayerBase.ActualVisible"/>.
        /// </summary>
        public bool ActualVisible
        {
            get
            {
                if (!_visible)
                    return false;

                for (var list = _parentList; list != null; list = list.ParentList)
                {
                    if (!list.Visible)
                        return false;
                }

                if (_layer != null && !_layer.ActualVisible)
                    return false;

                return true;
            }
        }

        /// <summary>
        /// Эффективная прозрачность: объект + <see cref="ParentList"/> + <see cref="Layer"/>.ActualTransparency.
        /// </summary>
        public int ActualTransparency
        {
            get
            {
                var opacity = 1.0 - _transparency / 100.0;
                for (var list = _parentList; list != null; list = list.ParentList)
                    opacity *= 1.0 - list.Transparency / 100.0;

                if (_layer != null)
                    opacity *= 1.0 - _layer.ActualTransparency / 100.0;

                var value = (int)Math.Round((1.0 - opacity) * 100.0);
                if (value < TransparencyMin)
                    return TransparencyMin;
                if (value > TransparencyMax)
                    return TransparencyMax;
                return value;
            }
        }

        /// <summary>
        /// Тип геометрии объекта.
        /// </summary>
        public abstract TMapObjectGeometryType GeometryType { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать объект карты с новым идентификатором.
        /// </summary>
        protected MapObject()
            : this(Guid.NewGuid())
        {
        }

        /// <summary>
        /// Создать объект карты с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        protected MapObject(Guid id)
        {
            Id = id;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление объекта карты.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString()
        {
            var title = string.IsNullOrWhiteSpace(_name) ? Id.ToString() : _name;
            return string.Format(ToStringFormat, title, GeometryType);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Применить идентификатор слоя к ссылке и членству в слое.
        /// </summary>
        private void ApplyLayerId(string? layerId)
        {
            if (_data == null)
                return;

            _suppressLinkSync = true;
            try
            {
                MapLayer? newLayer = null;
                if (!string.IsNullOrEmpty(layerId))
                    newLayer = _data.FindLayer(layerId);

                if (ReferenceEquals(_layer, newLayer))
                    return;

                var oldLayer = _layer;
                if (oldLayer != null)
                    oldLayer.Detach(this);

                _layer = newLayer;
                if (newLayer != null && !newLayer.Contains(this))
                    newLayer.Add(this);
            }
            finally
            {
                _suppressLinkSync = false;
            }
        }

        /// <summary>
        /// Применить идентификатор стиля к ссылке.
        /// </summary>
        private void ApplyStyleId(string? styleId)
        {
            if (_data == null)
                return;

            _suppressLinkSync = true;
            try
            {
                _style = string.IsNullOrEmpty(styleId) ? null : _data.FindStyle(styleId);
            }
            finally
            {
                _suppressLinkSync = false;
            }
        }

        /// <summary>
        /// Применить идентификатор родительского списка к ссылке.
        /// </summary>
        private void ApplyParentListId(string? parentListId)
        {
            if (_data == null)
                return;

            _suppressLinkSync = true;
            try
            {
                MapListObject? newParent = null;
                if (!string.IsNullOrEmpty(parentListId) &&
                    Guid.TryParse(parentListId, out var guid) &&
                    _data.FindObject(guid) is MapListObject list)
                {
                    newParent = list;
                }

                if (ReferenceEquals(_parentList, newParent))
                    return;

                var oldParent = _parentList;
                if (oldParent != null)
                    oldParent.Detach(this);

                _parentList = newParent;
                if (newParent != null && !newParent.Contains(this))
                    newParent.Add(this);
            }
            finally
            {
                _suppressLinkSync = false;
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Перерезолвить ссылки Layer/Style/ParentList по Id через <see cref="Data"/>.
        /// </summary>
        public virtual void ResolveReferences()
        {
            if (_data == null)
                return;

            ApplyLayerId(_layerId);
            ApplyStyleId(_styleId);
            ApplyParentListId(_parentListId);
        }
        #endregion
    }
}
