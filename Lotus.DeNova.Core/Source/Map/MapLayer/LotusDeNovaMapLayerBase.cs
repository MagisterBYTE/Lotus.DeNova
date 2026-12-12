using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Базовый узел организации отображения карты: слой или набор слоёв.
    /// </summary>
    public abstract class MapLayerBase : PropertyChangedBase, ILotusIdentifierId<string>
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления.
        /// </summary>
        private const string ToStringFormat = "{0} ({1})";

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
        /// Уникальный строковый идентификатор.
        /// </summary>
        private string _id = string.Empty;

        /// <summary>
        /// Владеющий набор данных.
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
        /// Статус видимости.
        /// </summary>
        private bool _visible = true;

        /// <summary>
        /// Порядок отображения (меньше — ниже / рисуется раньше).
        /// </summary>
        private int _order;

        /// <summary>
        /// Прозрачность от 0 до 100.
        /// </summary>
        private int _transparency;

        /// <summary>
        /// Идентификатор родительского набора.
        /// </summary>
        private string? _parentSetId;

        /// <summary>
        /// Родительский набор слоёв.
        /// </summary>
        private MapLayerSet? _parentSet;

        /// <summary>
        /// Подавление взаимных обновлений Id/ссылок.
        /// </summary>
        private bool _suppressLinkSync;
        #endregion

        #region Properties
        /// <summary>
        /// Уникальный строковый идентификатор.
        /// </summary>
        public string Id
        {
            get => _id;
            set
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(value);
                if (string.Equals(_id, value, StringComparison.Ordinal))
                    return;
                _id = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Владеющий <see cref="MapData"/>.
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
        /// Статус видимости узла.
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
        /// Эффективная видимость: свой <see cref="Visible"/> и все предки <see cref="ParentSet"/>.
        /// </summary>
        public bool ActualVisible
        {
            get
            {
                if (!_visible)
                    return false;

                for (var parent = _parentSet; parent != null; parent = parent.ParentSet)
                {
                    if (!parent.Visible)
                        return false;
                }

                return true;
            }
        }

        /// <summary>
        /// Эффективная прозрачность: композиция с предками <see cref="ParentSet"/>
        /// (произведение opacities → обратно в 0…100).
        /// </summary>
        public int ActualTransparency
        {
            get
            {
                var opacity = 1.0 - _transparency / 100.0;
                for (var parent = _parentSet; parent != null; parent = parent.ParentSet)
                    opacity *= 1.0 - parent.Transparency / 100.0;

                var value = (int)Math.Round((1.0 - opacity) * 100.0);
                if (value < TransparencyMin)
                    return TransparencyMin;
                if (value > TransparencyMax)
                    return TransparencyMax;
                return value;
            }
        }

        /// <summary>
        /// Идентификатор родительского <see cref="MapLayerSet"/>.
        /// </summary>
        public string? ParentSetId
        {
            get => _parentSetId;
            set
            {
                if (string.Equals(_parentSetId, value, StringComparison.Ordinal))
                    return;

                _parentSetId = value;
                if (!_suppressLinkSync)
                    ApplyParentSetId(value);

                OnPropertyChanged();
                OnPropertyChanged(nameof(ParentSet));
            }
        }

        /// <summary>
        /// Родительский набор слоёв.
        /// </summary>
        public MapLayerSet? ParentSet
        {
            get => _parentSet;
            set
            {
                if (ReferenceEquals(_parentSet, value))
                    return;

                _parentSet = value;
                if (!_suppressLinkSync)
                {
                    _suppressLinkSync = true;
                    _parentSetId = value?.Id;
                    _suppressLinkSync = false;
                    OnPropertyChanged(nameof(ParentSetId));
                }

                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать узел слоя/набора с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        protected MapLayerBase(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Layer id cannot be null or empty.", nameof(id));
            Id = id;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление узла.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString()
        {
            var title = string.IsNullOrWhiteSpace(_name) ? Id : _name;
            return string.Format(ToStringFormat, title, GetType().Name);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Установить родительский набор без обратной записи в его Items (для MapLayerSet.Add).
        /// </summary>
        /// <param name="parentSet">Родительский набор.</param>
        internal void SetParentSetInternal(MapLayerSet? parentSet)
        {
            _suppressLinkSync = true;
            _parentSet = parentSet;
            _parentSetId = parentSet?.Id;
            _suppressLinkSync = false;
            OnPropertyChanged(nameof(ParentSet));
            OnPropertyChanged(nameof(ParentSetId));
        }

        /// <summary>
        /// Применить ParentSetId к ссылке и членству.
        /// </summary>
        private void ApplyParentSetId(string? parentSetId)
        {
            if (_data == null)
                return;

            _suppressLinkSync = true;
            try
            {
                MapLayerSet? newParent = null;
                if (!string.IsNullOrEmpty(parentSetId))
                    newParent = _data.FindLayerSet(parentSetId);

                if (ReferenceEquals(_parentSet, newParent))
                    return;

                var oldParent = _parentSet;
                if (oldParent != null)
                    oldParent.Detach(this);

                _parentSet = newParent;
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
        /// Перерезолвить <see cref="ParentSet"/> по <see cref="ParentSetId"/>.
        /// </summary>
        public virtual void ResolveReferences()
        {
            if (_data == null)
                return;

            ApplyParentSetId(_parentSetId);
        }
        #endregion
    }
}
