using Lotus.Core;
using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Линейный объект карты: ломаная из точек, привязанных к центрам или углам ячеек.
    /// </summary>
    public class MapLineObject : MapObject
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
        /// Узлы ломаной (каждый — центр или угол ячейки).
        /// </summary>
        private MapVoronoiAnchor[] _anchors;

        /// <summary>
        /// Переопределение цвета линии; <c>null</c> — брать из <see cref="MapObject.Style"/>.
        /// </summary>
        private TColor? _strokeColor;

        /// <summary>
        /// Подавление взаимных обновлений Field/FieldId.
        /// </summary>
        private bool _suppressFieldSync;
        #endregion

        #region Properties
        /// <inheritdoc />
        public override TMapObjectGeometryType GeometryType => TMapObjectGeometryType.Linear;

        /// <summary>
        /// Цвет линии. Если задан — имеет приоритет над стилем;
        /// если <c>null</c> — используется <see cref="MapStyleLine.Color"/>.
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
        /// Геометрия Вороного выбранного поля.
        /// </summary>
        public VoronoiField? Voronoi => _field?.Voronoi;

        /// <summary>
        /// Узлы ломаной (центры и/или углы ячеек).
        /// </summary>
        public MapVoronoiAnchor[] Anchors
        {
            get => _anchors;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (ReferenceEquals(_anchors, value))
                    return;
                _anchors = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PointCount));
            }
        }

        /// <summary>
        /// Число узлов ломаной.
        /// </summary>
        public int PointCount => _anchors.Length;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать линейный объект.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public MapLineObject(MapField field, MapVoronoiAnchor[] anchors)
            : this(Guid.NewGuid(), field, anchors)
        {
        }

        /// <summary>
        /// Создать линейный объект с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public MapLineObject(Guid id, MapField field, MapVoronoiAnchor[] anchors)
            : base(id)
        {
            _field = field ?? throw new ArgumentNullException(nameof(field));
            _fieldId = field.Id;
            _anchors = anchors ?? throw new ArgumentNullException(nameof(anchors));
        }

        /// <summary>
        /// Создать линейный объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public MapLineObject(string fieldId, MapVoronoiAnchor[] anchors)
            : this(Guid.NewGuid(), fieldId, anchors)
        {
        }

        /// <summary>
        /// Создать линейный объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public MapLineObject(Guid id, string fieldId, MapVoronoiAnchor[] anchors)
            : base(id)
        {
            if (string.IsNullOrWhiteSpace(fieldId))
                throw new ArgumentException("Field id cannot be null or empty.", nameof(fieldId));
            _fieldId = fieldId;
            _anchors = anchors ?? throw new ArgumentNullException(nameof(anchors));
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
            }
            finally
            {
                _suppressFieldSync = false;
            }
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
        /// Получить полилинию в мировых координатах.
        /// </summary>
        /// <returns>Массив позиций узлов; пустой, если поле не задано.</returns>
        public Vector2D[] GetPolyline()
        {
            var voronoi = Voronoi;
            if (voronoi == null)
                return [];

            var result = new Vector2D[_anchors.Length];
            for (var i = 0; i < _anchors.Length; i++)
                result[i] = _anchors[i].Resolve(voronoi);
            return result;
        }

        /// <summary>
        /// Вычислить длину ломаной (сумма длин сегментов).
        /// </summary>
        /// <returns>Длина в координатах карты; <c>0</c>, если узлов меньше двух или поле не задано.</returns>
        public double ComputeLength()
        {
            var voronoi = Voronoi;
            if (voronoi == null || _anchors.Length < 2)
                return 0;

            double sum = 0;
            var prev = _anchors[0].Resolve(voronoi);
            for (var i = 1; i < _anchors.Length; i++)
            {
                var next = _anchors[i].Resolve(voronoi);
                var dx = next.X - prev.X;
                var dy = next.Y - prev.Y;
                sum += Math.Sqrt((dx * dx) + (dy * dy));
                prev = next;
            }

            return sum;
        }

        /// <summary>
        /// Эффективный цвет линии: <see cref="StrokeColor"/> или цвет из <see cref="MapStyleLine"/>.
        /// </summary>
        /// <param name="fallback">Запасной цвет, если ни объект, ни стиль не задали цвет.</param>
        public TColor ResolveStrokeColor(TColor fallback = default)
        {
            if (_strokeColor.HasValue)
                return _strokeColor.Value;
            if (Style is MapStyleLine lineStyle)
                return lineStyle.Color;
            return fallback;
        }
        #endregion
    }
}
