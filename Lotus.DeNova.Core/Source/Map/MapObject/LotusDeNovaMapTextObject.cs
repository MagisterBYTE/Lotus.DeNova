using Lotus.Maths;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Текстовый объект карты: размещение в точке или вдоль пути по якорям Вороного.
    /// </summary>
    public class MapTextObject : MapObject
    {
        #region Const
        /// <summary>
        /// Множитель размера шрифта по умолчанию (100%).
        /// </summary>
        public const float DefaultFontSizePercent = 100f;

        /// <summary>
        /// Стартовое смещение текста по пути по умолчанию (середина).
        /// </summary>
        public const float DefaultStartOffsetPercent = 50f;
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
        /// Отображаемый текст.
        /// </summary>
        private string _text = string.Empty;

        /// <summary>
        /// Узлы размещения (1 — точка, ≥2 — путь).
        /// </summary>
        private MapVoronoiAnchor[] _anchors;

        /// <summary>
        /// Смещение по X (как FMG dx).
        /// </summary>
        private double _offsetX;

        /// <summary>
        /// Смещение по Y (как FMG dy).
        /// </summary>
        private double _offsetY;

        /// <summary>
        /// Множитель размера шрифта в процентах.
        /// </summary>
        private float _fontSizePercent = DefaultFontSizePercent;

        /// <summary>
        /// Межбуквенный интервал (override поверх стиля).
        /// </summary>
        private float _letterSpacing;

        /// <summary>
        /// Стартовое смещение текста вдоль пути в процентах.
        /// </summary>
        private float _startOffsetPercent = DefaultStartOffsetPercent;

        /// <summary>
        /// Подавление взаимных обновлений Field/FieldId.
        /// </summary>
        private bool _suppressFieldSync;
        #endregion

        #region Properties
        /// <inheritdoc />
        public override TMapObjectGeometryType GeometryType => TMapObjectGeometryType.Text;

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
        /// Отображаемый текст.
        /// </summary>
        public string Text
        {
            get => _text;
            set
            {
                var next = value ?? string.Empty;
                if (string.Equals(_text, next, StringComparison.Ordinal))
                    return;
                _text = next;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Узлы размещения: один якорь — точка, два и более — путь.
        /// </summary>
        public MapVoronoiAnchor[] Anchors
        {
            get => _anchors;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                if (value.Length < 1)
                    throw new ArgumentException("Text object requires at least one anchor.", nameof(value));
                if (ReferenceEquals(_anchors, value))
                    return;
                _anchors = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(AnchorCount));
                OnPropertyChanged(nameof(IsPathPlacement));
            }
        }

        /// <summary>
        /// Число узлов размещения.
        /// </summary>
        public int AnchorCount => _anchors.Length;

        /// <summary>
        /// Размещение вдоль пути (<see cref="Anchors"/> содержит не менее двух узлов).
        /// </summary>
        public bool IsPathPlacement => _anchors.Length >= 2;

        /// <summary>
        /// Смещение по X относительно якоря / пути.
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
        /// Смещение по Y относительно якоря / пути.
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
        /// Множитель размера шрифта в процентах (100 = базовый размер стиля).
        /// </summary>
        public float FontSizePercent
        {
            get => _fontSizePercent;
            set
            {
                if (Math.Abs(_fontSizePercent - value) < 1e-6f)
                    return;
                _fontSizePercent = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Межбуквенный интервал объекта (суммируется со стилем на стороне рендера).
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

        /// <summary>
        /// Стартовое смещение текста вдоль пути в процентах длины (по умолчанию 50).
        /// </summary>
        public float StartOffsetPercent
        {
            get => _startOffsetPercent;
            set
            {
                if (Math.Abs(_startOffsetPercent - value) < 1e-6f)
                    return;
                _startOffsetPercent = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать текстовый объект.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="text">Отображаемый текст.</param>
        /// <param name="anchors">Узлы размещения (не менее одного).</param>
        public MapTextObject(MapField field, string text, MapVoronoiAnchor[] anchors)
            : this(Guid.NewGuid(), field, text, anchors)
        {
        }

        /// <summary>
        /// Создать текстовый объект с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="text">Отображаемый текст.</param>
        /// <param name="anchors">Узлы размещения (не менее одного).</param>
        public MapTextObject(Guid id, MapField field, string text, MapVoronoiAnchor[] anchors)
            : base(id)
        {
            _field = field ?? throw new ArgumentNullException(nameof(field));
            _fieldId = field.Id;
            _text = text ?? string.Empty;
            ArgumentNullException.ThrowIfNull(anchors);
            if (anchors.Length < 1)
                throw new ArgumentException("Text object requires at least one anchor.", nameof(anchors));
            _anchors = anchors;
        }

        /// <summary>
        /// Создать текстовый объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="text">Отображаемый текст.</param>
        /// <param name="anchors">Узлы размещения.</param>
        public MapTextObject(string fieldId, string text, MapVoronoiAnchor[] anchors)
            : this(Guid.NewGuid(), fieldId, text, anchors)
        {
        }

        /// <summary>
        /// Создать текстовый объект с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="text">Отображаемый текст.</param>
        /// <param name="anchors">Узлы размещения.</param>
        public MapTextObject(Guid id, string fieldId, string text, MapVoronoiAnchor[] anchors)
            : base(id)
        {
            if (string.IsNullOrWhiteSpace(fieldId))
                throw new ArgumentException("Field id cannot be null or empty.", nameof(fieldId));
            ArgumentNullException.ThrowIfNull(anchors);
            if (anchors.Length < 1)
                throw new ArgumentException("Text object requires at least one anchor.", nameof(anchors));

            _fieldId = fieldId;
            _text = text ?? string.Empty;
            _anchors = anchors;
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
        /// Получить мировую позицию якоря (первый узел + offset).
        /// </summary>
        /// <returns>Координаты на карте; <see cref="Vector2D.Zero"/>, если поле не задано.</returns>
        public Vector2D GetPosition()
        {
            var voronoi = Voronoi;
            if (voronoi == null || _anchors.Length < 1)
                return Vector2D.Zero;

            var point = _anchors[0].Resolve(voronoi);
            return new Vector2D(point.X + _offsetX, point.Y + _offsetY);
        }

        /// <summary>
        /// Получить полилинию пути в мировых координатах (без offset).
        /// </summary>
        /// <returns>Узлы пути; пустой массив, если размещение не path или поле не задано.</returns>
        public Vector2D[] GetPath()
        {
            if (!IsPathPlacement)
                return [];

            var voronoi = Voronoi;
            if (voronoi == null)
                return [];

            var result = new Vector2D[_anchors.Length];
            for (var i = 0; i < _anchors.Length; i++)
                result[i] = _anchors[i].Resolve(voronoi);
            return result;
        }

        /// <summary>
        /// Эффективный размер шрифта: <c>style.FontSize * FontSizePercent / 100</c>.
        /// </summary>
        /// <param name="style">Стиль текста; если <c>null</c>, берётся <see cref="MapObject.Style"/> как <see cref="MapStyleText"/>.</param>
        /// <returns>Размер в мировых единицах; 0, если стиль недоступен.</returns>
        public float ResolveFontSize(MapStyleText? style = null)
        {
            style ??= Style as MapStyleText;
            if (style == null)
                return 0f;
            return style.FontSize * (_fontSizePercent / 100f);
        }
        #endregion
    }
}
