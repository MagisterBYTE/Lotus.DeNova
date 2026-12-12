using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Логическая оболочка над <see cref="VoronoiField"/>: идентификатор, видимость и трансформ размещения.
    /// </summary>
    public class MapField : PropertyChangedBase, ILotusIdentifierId<string>
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления поля.
        /// </summary>
        private const string ToStringFormat = "{0} ({1} cells)";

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
        /// Прозрачность от 0 до 100.
        /// </summary>
        private int _transparency;

        /// <summary>
        /// Смещение по X в мировых координатах карты.
        /// </summary>
        private double _offsetX;

        /// <summary>
        /// Смещение по Y в мировых координатах карты.
        /// </summary>
        private double _offsetY;

        /// <summary>
        /// Поворот в градусах (против часовой стрелки).
        /// </summary>
        private double _rotation;

        /// <summary>
        /// Геометрия Вороного.
        /// </summary>
        private VoronoiField _voronoi;

        /// <summary>
        /// Уникальный строковый идентификатор.
        /// </summary>
        private string _id = string.Empty;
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
        /// Статус видимости поля.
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
        /// Смещение по X в мировых координатах карты.
        /// </summary>
        public double OffsetX
        {
            get => _offsetX;
            set
            {
                if (Math.Abs(_offsetX - value) < 1e-12)
                    return;
                _offsetX = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Смещение по Y в мировых координатах карты.
        /// </summary>
        public double OffsetY
        {
            get => _offsetY;
            set
            {
                if (Math.Abs(_offsetY - value) < 1e-12)
                    return;
                _offsetY = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Поворот поля в градусах (против часовой стрелки вокруг начала локальных координат).
        /// </summary>
        public double Rotation
        {
            get => _rotation;
            set
            {
                if (Math.Abs(_rotation - value) < 1e-12)
                    return;
                _rotation = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Геометрия Вороного (сайты, ячейки, вершины).
        /// </summary>
        public VoronoiField Voronoi
        {
            get => _voronoi;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (ReferenceEquals(_voronoi, value))
                    return;
                _voronoi = value;
                _voronoi.EnsureStableIds();
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать поле с новым пустым <see cref="VoronoiField"/>.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        public MapField(string id)
            : this(id, new VoronoiField())
        {
        }

        /// <summary>
        /// Создать поле над существующей геометрией Вороного.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        /// <param name="voronoi">Геометрия Вороного.</param>
        public MapField(string id, VoronoiField voronoi)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Field id cannot be null or empty.", nameof(id));
            Id = id;
            _voronoi = voronoi ?? throw new ArgumentNullException(nameof(voronoi));
            _voronoi.EnsureStableIds();
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление поля.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString()
        {
            var title = string.IsNullOrWhiteSpace(_name) ? Id : _name;
            return string.Format(ToStringFormat, title, _voronoi.CellCount);
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Гарантировать корректные StableIds на геометрии поля.
        /// </summary>
        public void EnsureStableIds() => _voronoi.EnsureStableIds();

        /// <summary>
        /// Получить StableId по runtime-индексу.
        /// </summary>
        /// <param name="index">Индекс ячейки.</param>
        /// <returns>Стабильный идентификатор.</returns>
        public int GetStableId(int index) => _voronoi.GetStableId(index);

        /// <summary>
        /// Найти runtime-индекс по StableId.
        /// </summary>
        /// <param name="stableId">Стабильный идентификатор.</param>
        /// <param name="index">Индекс ячейки.</param>
        /// <returns><c>true</c>, если найден.</returns>
        public bool TryGetIndexByStableId(int stableId, out int index) =>
            _voronoi.TryGetIndexByStableId(stableId, out index);
        #endregion
    }
}
