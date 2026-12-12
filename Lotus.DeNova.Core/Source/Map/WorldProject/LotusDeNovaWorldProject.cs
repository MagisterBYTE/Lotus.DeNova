using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Проект карты мира: <see cref="WorldMap"/>, наборы слоёв и дерево обозревателя.
    /// </summary>
    public class WorldProject : PropertyChangedBase
    {
        #region Fields
        /// <summary>
        /// Имя проекта.
        /// </summary>
        private string? _name;

        /// <summary>
        /// Путь к файлу проекта.
        /// </summary>
        private string? _filePath;

        /// <summary>
        /// Карта мира.
        /// </summary>
        private WorldMap _map;

        /// <summary>
        /// Наборы слоёв.
        /// </summary>
        private readonly List<LayerPreset> _layerPresets = new();

        /// <summary>
        /// Id активного набора слоёв.
        /// </summary>
        private string? _activeLayerPresetId;

        /// <summary>
        /// Дерево обозревателя.
        /// </summary>
        private WorldMapTreeCollection? _tree;

        /// <summary>
        /// Колбэк перерисовки карты.
        /// </summary>
        private Action? _onInvalidate;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать проект с заданной картой.
        /// </summary>
        protected WorldProject(WorldMap map, string? name = null)
        {
            ArgumentNullException.ThrowIfNull(map);
            _map = map;
            _name = name ?? map.Name;
        }
        #endregion

        #region Properties
        /// <summary>
        /// Имя проекта.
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
        /// Путь к файлу (после Save/Load).
        /// </summary>
        public string? FilePath
        {
            get => _filePath;
            set
            {
                if (_filePath == value)
                    return;
                _filePath = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Карта мира.
        /// </summary>
        public WorldMap Map
        {
            get => _map;
            private set
            {
                if (ReferenceEquals(_map, value))
                    return;
                _map = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Наборы слоёв.
        /// </summary>
        public IReadOnlyList<LayerPreset> LayerPresets => _layerPresets;

        /// <summary>
        /// Число наборов слоёв.
        /// </summary>
        public int LayerPresetCount => _layerPresets.Count;

        /// <summary>
        /// Id активного набора слоёв.
        /// </summary>
        public string? ActiveLayerPresetId
        {
            get => _activeLayerPresetId;
            set
            {
                if (string.Equals(_activeLayerPresetId, value, StringComparison.Ordinal))
                    return;
                _activeLayerPresetId = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ActiveLayerPreset));
            }
        }

        /// <summary>
        /// Активный набор слоёв.
        /// </summary>
        public LayerPreset? ActiveLayerPreset =>
            string.IsNullOrEmpty(_activeLayerPresetId) ? null : FindLayerPreset(_activeLayerPresetId);

        /// <summary>
        /// Дерево обозревателя (после <see cref="RebuildTree"/>).
        /// </summary>
        public WorldMapTreeCollection? Tree
        {
            get => _tree;
            private set
            {
                if (ReferenceEquals(_tree, value))
                    return;
                _tree = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Колбэк перерисовки карты (прокидывается в дерево).
        /// </summary>
        public Action? OnInvalidate
        {
            get => _onInvalidate;
            set
            {
                _onInvalidate = value;
                if (_tree != null)
                    _tree.OnInvalidate = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Factory methods
        /// <summary>
        /// Создать проект вокруг уже собранной карты (например после FMG-импорта).
        /// </summary>
        public static WorldProject Create(WorldMap map, string? name = null, bool rebuildTree = true)
        {
            var project = new WorldProject(map, name);
            if (rebuildTree)
                project.RebuildTree();
            return project;
        }

        /// <summary>
        /// Создать пустой проект с новой картой мира.
        /// </summary>
        public static WorldProject CreateEmpty(string? name = null, bool rebuildTree = true) =>
            Create(new WorldMap { Name = name }, name, rebuildTree);

        /// <summary>
        /// Загрузить проект из файла.
        /// </summary>
        public static WorldProject Load(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            using var stream = File.OpenRead(path);
            var project = Load(stream);
            project.FilePath = path;
            return project;
        }

        /// <summary>
        /// Загрузить проект из потока.
        /// </summary>
        public static WorldProject Load(Stream stream)
        {
            var project = XWorldProjectJson.Deserialize(stream);
            if (!string.IsNullOrEmpty(project.ActiveLayerPresetId) &&
                project.FindLayerPreset(project.ActiveLayerPresetId) != null)
            {
                project.ApplyLayerPreset(project.ActiveLayerPresetId, rebuildTree: true);
            }
            else
            {
                project.RebuildTree();
            }

            return project;
        }
        #endregion

        #region Save methods
        /// <summary>
        /// Сохранить проект в файл.
        /// </summary>
        public void Save(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);
            using var stream = File.Create(path);
            Save(stream);
            FilePath = path;
        }

        /// <summary>
        /// Сохранить проект в поток.
        /// </summary>
        public void Save(Stream stream) => XWorldProjectJson.Serialize(this, stream);
        #endregion

        #region Tree methods
        /// <summary>
        /// Пересобрать дерево обозревателя по текущей <see cref="Map"/>.
        /// </summary>
        public void RebuildTree()
        {
            Tree = CreateTreeCollection(Map);
            Tree.OnInvalidate = OnInvalidate;
        }

        /// <summary>
        /// Создать коллекцию дерева. WPF может подставить наследника через свой WorldProject.
        /// </summary>
        protected virtual WorldMapTreeCollection CreateTreeCollection(WorldMap map) =>
            new WorldMapTreeCollection(map, OnInvalidate);
        #endregion

        #region LayerPreset methods
        /// <summary>
        /// Добавить набор слоёв.
        /// </summary>
        public void AddLayerPreset(LayerPreset preset)
        {
            ArgumentNullException.ThrowIfNull(preset);
            var existing = FindLayerPreset(preset.Id);
            if (existing != null)
            {
                var index = _layerPresets.IndexOf(existing);
                _layerPresets[index] = preset;
            }
            else
            {
                _layerPresets.Add(preset);
            }

            OnPropertyChanged(nameof(LayerPresets));
            OnPropertyChanged(nameof(LayerPresetCount));
        }

        /// <summary>
        /// Удалить набор слоёв.
        /// </summary>
        public bool RemoveLayerPreset(LayerPreset preset)
        {
            ArgumentNullException.ThrowIfNull(preset);
            if (!_layerPresets.Remove(preset))
                return false;

            if (string.Equals(_activeLayerPresetId, preset.Id, StringComparison.Ordinal))
                ActiveLayerPresetId = null;

            OnPropertyChanged(nameof(LayerPresets));
            OnPropertyChanged(nameof(LayerPresetCount));
            return true;
        }

        /// <summary>
        /// Найти набор слоёв по id.
        /// </summary>
        public LayerPreset? FindLayerPreset(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;

            for (var i = 0; i < _layerPresets.Count; i++)
            {
                if (string.Equals(_layerPresets[i].Id, id, StringComparison.Ordinal))
                    return _layerPresets[i];
            }

            return null;
        }

        /// <summary>
        /// Снять снимок порядка и видимости слоёв из текущего дерева и сохранить как набор.
        /// </summary>
        /// <param name="id">Id набора.</param>
        /// <param name="name">Имя набора.</param>
        /// <returns>Созданный или заменённый набор.</returns>
        public LayerPreset CaptureLayerPreset(string id, string? name = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            if (Tree == null || Tree.Count == 0)
                throw new InvalidOperationException("Tree is empty. Call RebuildTree first.");

            var entries = new List<LayerPresetEntry>();
            var root = Tree[0];
            if (root != null)
            {
                for (var i = 0; i < root.Count; i++)
                {
                    var node = root[i];
                    if (node?.Model is MapLayerBase layer)
                        entries.Add(new LayerPresetEntry(layer.Id, layer.Visible));
                }
            }

            var preset = new LayerPreset(id, name ?? id, entries);
            AddLayerPreset(preset);
            return preset;
        }

        /// <summary>
        /// Применить набор слоёв: видимость, порядок корневых слоёв, пересборка дерева.
        /// </summary>
        public void ApplyLayerPreset(string id, bool rebuildTree = true)
        {
            var preset = FindLayerPreset(id)
                ?? throw new ArgumentException($"Layer preset <{id}> not found.", nameof(id));
            ApplyLayerPreset(preset, rebuildTree);
        }

        /// <summary>
        /// Применить набор слоёв.
        /// </summary>
        public void ApplyLayerPreset(LayerPreset preset, bool rebuildTree = true)
        {
            ArgumentNullException.ThrowIfNull(preset);
            var data = Map.Data;
            if (data == null)
            {
                ActiveLayerPresetId = preset.Id;
                if (rebuildTree)
                    RebuildTree();
                return;
            }

            var orderedLayerIds = new List<string>();
            var mentioned = new HashSet<string>(StringComparer.Ordinal);

            for (var i = 0; i < preset.Entries.Count; i++)
            {
                var entry = preset.Entries[i];
                mentioned.Add(entry.LayerId);

                var layerBase = data.FindLayerBase(entry.LayerId);
                if (layerBase != null)
                    layerBase.Visible = entry.Visible;

                if (data.FindLayer(entry.LayerId) != null)
                    orderedLayerIds.Add(entry.LayerId);
            }

            for (var i = 0; i < data.Layers.Count; i++)
            {
                var layer = data.Layers[i];
                if (mentioned.Contains(layer.Id))
                    continue;
                layer.Visible = false;
            }

            for (var i = 0; i < data.LayerSets.Count; i++)
            {
                var set = data.LayerSets[i];
                if (mentioned.Contains(set.Id))
                    continue;
                set.Visible = false;
            }

            data.ReorderLayers(orderedLayerIds);
            ActiveLayerPresetId = preset.Id;

            if (rebuildTree)
                RebuildTree();

            OnInvalidate?.Invoke();
        }
        #endregion

        #region Internal load helpers
        /// <summary>
        /// Восстановить список пресетов при загрузке (без Apply).
        /// </summary>
        internal void SetLayerPresetsFromLoad(IEnumerable<LayerPreset> presets, string? activeId)
        {
            _layerPresets.Clear();
            if (presets != null)
                _layerPresets.AddRange(presets);
            _activeLayerPresetId = activeId;
            OnPropertyChanged(nameof(LayerPresets));
            OnPropertyChanged(nameof(LayerPresetCount));
            OnPropertyChanged(nameof(ActiveLayerPresetId));
            OnPropertyChanged(nameof(ActiveLayerPreset));
        }
        #endregion
    }
}
