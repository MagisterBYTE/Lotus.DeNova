using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Сводные данные карты: поля, слои, наборы слоёв, объекты и стили с методами управления.
    /// </summary>
    public class MapData : PropertyChangedBase, ILotusViewModelBuilder
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления.
        /// </summary>
        private const string ToStringFormat = "MapData F:{0} L:{1} LS:{2} O:{3} S:{4}";
        #endregion

        #region Fields
        /// <summary>
        /// Поля карты.
        /// </summary>
        private readonly List<MapField> _fields = new();

        /// <summary>
        /// Слои карты.
        /// </summary>
        private readonly List<MapLayer> _layers = new();

        /// <summary>
        /// Наборы слоёв.
        /// </summary>
        private readonly List<MapLayerSet> _layerSets = new();

        /// <summary>
        /// Объекты карты.
        /// </summary>
        private readonly List<MapObject> _objects = new();

        /// <summary>
        /// Стили карты.
        /// </summary>
        private readonly List<MapStyleBase> _styles = new();

        /// <summary>
        /// Идентификаторы корневых наборов слоёв (порядок дерева верхнего уровня).
        /// </summary>
        private readonly List<string> _rootLayerSetIds = new();

        /// <summary>
        /// Необязательное имя набора данных.
        /// </summary>
        private string? _name;

        /// <summary>
        /// Идентификатор активного набора слоёв.
        /// </summary>
        private string? _activeLayerSetId;

        /// <summary>
        /// Счётчик приостановки авто-резолва ссылок (для пакетной загрузки).
        /// </summary>
        private int _resolveSuspendCount;
        #endregion

        #region Properties
        /// <summary>
        /// Необязательное имя набора данных.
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
        /// Поля карты.
        /// </summary>
        public IReadOnlyList<MapField> Fields => _fields;

        /// <summary>
        /// Слои карты.
        /// </summary>
        public IReadOnlyList<MapLayer> Layers => _layers;

        /// <summary>
        /// Наборы слоёв.
        /// </summary>
        public IReadOnlyList<MapLayerSet> LayerSets => _layerSets;

        /// <summary>
        /// Объекты карты.
        /// </summary>
        public IReadOnlyList<MapObject> Objects => _objects;

        /// <summary>
        /// Стили карты.
        /// </summary>
        public IReadOnlyList<MapStyleBase> Styles => _styles;

        /// <summary>
        /// Идентификаторы корневых наборов слоёв.
        /// </summary>
        public IReadOnlyList<string> RootLayerSetIds => _rootLayerSetIds;

        /// <summary>
        /// Идентификатор активного набора слоёв.
        /// </summary>
        public string? ActiveLayerSetId
        {
            get => _activeLayerSetId;
            set
            {
                if (string.Equals(_activeLayerSetId, value, StringComparison.Ordinal))
                    return;
                _activeLayerSetId = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ActiveLayerSet));
            }
        }

        /// <summary>
        /// Активный набор слоёв (резолв по <see cref="ActiveLayerSetId"/>).
        /// </summary>
        public MapLayerSet? ActiveLayerSet =>
            string.IsNullOrEmpty(_activeLayerSetId) ? null : FindLayerSet(_activeLayerSetId);

        /// <summary>
        /// Приостановлен ли авто-резолв Id → ссылки (пакетная загрузка).
        /// </summary>
        public bool IsReferenceResolveSuspended => _resolveSuspendCount > 0;

        /// <summary>
        /// Число полей.
        /// </summary>
        public int FieldCount => _fields.Count;

        /// <summary>
        /// Число слоёв.
        /// </summary>
        public int LayerCount => _layers.Count;

        /// <summary>
        /// Число наборов слоёв.
        /// </summary>
        public int LayerSetCount => _layerSets.Count;

        /// <summary>
        /// Число объектов.
        /// </summary>
        public int ObjectCount => _objects.Count;

        /// <summary>
        /// Число стилей.
        /// </summary>
        public int StyleCount => _styles.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать пустой набор данных карты.
        /// </summary>
        public MapData()
        {
        }
        #endregion

        #region System methods
        /// <summary>
        /// Текстовое представление набора данных.
        /// </summary>
        /// <returns>Строка по <see cref="ToStringFormat"/>.</returns>
        public override string ToString() =>
            string.Format(ToStringFormat, _fields.Count, _layers.Count, _layerSets.Count, _objects.Count, _styles.Count);
        #endregion

        #region Field methods
        /// <summary>
        /// Добавить поле.
        /// </summary>
        /// <param name="field">Поле карты.</param>
        public void AddField(MapField field)
        {
            ArgumentNullException.ThrowIfNull(field);
            if (_fields.Contains(field))
                return;
            if (FindField(field.Id) != null)
                throw new ArgumentException($"Field with id <{field.Id}> already exists.", nameof(field));

            _fields.Add(field);
            field.Data = this;
            RaiseFieldsChanged();
        }

        /// <summary>
        /// Удалить поле.
        /// </summary>
        /// <param name="field">Поле карты.</param>
        /// <returns><c>true</c>, если поле удалено.</returns>
        public bool RemoveField(MapField field)
        {
            ArgumentNullException.ThrowIfNull(field);
            if (!_fields.Remove(field))
                return false;

            if (ReferenceEquals(field.Data, this))
                field.Data = null;

            RaiseFieldsChanged();
            return true;
        }

        /// <summary>
        /// Удалить поле по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор поля.</param>
        /// <returns><c>true</c>, если поле удалено.</returns>
        public bool RemoveField(string id)
        {
            var field = FindField(id);
            return field != null && RemoveField(field);
        }

        /// <summary>
        /// Найти поле по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор поля.</param>
        /// <returns>Поле или <c>null</c>.</returns>
        public MapField? FindField(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            for (var i = 0; i < _fields.Count; i++)
            {
                if (string.Equals(_fields[i].Id, id, StringComparison.Ordinal))
                    return _fields[i];
            }

            return null;
        }

        /// <summary>
        /// Проверить наличие поля.
        /// </summary>
        /// <param name="field">Поле карты.</param>
        /// <returns><c>true</c>, если поле есть в наборе.</returns>
        public bool ContainsField(MapField field)
        {
            ArgumentNullException.ThrowIfNull(field);
            return _fields.Contains(field);
        }

        /// <summary>
        /// Очистить список полей.
        /// </summary>
        public void ClearFields()
        {
            if (_fields.Count == 0)
                return;

            for (var i = 0; i < _fields.Count; i++)
            {
                if (ReferenceEquals(_fields[i].Data, this))
                    _fields[i].Data = null;
            }

            _fields.Clear();
            RaiseFieldsChanged();
        }
        #endregion

        #region Layer methods
        /// <summary>
        /// Добавить слой.
        /// </summary>
        /// <param name="layer">Слой карты.</param>
        public void AddLayer(MapLayer layer)
        {
            ArgumentNullException.ThrowIfNull(layer);
            if (_layers.Contains(layer))
                return;
            if (FindLayer(layer.Id) != null)
                throw new ArgumentException($"Layer with id <{layer.Id}> already exists.", nameof(layer));

            _layers.Add(layer);
            layer.Data = this;
            RaiseLayersChanged();
        }

        /// <summary>
        /// Отсортировать реестр слоёв по <see cref="MapLayerBase.Order"/>.
        /// </summary>
        public void SortLayersByOrder()
        {
            _layers.Sort(static (a, b) => a.Order.CompareTo(b.Order));
            RaiseLayersChanged();
        }

        /// <summary>
        /// Переставить корневые слои: сначала id из <paramref name="orderedIds"/> (в этом порядке),
        /// остальные — в конец с сохранением относительного порядка. Обновляет <see cref="MapLayerBase.Order"/>.
        /// </summary>
        /// <param name="orderedIds">Желаемый порядок id слоёв.</param>
        public void ReorderLayers(IReadOnlyList<string> orderedIds)
        {
            ArgumentNullException.ThrowIfNull(orderedIds);
            if (_layers.Count == 0)
                return;

            var next = new List<MapLayer>(_layers.Count);
            var used = new HashSet<MapLayer>();

            for (var i = 0; i < orderedIds.Count; i++)
            {
                var layer = FindLayer(orderedIds[i]);
                if (layer == null || !used.Add(layer))
                    continue;
                next.Add(layer);
            }

            for (var i = 0; i < _layers.Count; i++)
            {
                if (used.Add(_layers[i]))
                    next.Add(_layers[i]);
            }

            _layers.Clear();
            for (var i = 0; i < next.Count; i++)
            {
                next[i].Order = i * 10;
                _layers.Add(next[i]);
            }

            RaiseLayersChanged();
        }

        /// <summary>
        /// Найти слой или набор слоёв по id.
        /// </summary>
        public MapLayerBase? FindLayerBase(string id)
        {
            MapLayerBase? layer = FindLayer(id);
            return layer ?? FindLayerSet(id);
        }

        /// <summary>
        /// Удалить слой.
        /// </summary>
        /// <param name="layer">Слой карты.</param>
        /// <returns><c>true</c>, если слой удалён.</returns>
        public bool RemoveLayer(MapLayer layer)
        {
            ArgumentNullException.ThrowIfNull(layer);
            if (!_layers.Remove(layer))
                return false;

            if (ReferenceEquals(layer.Data, this))
                layer.Data = null;

            RaiseLayersChanged();
            return true;
        }

        /// <summary>
        /// Удалить слой по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор слоя.</param>
        /// <returns><c>true</c>, если слой удалён.</returns>
        public bool RemoveLayer(string id)
        {
            var layer = FindLayer(id);
            return layer != null && RemoveLayer(layer);
        }

        /// <summary>
        /// Найти слой по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор слоя.</param>
        /// <returns>Слой или <c>null</c>.</returns>
        public MapLayer? FindLayer(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            for (var i = 0; i < _layers.Count; i++)
            {
                if (string.Equals(_layers[i].Id, id, StringComparison.Ordinal))
                    return _layers[i];
            }

            return null;
        }

        /// <summary>
        /// Проверить наличие слоя.
        /// </summary>
        /// <param name="layer">Слой карты.</param>
        /// <returns><c>true</c>, если слой есть в наборе.</returns>
        public bool ContainsLayer(MapLayer layer)
        {
            ArgumentNullException.ThrowIfNull(layer);
            return _layers.Contains(layer);
        }

        /// <summary>
        /// Очистить список слоёв.
        /// </summary>
        public void ClearLayers()
        {
            if (_layers.Count == 0)
                return;

            for (var i = 0; i < _layers.Count; i++)
            {
                if (ReferenceEquals(_layers[i].Data, this))
                    _layers[i].Data = null;
            }

            _layers.Clear();
            RaiseLayersChanged();
        }
        #endregion

        #region LayerSet methods
        /// <summary>
        /// Добавить набор слоёв.
        /// </summary>
        /// <param name="layerSet">Набор слоёв.</param>
        public void AddLayerSet(MapLayerSet layerSet)
        {
            ArgumentNullException.ThrowIfNull(layerSet);
            if (_layerSets.Contains(layerSet))
                return;
            if (FindLayerSet(layerSet.Id) != null)
                throw new ArgumentException($"Layer set with id <{layerSet.Id}> already exists.", nameof(layerSet));

            _layerSets.Add(layerSet);
            layerSet.Data = this;
            RaiseLayerSetsChanged();
        }

        /// <summary>
        /// Переставить наборы слоёв: сначала id из <paramref name="orderedIds"/> (в этом порядке),
        /// остальные — в конец с сохранением относительного порядка. Обновляет <see cref="MapLayerBase.Order"/>
        /// и порядок <see cref="RootLayerSetIds"/> для корневых наборов.
        /// </summary>
        /// <param name="orderedIds">Желаемый порядок id наборов.</param>
        public void ReorderLayerSets(IReadOnlyList<string> orderedIds)
        {
            ArgumentNullException.ThrowIfNull(orderedIds);
            if (_layerSets.Count == 0)
                return;

            var next = new List<MapLayerSet>(_layerSets.Count);
            var used = new HashSet<MapLayerSet>();

            for (var i = 0; i < orderedIds.Count; i++)
            {
                var layerSet = FindLayerSet(orderedIds[i]);
                if (layerSet == null || !used.Add(layerSet))
                    continue;
                next.Add(layerSet);
            }

            for (var i = 0; i < _layerSets.Count; i++)
            {
                if (used.Add(_layerSets[i]))
                    next.Add(_layerSets[i]);
            }

            _layerSets.Clear();
            for (var i = 0; i < next.Count; i++)
            {
                next[i].Order = i * 10;
                _layerSets.Add(next[i]);
            }

            // Порядок RootLayerSetIds — как у корневых наборов после перестановки.
            if (_rootLayerSetIds.Count > 0)
            {
                var rootNext = new List<string>(_rootLayerSetIds.Count);
                var rootUsed = new HashSet<string>(StringComparer.Ordinal);
                for (var i = 0; i < orderedIds.Count; i++)
                {
                    var id = orderedIds[i];
                    if (!_rootLayerSetIds.Contains(id) || !rootUsed.Add(id))
                        continue;
                    rootNext.Add(id);
                }

                for (var i = 0; i < _rootLayerSetIds.Count; i++)
                {
                    var id = _rootLayerSetIds[i];
                    if (rootUsed.Add(id))
                        rootNext.Add(id);
                }

                _rootLayerSetIds.Clear();
                _rootLayerSetIds.AddRange(rootNext);
                OnPropertyChanged(nameof(RootLayerSetIds));
            }

            RaiseLayerSetsChanged();
        }

        /// <summary>
        /// Удалить набор слоёв.
        /// </summary>
        /// <param name="layerSet">Набор слоёв.</param>
        /// <returns><c>true</c>, если набор удалён.</returns>
        public bool RemoveLayerSet(MapLayerSet layerSet)
        {
            ArgumentNullException.ThrowIfNull(layerSet);
            if (!_layerSets.Remove(layerSet))
                return false;

            if (ReferenceEquals(layerSet.Data, this))
                layerSet.Data = null;

            RemoveRootLayerSetId(layerSet.Id);
            if (string.Equals(_activeLayerSetId, layerSet.Id, StringComparison.Ordinal))
                ActiveLayerSetId = null;

            RaiseLayerSetsChanged();
            return true;
        }

        /// <summary>
        /// Удалить набор слоёв по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор набора.</param>
        /// <returns><c>true</c>, если набор удалён.</returns>
        public bool RemoveLayerSet(string id)
        {
            var layerSet = FindLayerSet(id);
            return layerSet != null && RemoveLayerSet(layerSet);
        }

        /// <summary>
        /// Найти набор слоёв по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор набора.</param>
        /// <returns>Набор или <c>null</c>.</returns>
        public MapLayerSet? FindLayerSet(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            for (var i = 0; i < _layerSets.Count; i++)
            {
                if (string.Equals(_layerSets[i].Id, id, StringComparison.Ordinal))
                    return _layerSets[i];
            }

            return null;
        }

        /// <summary>
        /// Проверить наличие набора слоёв.
        /// </summary>
        /// <param name="layerSet">Набор слоёв.</param>
        /// <returns><c>true</c>, если набор есть в данных.</returns>
        public bool ContainsLayerSet(MapLayerSet layerSet)
        {
            ArgumentNullException.ThrowIfNull(layerSet);
            return _layerSets.Contains(layerSet);
        }

        /// <summary>
        /// Очистить список наборов слоёв.
        /// </summary>
        public void ClearLayerSets()
        {
            if (_layerSets.Count == 0)
                return;

            for (var i = 0; i < _layerSets.Count; i++)
            {
                if (ReferenceEquals(_layerSets[i].Data, this))
                    _layerSets[i].Data = null;
            }

            _layerSets.Clear();
            _rootLayerSetIds.Clear();
            ActiveLayerSetId = null;
            RaiseLayerSetsChanged();
            OnPropertyChanged(nameof(RootLayerSetIds));
        }

        /// <summary>
        /// Добавить идентификатор корневого набора слоёв.
        /// </summary>
        /// <param name="layerSetId">Идентификатор набора.</param>
        public void AddRootLayerSetId(string layerSetId)
        {
            if (string.IsNullOrWhiteSpace(layerSetId))
                throw new ArgumentException("Layer set id cannot be null or empty.", nameof(layerSetId));
            if (_rootLayerSetIds.Contains(layerSetId))
                return;

            _rootLayerSetIds.Add(layerSetId);
            OnPropertyChanged(nameof(RootLayerSetIds));
        }

        /// <summary>
        /// Удалить идентификатор корневого набора слоёв.
        /// </summary>
        /// <param name="layerSetId">Идентификатор набора.</param>
        /// <returns><c>true</c>, если id удалён.</returns>
        public bool RemoveRootLayerSetId(string layerSetId)
        {
            if (!_rootLayerSetIds.Remove(layerSetId))
                return false;

            OnPropertyChanged(nameof(RootLayerSetIds));
            return true;
        }

        /// <summary>
        /// Очистить список корневых наборов слоёв.
        /// </summary>
        public void ClearRootLayerSetIds()
        {
            if (_rootLayerSetIds.Count == 0)
                return;

            _rootLayerSetIds.Clear();
            OnPropertyChanged(nameof(RootLayerSetIds));
        }
        #endregion

        #region Object methods
        /// <summary>
        /// Добавить объект.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        public virtual void AddObject(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            if (_objects.Contains(mapObject))
                return;
            if (FindObject(mapObject.Id) != null)
                throw new ArgumentException($"Object with id <{mapObject.Id}> already exists.", nameof(mapObject));

            _objects.Add(mapObject);
            mapObject.Data = this;
            RaiseObjectsChanged();
        }

        /// <summary>
        /// Удалить объект.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        /// <returns><c>true</c>, если объект удалён.</returns>
        public virtual bool RemoveObject(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            if (!_objects.Remove(mapObject))
                return false;

            if (ReferenceEquals(mapObject.Data, this))
                mapObject.Data = null;

            RaiseObjectsChanged();
            return true;
        }

        /// <summary>
        /// Удалить объект по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор объекта.</param>
        /// <returns><c>true</c>, если объект удалён.</returns>
        public bool RemoveObject(Guid id)
        {
            var mapObject = FindObject(id);
            return mapObject != null && RemoveObject(mapObject);
        }

        /// <summary>
        /// Найти объект по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор объекта.</param>
        /// <returns>Объект или <c>null</c>.</returns>
        public MapObject? FindObject(Guid id)
        {
            for (var i = 0; i < _objects.Count; i++)
            {
                if (_objects[i].Id == id)
                    return _objects[i];
            }

            return null;
        }

        /// <summary>
        /// Проверить наличие объекта.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        /// <returns><c>true</c>, если объект есть в наборе.</returns>
        public bool ContainsObject(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            return _objects.Contains(mapObject);
        }

        /// <summary>
        /// Очистить список объектов.
        /// </summary>
        public virtual void ClearObjects()
        {
            if (_objects.Count == 0)
                return;

            for (var i = 0; i < _objects.Count; i++)
            {
                if (ReferenceEquals(_objects[i].Data, this))
                    _objects[i].Data = null;
            }

            _objects.Clear();
            RaiseObjectsChanged();
        }
        #endregion

        #region Style methods
        /// <summary>
        /// Добавить стиль.
        /// </summary>
        /// <param name="style">Стиль карты.</param>
        public void AddStyle(MapStyleBase style)
        {
            ArgumentNullException.ThrowIfNull(style);
            if (_styles.Contains(style))
                return;
            if (FindStyle(style.Id) != null)
                throw new ArgumentException($"Style with id <{style.Id}> already exists.", nameof(style));

            _styles.Add(style);
            RaiseStylesChanged();
        }

        /// <summary>
        /// Удалить стиль.
        /// </summary>
        /// <param name="style">Стиль карты.</param>
        /// <returns><c>true</c>, если стиль удалён.</returns>
        public bool RemoveStyle(MapStyleBase style)
        {
            ArgumentNullException.ThrowIfNull(style);
            if (!_styles.Remove(style))
                return false;

            RaiseStylesChanged();
            return true;
        }

        /// <summary>
        /// Удалить стиль по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор стиля.</param>
        /// <returns><c>true</c>, если стиль удалён.</returns>
        public bool RemoveStyle(string id)
        {
            var style = FindStyle(id);
            return style != null && RemoveStyle(style);
        }

        /// <summary>
        /// Найти стиль по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор стиля.</param>
        /// <returns>Стиль или <c>null</c>.</returns>
        public MapStyleBase? FindStyle(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            for (var i = 0; i < _styles.Count; i++)
            {
                if (string.Equals(_styles[i].Id, id, StringComparison.Ordinal))
                    return _styles[i];
            }

            return null;
        }

        /// <summary>
        /// Проверить наличие стиля.
        /// </summary>
        /// <param name="style">Стиль карты.</param>
        /// <returns><c>true</c>, если стиль есть в наборе.</returns>
        public bool ContainsStyle(MapStyleBase style)
        {
            ArgumentNullException.ThrowIfNull(style);
            return _styles.Contains(style);
        }

        /// <summary>
        /// Очистить список стилей.
        /// </summary>
        public void ClearStyles()
        {
            if (_styles.Count == 0)
                return;

            _styles.Clear();
            RaiseStylesChanged();
        }

        /// <summary>
        /// Зарегистрировать стиль, если его ещё нет (по <see cref="MapStyleBase.Id"/>).
        /// </summary>
        /// <param name="style">Стиль карты.</param>
        /// <returns>Уже существующий или только что добавленный стиль.</returns>
        public MapStyleBase EnsureStyle(MapStyleBase style)
        {
            ArgumentNullException.ThrowIfNull(style);
            var existing = FindStyle(style.Id);
            if (existing != null)
                return existing;

            AddStyle(style);
            return style;
        }

        /// <summary>
        /// Назначить стиль всем объектам карты.
        /// </summary>
        /// <param name="style">Стиль карты.</param>
        /// <returns>Число обновлённых объектов.</returns>
        public virtual int ApplyStyle(MapStyleBase style)
        {
            ArgumentNullException.ThrowIfNull(style);
            var resolved = EnsureStyle(style);
            var count = 0;
            for (var i = 0; i < _objects.Count; i++)
            {
                _objects[i].Style = resolved;
                count++;
            }
            return count;
        }

        /// <summary>
        /// Назначить стиль по идентификатору всем объектам карты.
        /// </summary>
        /// <param name="styleId">Идентификатор стиля; <c>null</c>/<c>""</c> сбрасывает стиль.</param>
        /// <returns>Число обновлённых объектов.</returns>
        public virtual int ApplyStyle(string? styleId)
        {
            var count = 0;
            for (var i = 0; i < _objects.Count; i++)
            {
                _objects[i].StyleId = styleId;
                count++;
            }
            return count;
        }

        /// <summary>
        /// Назначить стиль всем объектам указанного слоя.
        /// </summary>
        /// <param name="layerId">Идентификатор слоя.</param>
        /// <param name="style">Стиль карты.</param>
        /// <returns>Число обновлённых объектов; 0, если слой не найден.</returns>
        public int ApplyStyleToLayer(string layerId, MapStyleBase style)
        {
            var layer = FindLayer(layerId);
            return layer?.ApplyStyle(style) ?? 0;
        }

        /// <summary>
        /// Назначить стиль по идентификатору всем объектам указанного слоя.
        /// </summary>
        /// <param name="layerId">Идентификатор слоя.</param>
        /// <param name="styleId">Идентификатор стиля.</param>
        /// <returns>Число обновлённых объектов; 0, если слой не найден.</returns>
        public int ApplyStyleToLayer(string layerId, string? styleId)
        {
            var layer = FindLayer(layerId);
            return layer?.ApplyStyle(styleId) ?? 0;
        }

        /// <summary>
        /// Назначить стиль всем объектам указанного набора слоёв (рекурсивно).
        /// </summary>
        /// <param name="layerSetId">Идентификатор набора слоёв.</param>
        /// <param name="style">Стиль карты.</param>
        /// <returns>Число обновлённых объектов; 0, если набор не найден.</returns>
        public int ApplyStyleToLayerSet(string layerSetId, MapStyleBase style)
        {
            var layerSet = FindLayerSet(layerSetId);
            return layerSet?.ApplyStyle(style) ?? 0;
        }

        /// <summary>
        /// Назначить стиль по идентификатору всем объектам указанного набора слоёв (рекурсивно).
        /// </summary>
        /// <param name="layerSetId">Идентификатор набора слоёв.</param>
        /// <param name="styleId">Идентификатор стиля.</param>
        /// <returns>Число обновлённых объектов; 0, если набор не найден.</returns>
        public int ApplyStyleToLayerSet(string layerSetId, string? styleId)
        {
            var layerSet = FindLayerSet(layerSetId);
            return layerSet?.ApplyStyle(styleId) ?? 0;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Очистить все коллекции данных карты.
        /// </summary>
        public void Clear()
        {
            ClearFields();
            ClearLayers();
            ClearLayerSets();
            ClearObjects();
            ClearStyles();
        }

        /// <summary>
        /// Приостановить авто-резолв ссылок при назначении <c>Data</c>.
        /// </summary>
        public void SuspendReferenceResolve() =>
            _resolveSuspendCount++;

        /// <summary>
        /// Возобновить авто-резолв ссылок.
        /// </summary>
        public void ResumeReferenceResolve()
        {
            if (_resolveSuspendCount > 0)
                _resolveSuspendCount--;
        }

        /// <summary>
        /// Перерезолвить все Id-ссылки объектов и узлов слоёв через реестры.
        /// </summary>
        public void ResolveAllReferences()
        {
            for (var i = 0; i < _layers.Count; i++)
                _layers[i].ResolveReferences();

            for (var i = 0; i < _layerSets.Count; i++)
                _layerSets[i].ResolveReferences();

            for (var i = 0; i < _objects.Count; i++)
                _objects[i].ResolveReferences();
        }
        #endregion

        #region ILotusViewModelBuilder methods
        /// <summary>
        /// Дочерние узлы дерева: поля, корневые группы слоёв (<see cref="MapLayerSet.ParentSet"/> == null),
        /// затем слои без родителя (не дублируем слои, уже входящие в группу).
        /// </summary>
        public virtual int GetCountChildrenNode() =>
            _fields.Count + CountRootLayerSets() + CountOrphanLayers();

        /// <summary>
        /// Дочерний узел по индексу.
        /// </summary>
        /// <param name="index">Индекс узла.</param>
        public virtual object GetChildrenNode(int index)
        {
            var rootSetCount = CountRootLayerSets();
            var orphanCount = CountOrphanLayers();
            if (index < 0 || index >= _fields.Count + rootSetCount + orphanCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (index < _fields.Count)
                return _fields[index];

            index -= _fields.Count;
            if (index < rootSetCount)
                return GetRootLayerSetAt(index);

            return GetOrphanLayerAt(index - rootSetCount);
        }

        /// <summary>
        /// Число корневых наборов слоёв.
        /// </summary>
        private int CountRootLayerSets()
        {
            var count = 0;
            for (var i = 0; i < _layerSets.Count; i++)
            {
                if (_layerSets[i].ParentSet == null)
                    count++;
            }
            return count;
        }

        /// <summary>
        /// Число слоёв без родительского набора.
        /// </summary>
        private int CountOrphanLayers()
        {
            var count = 0;
            for (var i = 0; i < _layers.Count; i++)
            {
                if (_layers[i].ParentSet == null)
                    count++;
            }
            return count;
        }

        /// <summary>
        /// Корневой набор слоёв по порядковому индексу среди корневых.
        /// </summary>
        private MapLayerSet GetRootLayerSetAt(int index)
        {
            var seen = 0;
            for (var i = 0; i < _layerSets.Count; i++)
            {
                if (_layerSets[i].ParentSet != null)
                    continue;
                if (seen == index)
                    return _layerSets[i];
                seen++;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }

        /// <summary>
        /// Слой без родителя по порядковому индексу среди сирот.
        /// </summary>
        private MapLayer GetOrphanLayerAt(int index)
        {
            var seen = 0;
            for (var i = 0; i < _layers.Count; i++)
            {
                if (_layers[i].ParentSet != null)
                    continue;
                if (seen == index)
                    return _layers[i];
                seen++;
            }

            throw new ArgumentOutOfRangeException(nameof(index));
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Оповещение об изменении списка полей.
        /// </summary>
        private void RaiseFieldsChanged()
        {
            OnPropertyChanged(nameof(Fields));
            OnPropertyChanged(nameof(FieldCount));
        }

        /// <summary>
        /// Оповещение об изменении списка слоёв.
        /// </summary>
        private void RaiseLayersChanged()
        {
            OnPropertyChanged(nameof(Layers));
            OnPropertyChanged(nameof(LayerCount));
        }

        /// <summary>
        /// Оповещение об изменении списка наборов слоёв.
        /// </summary>
        private void RaiseLayerSetsChanged()
        {
            OnPropertyChanged(nameof(LayerSets));
            OnPropertyChanged(nameof(LayerSetCount));
        }

        /// <summary>
        /// Оповещение об изменении списка объектов.
        /// </summary>
        private void RaiseObjectsChanged()
        {
            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
        }

        /// <summary>
        /// Оповещение об изменении списка стилей.
        /// </summary>
        private void RaiseStylesChanged()
        {
            OnPropertyChanged(nameof(Styles));
            OnPropertyChanged(nameof(StyleCount));
        }
        #endregion
    }
}
