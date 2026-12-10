using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Стиль текстового объекта карты: цвет, шрифт и базовый размер.
    /// Единицы размера — мировые координаты карты.
    /// </summary>
    public class MapStyleText : MapStyleBase
    {
        #region Const
        /// <summary>
        /// Семейство шрифта по умолчанию.
        /// </summary>
        public const string DefaultFontFamily = "sans-serif";

        /// <summary>
        /// Размер шрифта по умолчанию в мировых единицах.
        /// </summary>
        public const float DefaultFontSize = 12f;
        #endregion

        #region Fields
        /// <summary>
        /// Цвет текста.
        /// </summary>
        private TColor _color = XColors.Black;

        /// <summary>
        /// Семейство шрифта.
        /// </summary>
        private string _fontFamily = DefaultFontFamily;

        /// <summary>
        /// Базовый размер шрифта в мировых единицах.
        /// </summary>
        private float _fontSize = DefaultFontSize;

        /// <summary>
        /// Межбуквенный интервал.
        /// </summary>
        private float _letterSpacing;
        #endregion

        #region Properties
        /// <summary>
        /// Цвет текста.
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
        /// Семейство шрифта (декларативное имя для адаптера Unity/WPF).
        /// </summary>
        public string FontFamily
        {
            get => _fontFamily;
            set
            {
                var next = string.IsNullOrWhiteSpace(value) ? DefaultFontFamily : value;
                if (string.Equals(_fontFamily, next, StringComparison.Ordinal))
                    return;
                _fontFamily = next;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Базовый размер шрифта в мировых единицах карты.
        /// </summary>
        public float FontSize
        {
            get => _fontSize;
            set
            {
                if (Math.Abs(_fontSize - value) < 1e-6f)
                    return;
                _fontSize = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Межбуквенный интервал (мировые единицы).
        /// </summary>
        public float LetterSpacing
        {
            get => _letterSpacing;
            set
            {
                if (Math.Abs(_letterSpacing - value) < 1e-6f)
                    return;
                _letterSpacing = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать стиль текста.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        public MapStyleText(string id)
            : base(id)
        {
        }
        #endregion
    }
}
