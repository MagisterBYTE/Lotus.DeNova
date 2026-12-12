using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Набор слоёв: упорядоченный список слоёв и/или групп слоёв
    /// с параметрами видимости (что видно в обозревателе и на карте).
    /// </summary>
    /// <remarks>
    /// Пример: набор «Политическая карта» — государства видны, биомы скрыты;
    /// набор «Биомы» — наоборот. Порядок в <see cref="Entries"/> =
    /// порядок отображения (снизу вверх).
    /// </remarks>
    public class LayerPreset : PropertyChangedBase, ILotusIdentifierId<string>
    {
        #region Const
        /// <summary>
        /// Шаблон текстового представления.
        /// </summary>
        private const string ToStringFormat = "{0} [{1}]";
        #endregion

        #region Fields
        /// <summary>
        /// Идентификатор набора.
        /// </summary>
        private string _id;

        /// <summary>
        /// Отображаемое имя набора.
        /// </summary>
        private string? _name;

        /// <summary>
        /// Записи слоёв/групп (порядок = отображение снизу вверх).
        /// </summary>
        private readonly List<LayerPresetEntry> _entries = new();
        #endregion

        #region Constructors
        /// <summary>
        /// Создать набор слоёв.
        /// </summary>
        /// <param name="id">Идентификатор.</param>
        /// <param name="name">Имя (например «Политическая карта»).</param>
        /// <param name="entries">Начальные записи; можно не задавать и набрать вручную.</param>
        public LayerPreset(
            string id,
            string? name = null,
            IEnumerable<LayerPresetEntry>? entries = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            _id = id;
            _name = name;

            if (entries != null)
                _entries.AddRange(entries);
        }
        #endregion

        #region Properties
        /// <summary>
        /// Идентификатор набора.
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
        /// Отображаемое имя набора.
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
        /// Записи слоёв и групп слоёв.
        /// Порядок списка = порядок отображения (снизу вверх).
        /// </summary>
        public IReadOnlyList<LayerPresetEntry> Entries => _entries;

        /// <summary>
        /// Число записей.
        /// </summary>
        public int EntryCount => _entries.Count;
        #endregion

        #region System methods
        /// <inheritdoc />
        public override string ToString() =>
            string.Format(ToStringFormat, _name ?? _id, _entries.Count);
        #endregion

        #region Entry methods
        /// <summary>
        /// Добавить слой/группу в конец списка (верх отображения).
        /// </summary>
        public void AddEntry(LayerPresetEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (_entries.Contains(entry))
                return;

            _entries.Add(entry);
            OnPropertyChanged(nameof(Entries));
            OnPropertyChanged(nameof(EntryCount));
        }

        /// <summary>
        /// Добавить слой/группу по id.
        /// </summary>
        public LayerPresetEntry AddEntry(string layerOrGroupId, bool visible = true)
        {
            var entry = new LayerPresetEntry(layerOrGroupId, visible);
            AddEntry(entry);
            return entry;
        }

        /// <summary>
        /// Вставить запись по индексу.
        /// </summary>
        public void InsertEntry(int index, LayerPresetEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);
            _entries.Insert(index, entry);
            OnPropertyChanged(nameof(Entries));
            OnPropertyChanged(nameof(EntryCount));
        }

        /// <summary>
        /// Удалить запись.
        /// </summary>
        public bool RemoveEntry(LayerPresetEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (!_entries.Remove(entry))
                return false;

            OnPropertyChanged(nameof(Entries));
            OnPropertyChanged(nameof(EntryCount));
            return true;
        }

        /// <summary>
        /// Очистить все записи.
        /// </summary>
        public void ClearEntries()
        {
            if (_entries.Count == 0)
                return;

            _entries.Clear();
            OnPropertyChanged(nameof(Entries));
            OnPropertyChanged(nameof(EntryCount));
        }

        /// <summary>
        /// Найти запись по id слоя или группы.
        /// </summary>
        public LayerPresetEntry? FindEntry(string layerOrGroupId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(layerOrGroupId);
            for (var i = 0; i < _entries.Count; i++)
            {
                if (string.Equals(_entries[i].LayerId, layerOrGroupId, StringComparison.Ordinal))
                    return _entries[i];
            }

            return null;
        }
        #endregion
    }
}
