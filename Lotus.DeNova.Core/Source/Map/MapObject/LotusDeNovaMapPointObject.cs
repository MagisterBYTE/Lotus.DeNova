using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Точечный объект карты: привязка к центру или углу ячейки <see cref="MapField"/>.
    /// </summary>
    public class MapPointObject : MapObject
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
        /// Привязка точки к топологии поля.
        /// </summary>
        private MapVoronoiAnchor _anchor;

        /// <summary>
        /// Подавление взаимных обновлений Field/FieldId.
        /// </summary>
        private bool _suppressFieldSync;
        #endregion

        #region Properties
        /// <inheritdoc />
        public override TMapObjectGeometryType GeometryType => TMapObjectGeometryType.Point;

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
        /// Привязка к центру или углу ячейки.
        /// </summary>
        public MapVoronoiAnchor Anchor
        {
            get => _anchor;
            set
            {
                if (_anchor.Equals(value))
                    return;
                _anchor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Тип привязки.
        /// </summary>
        public TMapVoronoiAnchorKind AnchorKind => _anchor.Kind;

        /// <summary>
        /// Индекс ячейки или вершины (в зависимости от <see cref="AnchorKind"/>).
        /// </summary>
        public int AnchorIndex => _anchor.Index;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать точечный объект.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchor">Привязка к центру или углу ячейки.</param>
        public MapPointObject(MapField field, MapVoronoiAnchor anchor)
            : this(Guid.NewGuid(), field, anchor)
        {
        }

        /// <summary>
        /// Создать точечный объект с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchor">Привязка к центру или углу ячейки.</param>
        public MapPointObject(Guid id, MapField field, MapVoronoiAnchor anchor)
            : base(id)
        {
            _field = field ?? throw new ArgumentNullException(nameof(field));
            _fieldId = field.Id;
            _anchor = anchor;
        }

        /// <summary>
        /// Создать точечный объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchor">Привязка.</param>
        public MapPointObject(string fieldId, MapVoronoiAnchor anchor)
            : this(Guid.NewGuid(), fieldId, anchor)
        {
        }

        /// <summary>
        /// Создать точечный объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchor">Привязка.</param>
        public MapPointObject(Guid id, string fieldId, MapVoronoiAnchor anchor)
            : base(id)
        {
            if (string.IsNullOrWhiteSpace(fieldId))
                throw new ArgumentException("Field id cannot be null or empty.", nameof(fieldId));
            _fieldId = fieldId;
            _anchor = anchor;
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
        /// Получить мировую позицию точки.
        /// </summary>
        /// <returns>Координаты на карте; <see cref="Vector2D.Zero"/>, если поле не задано.</returns>
        public Vector2D GetPosition()
        {
            var voronoi = Voronoi;
            return voronoi == null ? Vector2D.Zero : _anchor.Resolve(voronoi);
        }
        #endregion
    }
}
