using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Игровая ячейка карты (лор): стабильная привязка к геометрии и параметры верхнего слоя (покрытие/климат).
    /// Не дублирует топологию Вороного.
    /// </summary>
    public class WorldMapCell : PropertyChangedBase
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления.
        /// </summary>
        private const string ToStringFormat = "Cell Stable#{0}";

        /// <summary>
        /// Минимальная температура (°C).
        /// </summary>
        public const float TemperatureMin = -50f;

        /// <summary>
        /// Максимальная температура (°C).
        /// </summary>
        public const float TemperatureMax = 50f;
        #endregion

        #region Fields
        /// <summary>
        /// Идентификатор логического поля.
        /// </summary>
        private string? _fieldId;

        /// <summary>
        /// Логическое поле карты.
        /// </summary>
        private MapField? _field;

        /// <summary>
        /// Стабильный идентификатор геометрической ячейки.
        /// </summary>
        private int _stableId;

        /// <summary>
        /// Идентификатор типа покрытия / биома (каталог).
        /// </summary>
        private string? _coverTypeId;

        /// <summary>
        /// Температура, °C.
        /// </summary>
        private float _temperature;

        /// <summary>
        /// Влажность / осадки.
        /// </summary>
        private float _moisture;

        /// <summary>
        /// Подавление взаимных обновлений Field/FieldId.
        /// </summary>
        private bool _suppressFieldSync;
        #endregion

        #region Properties
        /// <summary>
        /// Стабильный идентификатор ячейки на поле.
        /// </summary>
        public int StableId
        {
            get => _stableId;
            set
            {
                if (_stableId == value)
                    return;
                _stableId = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Идентификатор <see cref="MapField"/>.
        /// </summary>
        public string? FieldId
        {
            get => _fieldId;
            set
            {
                if (string.Equals(_fieldId, value, StringComparison.Ordinal))
                    return;

                _fieldId = value;
                if (!_suppressFieldSync)
                    ApplyFieldId(value);

                OnPropertyChanged();
                OnPropertyChanged(nameof(Field));
            }
        }

        /// <summary>
        /// Логическое поле карты.
        /// </summary>
        public MapField? Field
        {
            get => _field;
            set
            {
                if (ReferenceEquals(_field, value))
                    return;

                _field = value;
                if (!_suppressFieldSync)
                {
                    _suppressFieldSync = true;
                    _fieldId = value?.Id;
                    _suppressFieldSync = false;
                    OnPropertyChanged(nameof(FieldId));
                }

                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Тип покрытия / биом (строковый id каталога).
        /// </summary>
        public string? CoverTypeId
        {
            get => _coverTypeId;
            set
            {
                if (string.Equals(_coverTypeId, value, StringComparison.Ordinal))
                    return;
                _coverTypeId = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Температура от <see cref="TemperatureMin"/> до <see cref="TemperatureMax"/> (°C).
        /// </summary>
        public float Temperature
        {
            get => _temperature;
            set
            {
                var clamped = value;
                if (clamped < TemperatureMin)
                    clamped = TemperatureMin;
                else if (clamped > TemperatureMax)
                    clamped = TemperatureMax;

                if (Math.Abs(_temperature - clamped) < 1e-6f)
                    return;
                _temperature = clamped;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Влажность / количество осадков (сырое значение; нормализация позже).
        /// </summary>
        public float Moisture
        {
            get => _moisture;
            set
            {
                if (Math.Abs(_moisture - value) < 1e-6f)
                    return;
                _moisture = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать игровую ячейку.
        /// </summary>
        /// <param name="field">Логическое поле.</param>
        /// <param name="stableId">Стабильный id геометрической ячейки.</param>
        public WorldMapCell(MapField field, int stableId)
        {
            _field = field ?? throw new ArgumentNullException(nameof(field));
            _fieldId = field.Id;
            _stableId = stableId;
            field.EnsureStableIds();
        }

        /// <summary>
        /// Создать игровую ячейку с отложенным резолвом поля.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="stableId">Стабильный id геометрической ячейки.</param>
        public WorldMapCell(string fieldId, int stableId)
        {
            if (string.IsNullOrWhiteSpace(fieldId))
                throw new ArgumentException("Field id cannot be null or empty.", nameof(fieldId));
            _fieldId = fieldId;
            _stableId = stableId;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление ячейки.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString() =>
            string.Format(ToStringFormat, _stableId);
        #endregion

        #region Service methods
        /// <summary>
        /// Применить FieldId (если есть внешний <see cref="MapData"/> у поля — через уже заданную ссылку).
        /// </summary>
        private void ApplyFieldId(string? fieldId)
        {
            if (_field?.Data == null)
                return;

            _suppressFieldSync = true;
            try
            {
                _field = string.IsNullOrEmpty(fieldId) ? null : _field.Data.FindField(fieldId);
            }
            finally
            {
                _suppressFieldSync = false;
            }
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Получить геометрическую ячейку Вороного по <see cref="StableId"/>.
        /// </summary>
        /// <returns>Ссылка на геометрию или <c>null</c>, если поле/id недоступны.</returns>
        public VoronoiFieldCell? TryGetGeometry()
        {
            var voronoi = _field?.Voronoi;
            if (voronoi == null)
                return null;
            if (!voronoi.TryGetIndexByStableId(_stableId, out var index))
                return null;
            return new VoronoiFieldCell(voronoi, index);
        }
        #endregion
    }
}
