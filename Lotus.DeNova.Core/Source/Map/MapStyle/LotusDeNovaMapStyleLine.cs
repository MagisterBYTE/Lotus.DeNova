using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Стиль линейного объекта карты: цвет, толщина, паттерн штриха, cap/join.
    /// Единицы ширины и dash — мировые координаты карты.
    /// </summary>
    public class MapStyleLine : MapStyleBase
    {
        #region Fields
        /// <summary>
        /// Включён ли штрих.
        /// </summary>
        private bool _enabled = true;

        /// <summary>
        /// Цвет линии.
        /// </summary>
        private TColor _color = XColors.Black;

        /// <summary>
        /// Толщина линии в мировых единицах.
        /// </summary>
        private float _width = 1f;

        /// <summary>
        /// Пресет паттерна штриха.
        /// </summary>
        private TMapStrokePattern _pattern = TMapStrokePattern.Solid;

        /// <summary>
        /// Пользовательский dash-паттерн (пары on/off); для Solid обычно <c>null</c>.
        /// </summary>
        private float[]? _dashPattern;

        /// <summary>
        /// Смещение dash-паттерна.
        /// </summary>
        private float _dashOffset;

        /// <summary>
        /// Форма окончания линии.
        /// </summary>
        private TMapLineCap _cap = TMapLineCap.Butt;

        /// <summary>
        /// Способ соединения сегментов.
        /// </summary>
        private TMapLineJoin _join = TMapLineJoin.Miter;
        #endregion

        #region Properties
        /// <summary>
        /// Включён ли штрих.
        /// </summary>
        public bool Enabled
        {
            get => _enabled;
            set
            {
                if (_enabled == value)
                    return;
                _enabled = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Цвет линии.
        /// </summary>
        public TColor Color
        {
            get => _color;
            set
            {
                if (_color.Equals(value))
                    return;
                _color = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Толщина линии в мировых единицах.
        /// </summary>
        public float Width
        {
            get => _width;
            set
            {
                if (Math.Abs(_width - value) < 1e-6f)
                    return;
                _width = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Пресет паттерна штриха.
        /// </summary>
        public TMapStrokePattern Pattern
        {
            get => _pattern;
            set
            {
                if (_pattern == value)
                    return;
                _pattern = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Пользовательский dash-паттерн (пары on/off в мировых единицах).
        /// </summary>
        public float[]? DashPattern
        {
            get => _dashPattern;
            set
            {
                if (ReferenceEquals(_dashPattern, value))
                    return;
                _dashPattern = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Смещение dash-паттерна.
        /// </summary>
        public float DashOffset
        {
            get => _dashOffset;
            set
            {
                if (Math.Abs(_dashOffset - value) < 1e-6f)
                    return;
                _dashOffset = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Форма окончания линии.
        /// </summary>
        public TMapLineCap Cap
        {
            get => _cap;
            set
            {
                if (_cap == value)
                    return;
                _cap = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Способ соединения сегментов.
        /// </summary>
        public TMapLineJoin Join
        {
            get => _join;
            set
            {
                if (_join == value)
                    return;
                _join = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать стиль линии.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        public MapStyleLine(string id)
            : base(id)
        {
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получить эффективный dash-массив для рендерера (<c>null</c> = сплошная линия).
        /// </summary>
        /// <returns>Паттерн on/off или <c>null</c>.</returns>
        public float[]? ResolveDashPattern() =>
            XMapStrokePatterns.Resolve(_pattern, _dashPattern);
        #endregion
    }
}
