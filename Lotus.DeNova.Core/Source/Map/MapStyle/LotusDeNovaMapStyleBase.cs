using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Базовый стиль отображения объекта карты.
    /// </summary>
    public abstract class MapStyleBase : PropertyChangedBase, ILotusIdentifierId<string>
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления стиля.
        /// </summary>
        private const string ToStringFormat = "{0} ({1})";
        #endregion

        #region Fields
        /// <summary>
        /// Уникальный идентификатор стиля.
        /// </summary>
        private string _id = string.Empty;

        /// <summary>
        /// Необязательное имя.
        /// </summary>
        private string? _name;

        /// <summary>
        /// Необязательная группа.
        /// </summary>
        private string? _group;

        /// <summary>
        /// Непрозрачность 0…1 (множитель к цвету / слою).
        /// </summary>
        private float _opacity = 1f;

        /// <summary>
        /// Радиус размытия в пикселях (FMG <c>blur(Npx)</c> / <c>url(#blurN)</c>); 0 — без фильтра.
        /// </summary>
        private float _blurRadius;
        #endregion

        #region Properties
        /// <summary>
        /// Уникальный идентификатор стиля (строка).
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
        /// Непрозрачность 0…1.
        /// </summary>
        public float Opacity
        {
            get => _opacity;
            set
            {
                var clamped = value < 0f ? 0f : value > 1f ? 1f : value;
                if (Math.Abs(_opacity - clamped) < 1e-6f)
                    return;
                _opacity = clamped;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Радиус размытия в пикселях; 0 — фильтр выключен.
        /// </summary>
        public float BlurRadius
        {
            get => _blurRadius;
            set
            {
                var clamped = value < 0f ? 0f : value;
                if (Math.Abs(_blurRadius - clamped) < 1e-6f)
                    return;
                _blurRadius = clamped;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Есть ли активный фильтр размытия.
        /// </summary>
        public bool HasBlur => _blurRadius > 0f;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать стиль с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        protected MapStyleBase(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Style id cannot be null or empty.", nameof(id));
            Id = id;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление стиля.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString()
        {
            var title = string.IsNullOrWhiteSpace(_name) ? Id : _name;
            return string.Format(ToStringFormat, title, GetType().Name);
        }
        #endregion
    }
}
