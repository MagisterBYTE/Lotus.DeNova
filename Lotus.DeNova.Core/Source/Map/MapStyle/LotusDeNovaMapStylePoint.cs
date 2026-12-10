using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Стиль точечного объекта карты: цвет, размер и паттерн контура маркера.
    /// </summary>
    public class MapStylePoint : MapStyleBase
    {
        #region Fields
        /// <summary>
        /// Цвет точки.
        /// </summary>
        private TColor _color = XColors.Black;

        /// <summary>
        /// Размер маркера в мировых единицах.
        /// </summary>
        private float _size = 4f;

        /// <summary>
        /// Пресет паттерна контура маркера.
        /// </summary>
        private TMapStrokePattern _pattern = TMapStrokePattern.Solid;
        #endregion

        #region Properties
        /// <summary>
        /// Цвет точки.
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
        /// Размер маркера в мировых единицах.
        /// </summary>
        public float Size
        {
            get => _size;
            set
            {
                if (Math.Abs(_size - value) < 1e-6f)
                    return;
                _size = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Пресет паттерна контура маркера.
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
        #endregion

        #region Constructors
        /// <summary>
        /// Создать стиль точки.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        public MapStylePoint(string id)
            : base(id)
        {
        }
        #endregion
    }
}
