using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Стиль площадного объекта карты: заливка (solid/pattern) и граница.
    /// </summary>
    public class MapStyleArea : MapStyleBase
    {
        #region Fields
        /// <summary>
        /// Вид заливки.
        /// </summary>
        private TMapFillKind _fillKind = TMapFillKind.Solid;

        /// <summary>
        /// Цвет заливки.
        /// </summary>
        private TColor _color = XColors.Gray;

        /// <summary>
        /// Именованный паттерн заливки (для <see cref="TMapFillKind.Pattern"/>).
        /// </summary>
        private TMapFillPattern _pattern = TMapFillPattern.None;

        /// <summary>
        /// Шаг паттерна в мировых единицах.
        /// </summary>
        private float _patternScale = 8f;

        /// <summary>
        /// Цвет штрихов паттерна; если не задан — адаптер выбирает контраст от <see cref="Color"/>.
        /// </summary>
        private TColor? _patternColor;

        /// <summary>
        /// Стиль границы.
        /// </summary>
        private MapStyleLine _border;
        #endregion

        #region Properties
        /// <summary>
        /// Вид заливки.
        /// </summary>
        public TMapFillKind FillKind
        {
            get => _fillKind;
            set
            {
                if (_fillKind == value)
                    return;
                _fillKind = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Цвет заливки.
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
        /// Именованный паттерн заливки.
        /// </summary>
        public TMapFillPattern Pattern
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
        /// Шаг паттерна в мировых единицах.
        /// </summary>
        public float PatternScale
        {
            get => _patternScale;
            set
            {
                if (Math.Abs(_patternScale - value) < 1e-6f)
                    return;
                _patternScale = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Цвет штрихов паттерна; <c>null</c> — выбрать в адаптере.
        /// </summary>
        public TColor? PatternColor
        {
            get => _patternColor;
            set
            {
                if (_patternColor.Equals(value))
                    return;
                _patternColor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Стиль границы площадного объекта.
        /// </summary>
        public MapStyleLine Border
        {
            get => _border;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (ReferenceEquals(_border, value))
                    return;
                _border = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать стиль площади с границей по умолчанию.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        public MapStyleArea(string id)
            : this(id, new MapStyleLine(id + ".border"))
        {
        }

        /// <summary>
        /// Создать стиль площади с заданной границей.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        /// <param name="border">Стиль границы.</param>
        public MapStyleArea(string id, MapStyleLine border)
            : base(id)
        {
            _border = border ?? throw new ArgumentNullException(nameof(border));
        }
        #endregion
    }
}
