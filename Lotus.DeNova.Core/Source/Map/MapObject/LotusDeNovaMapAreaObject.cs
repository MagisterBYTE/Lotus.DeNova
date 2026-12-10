using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Площадной объект карты: одна или несколько ячеек <see cref="MapField"/>
    /// (смежность не требуется).
    /// </summary>
    public class MapAreaObject : MapObject
    {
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
        /// Стабильные идентификаторы ячеек объекта.
        /// </summary>
        private int[] _cellIds;

        /// <summary>
        /// Переопределение цвета заливки; <c>null</c> — брать из <see cref="MapObject.Style"/>.
        /// </summary>
        private TColor? _fillColor;

        /// <summary>
        /// Переопределение цвета обводки; <c>null</c> — брать из стиля границы.
        /// </summary>
        private TColor? _strokeColor;

        /// <summary>
        /// Подавление взаимных обновлений Field/FieldId.
        /// </summary>
        private bool _suppressFieldSync;
        #endregion

        #region Properties
        /// <inheritdoc />
        public override TMapObjectGeometryType GeometryType => TMapObjectGeometryType.Area;

        /// <summary>
        /// Цвет заливки объекта. Если задан — имеет приоритет над стилем;
        /// если <c>null</c> — используется <see cref="MapStyleArea.Color"/>.
        /// </summary>
        public TColor? FillColor
        {
            get => _fillColor;
            set
            {
                if (_fillColor.Equals(value))
                    return;
                _fillColor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Цвет обводки объекта. Если задан — имеет приоритет над стилем;
        /// если <c>null</c> — используется <see cref="MapStyleArea.Border"/>.Color.
        /// </summary>
        public TColor? StrokeColor
        {
            get => _strokeColor;
            set
            {
                if (_strokeColor.Equals(value))
                    return;
                _strokeColor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Идентификатор <see cref="MapField"/> (резолв через <see cref="MapObject.Data"/>).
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
        /// Логическое поле, которому принадлежат ячейки.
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
        /// Геометрия Вороного выбранного поля.
        /// </summary>
        public VoronoiField? Voronoi => _field?.Voronoi;

        /// <summary>
        /// Стабильные идентификаторы ячеек объекта (не обязательно смежных).
        /// </summary>
        public int[] CellIds
        {
            get => _cellIds;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (ReferenceEquals(_cellIds, value))
                    return;
                _cellIds = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CellCount));
            }
        }

        /// <summary>
        /// Число ячеек объекта.
        /// </summary>
        public int CellCount => _cellIds.Length;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать площадной объект на ячейках поля.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public MapAreaObject(MapField field, int[] cellIds)
            : this(Guid.NewGuid(), field, cellIds)
        {
        }

        /// <summary>
        /// Создать площадной объект с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public MapAreaObject(Guid id, MapField field, int[] cellIds)
            : base(id)
        {
            _field = field ?? throw new ArgumentNullException(nameof(field));
            _fieldId = field.Id;
            _cellIds = cellIds ?? throw new ArgumentNullException(nameof(cellIds));
            field.EnsureStableIds();
        }

        /// <summary>
        /// Создать площадной объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public MapAreaObject(string fieldId, int[] cellIds)
            : this(Guid.NewGuid(), fieldId, cellIds)
        {
        }

        /// <summary>
        /// Создать площадной объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public MapAreaObject(Guid id, string fieldId, int[] cellIds)
            : base(id)
        {
            if (string.IsNullOrWhiteSpace(fieldId))
                throw new ArgumentException("Field id cannot be null or empty.", nameof(fieldId));
            _fieldId = fieldId;
            _cellIds = cellIds ?? throw new ArgumentNullException(nameof(cellIds));
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Применить FieldId к ссылке через <see cref="MapObject.Data"/>.
        /// </summary>
        private void ApplyFieldId(string? fieldId)
        {
            if (Data == null)
                return;

            _suppressFieldSync = true;
            try
            {
                _field = string.IsNullOrEmpty(fieldId) ? null : Data.FindField(fieldId);
                _field?.EnsureStableIds();
            }
            finally
            {
                _suppressFieldSync = false;
            }
        }

        /// <summary>
        /// Временный регион по текущим ячейкам (для метрик границы).
        /// </summary>
        private VoronoiFieldRegion? CreateRegionView()
        {
            var voronoi = Voronoi;
            if (voronoi == null)
                return null;

            var indexes = voronoi.ResolveStableIdsToIndexes(_cellIds);
            if (indexes.Length == 0)
                return null;
            return new VoronoiFieldRegion(voronoi, 0, indexes);
        }
        #endregion

        #region Main methods
        /// <inheritdoc />
        public override void ResolveReferences()
        {
            base.ResolveReferences();
            ApplyFieldId(_fieldId);
        }

        /// <summary>
        /// Проверить, входит ли ячейка в объект по StableId.
        /// </summary>
        /// <param name="stableId">Стабильный идентификатор ячейки.</param>
        /// <returns><c>true</c>, если ячейка в <see cref="CellIds"/>.</returns>
        public bool Contains(int stableId)
        {
            for (var i = 0; i < _cellIds.Length; i++)
            {
                if (_cellIds[i] == stableId)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Получить ячейки объекта.
        /// </summary>
        /// <returns>Массив ссылок на ячейки; пустой, если поле не задано или id не резолвятся.</returns>
        public VoronoiFieldCell[] GetCells()
        {
            var voronoi = Voronoi;
            if (voronoi == null)
                return [];

            var indexes = voronoi.ResolveStableIdsToIndexes(_cellIds);
            var result = new VoronoiFieldCell[indexes.Length];
            for (var i = 0; i < indexes.Length; i++)
                result[i] = new VoronoiFieldCell(voronoi, indexes[i]);
            return result;
        }

        /// <summary>
        /// Вычислить площадь объекта как сумму площадей ячеек.
        /// </summary>
        /// <returns>Площадь в координатах карты.</returns>
        public double ComputeArea() =>
            CreateRegionView()?.ComputeArea() ?? 0;

        /// <summary>
        /// Вычислить периметр внешнего контура набора ячеек.
        /// </summary>
        /// <returns>Периметр в координатах карты.</returns>
        public double ComputePerimeter() =>
            CreateRegionView()?.ComputePerimeter() ?? 0;

        /// <summary>
        /// Эффективный цвет заливки: <see cref="FillColor"/> или цвет из <see cref="MapStyleArea"/>.
        /// </summary>
        /// <param name="fallback">Запасной цвет, если ни объект, ни стиль не задали цвет.</param>
        public TColor ResolveFillColor(TColor fallback = default)
        {
            if (_fillColor.HasValue)
                return _fillColor.Value;
            if (Style is MapStyleArea areaStyle)
                return areaStyle.Color;
            return fallback;
        }

        /// <summary>
        /// Эффективный цвет обводки: <see cref="StrokeColor"/> или цвет границы стиля.
        /// </summary>
        /// <param name="fallback">Запасной цвет, если ни объект, ни стиль не задали цвет.</param>
        public TColor ResolveStrokeColor(TColor fallback = default)
        {
            if (_strokeColor.HasValue)
                return _strokeColor.Value;
            if (Style is MapStyleArea areaStyle)
                return areaStyle.Border.Color;
            return fallback;
        }
        #endregion
    }
}
