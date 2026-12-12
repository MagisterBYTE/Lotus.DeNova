using System.ComponentModel;

using Lotus.Core;
using Lotus.Core.Inspector;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Базовый узел организации отображения карты: слой или набор слоёв.
    /// </summary>
    public abstract class MapLayerBase : PropertyChangedBase, ILotusIdentifierId<string>, ILotusSupportEditInspector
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
        [DisplayName("Id")]
        [Category("Основные")]
        [LotusCategoryOrder(0)]
        [LotusPropertyOrder(0)]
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
        [Browsable(false)]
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
        [DisplayName("Имя")]
        [Category("Основные")]
        [LotusPropertyOrder(1)]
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
        [DisplayName("Группа")]
        [Category("Основные")]
        [LotusPropertyOrder(2)]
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
        [DisplayName("Видимость")]
        [Category("Отображение")]
        [LotusCategoryOrder(1)]
        [LotusPropertyOrder(0)]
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
        [Browsable(false)]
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
        [DisplayName("Прозрачность")]
        [Category("Отображение")]
        [LotusPropertyOrder(1)]
        [LotusMinValue(TransparencyMin)]
        [LotusMaxValue(TransparencyMax)]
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
        [Browsable(false)]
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
        [Browsable(false)]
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
        [Browsable(false)]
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
        [Browsable(false)]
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

        #region ILotusSupportEditInspector
        /// <inheritdoc />
        [Browsable(false)]
        public virtual string InspectorTypeName => "Слой";

        /// <inheritdoc />
        [Browsable(false)]
        public virtual string InspectorObjectName =>
            string.IsNullOrWhiteSpace(Name) ? Id : Name!;

        /// <inheritdoc />
        public virtual CPropertyDesc[] GetPropertiesDesc() =>
        [
            new CPropertyDesc
            {
                PropertyName = nameof(Id),
                DisplayName = "Id",
                Category = "Основные",
                CategoryOrder = 0,
                PropertyOrder = 0
            },
            new CPropertyDesc
            {
                PropertyName = nameof(Name),
                DisplayName = "Имя",
                Category = "Основные",
                CategoryOrder = 0,
                PropertyOrder = 1
            },
            new CPropertyDesc
            {
                PropertyName = nameof(Group),
                DisplayName = "Группа",
                Category = "Основные",
                CategoryOrder = 0,
                PropertyOrder = 2
            },
            new CPropertyDesc
            {
                PropertyName = nameof(Visible),
                DisplayName = "Видимость",
                Category = "Отображение",
                CategoryOrder = 1,
                PropertyOrder = 0
            },
            new CPropertyDesc
            {
                PropertyName = nameof(Transparency),
                DisplayName = "Прозрачность",
                Category = "Отображение",
                CategoryOrder = 1,
                PropertyOrder = 1
            },
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(Order)),
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(ActualVisible)),
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(ActualTransparency)),
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(ParentSetId)),
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(Data)),
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(ParentSet)),
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(InspectorTypeName)),
            CPropertyDesc.OverrideHide<MapLayerBase>(nameof(InspectorObjectName)),
        ];
        #endregion
    }
}
