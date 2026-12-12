using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Базовая сущность карты мира (логика/метаданные) с опциональной геометрией на карте.
    /// </summary>
    public class WorldMapEntity : PropertyChangedBase, ILotusIdentifierId<string>
    {
        #region Fields
        /// <summary>
        /// Идентификатор сущности (доменный, строковый).
        /// </summary>
        private string _id;

        /// <summary>
        /// Необязательное имя.
        /// </summary>
        private string? _name;

        /// <summary>
        /// Необязательная группа.
        /// </summary>
        private string? _group;

        /// <summary>
        /// Опциональный объект отображения на карте.
        /// </summary>
        private MapObject? _mapObject;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать сущность карты мира.
        /// </summary>
        /// <param name="id">Доменный идентификатор.</param>
        /// <param name="mapObject">Опциональная геометрия/отображение.</param>
        public WorldMapEntity(string id, MapObject? mapObject = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            _id = id;
            _mapObject = mapObject;
        }
        #endregion

        #region Properties
        /// <summary>
        /// Доменный идентификатор сущности.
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
        /// Опциональный объект карты (геометрия / стиль / слой).
        /// </summary>
        public MapObject? MapObject
        {
            get => _mapObject;
            set
            {
                if (ReferenceEquals(_mapObject, value))
                    return;
                _mapObject = value;
                OnPropertyChanged();
            }
        }
        #endregion
    }
}
