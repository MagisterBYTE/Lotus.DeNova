using System.ComponentModel;

using Lotus.Core;
using Lotus.Core.Inspector;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Набор слоёв: совокупность слоёв и/или вложенных наборов для организации видимости.
    /// </summary>
    public class MapLayerSet : MapLayerBase, ILotusViewModelBuilder
    {
        #region Fields
        /// <summary>
        /// Дочерние узлы (слои и наборы).
        /// </summary>
        private readonly List<MapLayerBase> _items = new();
        #endregion

        #region Properties
        /// <summary>
        /// Дочерние узлы набора (порядок отображения).
        /// </summary>
        [Browsable(false)]
        public IReadOnlyList<MapLayerBase> Items => _items;

        /// <summary>
        /// Число дочерних узлов.
        /// </summary>
        [Browsable(false)]
        public int ItemCount => _items.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать набор слоёв.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        public MapLayerSet(string id)
            : base(id)
        {
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Проверить, встречается ли <paramref name="node"/> в поддереве начиная с <paramref name="root"/>.
        /// </summary>
        private static bool ContainsInSubtree(MapLayerBase root, MapLayerBase node)
        {
            if (ReferenceEquals(root, node))
                return true;

            if (root is not MapLayerSet set)
                return false;

            for (var i = 0; i < set._items.Count; i++)
            {
                if (ContainsInSubtree(set._items[i], node))
                    return true;
            }

            return false;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавить слой или вложенный набор.
        /// </summary>
        /// <param name="item">Слой или набор слоёв.</param>
        public void Add(MapLayerBase item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (_items.Contains(item))
            {
                item.SetParentSetInternal(this);
                return;
            }

            if (ReferenceEquals(item, this) || ContainsInSubtree(item, this))
                throw new ArgumentException("Cannot add a layer set that would create a cycle.", nameof(item));

            var oldParent = item.ParentSet;
            if (oldParent != null && !ReferenceEquals(oldParent, this))
                oldParent.Detach(item);

            item.Order = _items.Count * 10;
            _items.Add(item);
            item.SetParentSetInternal(this);
            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(ItemCount));
        }

        /// <summary>
        /// Вставить слой или вложенный набор по индексу.
        /// </summary>
        /// <param name="index">Индекс вставки.</param>
        /// <param name="item">Слой или набор слоёв.</param>
        public void Insert(int index, MapLayerBase item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (_items.Contains(item))
            {
                item.SetParentSetInternal(this);
                return;
            }

            if (ReferenceEquals(item, this) || ContainsInSubtree(item, this))
                throw new ArgumentException("Cannot add a layer set that would create a cycle.", nameof(item));

            var oldParent = item.ParentSet;
            if (oldParent != null && !ReferenceEquals(oldParent, this))
                oldParent.Detach(item);

            if (index < 0)
                index = 0;
            if (index > _items.Count)
                index = _items.Count;

            _items.Insert(index, item);
            item.SetParentSetInternal(this);
            for (var i = 0; i < _items.Count; i++)
                _items[i].Order = i * 10;

            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(ItemCount));
        }

        /// <summary>
        /// Переставить дочерний узел внутри набора.
        /// </summary>
        /// <param name="oldIndex">Текущий индекс.</param>
        /// <param name="newIndex">Новый индекс (после удаления на старом месте).</param>
        public void Move(int oldIndex, int newIndex)
        {
            if (oldIndex < 0 || oldIndex >= _items.Count)
                return;
            if (newIndex < 0)
                newIndex = 0;
            if (newIndex >= _items.Count)
                newIndex = _items.Count - 1;
            if (oldIndex == newIndex)
                return;

            var item = _items[oldIndex];
            _items.RemoveAt(oldIndex);
            _items.Insert(newIndex, item);
            for (var i = 0; i < _items.Count; i++)
                _items[i].Order = i * 10;

            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(ItemCount));
        }

        /// <summary>
        /// Удалить дочерний узел.
        /// </summary>
        /// <param name="item">Слой или набор слоёв.</param>
        /// <returns><c>true</c>, если узел был удалён.</returns>
        public bool Remove(MapLayerBase item)
        {
            ArgumentNullException.ThrowIfNull(item);
            if (!_items.Remove(item))
                return false;

            if (ReferenceEquals(item.ParentSet, this))
                item.SetParentSetInternal(null);

            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(ItemCount));
            return true;
        }

        /// <summary>
        /// Убрать узел из списка без сброса родителя у других связей (для переноса).
        /// </summary>
        /// <param name="item">Слой или набор.</param>
        /// <returns><c>true</c>, если узел был в списке.</returns>
        internal bool Detach(MapLayerBase item)
        {
            if (!_items.Remove(item))
                return false;

            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(ItemCount));
            return true;
        }

        /// <summary>
        /// Очистить набор.
        /// </summary>
        public void Clear()
        {
            if (_items.Count == 0)
                return;

            for (var i = 0; i < _items.Count; i++)
            {
                if (ReferenceEquals(_items[i].ParentSet, this))
                    _items[i].SetParentSetInternal(null);
            }

            _items.Clear();
            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(ItemCount));
        }

        /// <summary>
        /// Проверить наличие дочернего узла (только прямые дети).
        /// </summary>
        /// <param name="item">Слой или набор слоёв.</param>
        /// <returns><c>true</c>, если узел в наборе.</returns>
        public bool Contains(MapLayerBase item)
        {
            ArgumentNullException.ThrowIfNull(item);
            return _items.Contains(item);
        }

        /// <summary>
        /// Назначить стиль всем объектам во всех слоях набора (рекурсивно).
        /// </summary>
        /// <param name="style">Стиль карты.</param>
        /// <returns>Число обновлённых объектов.</returns>
        public int ApplyStyle(MapStyleBase style)
        {
            ArgumentNullException.ThrowIfNull(style);
            var count = 0;
            for (var i = 0; i < _items.Count; i++)
            {
                count += _items[i] switch
                {
                    MapLayer layer => layer.ApplyStyle(style),
                    MapLayerSet set => set.ApplyStyle(style),
                    _ => 0
                };
            }
            return count;
        }

        /// <summary>
        /// Назначить стиль по идентификатору всем объектам во всех слоях набора (рекурсивно).
        /// </summary>
        /// <param name="styleId">Идентификатор стиля; <c>null</c>/<c>""</c> сбрасывает стиль.</param>
        /// <returns>Число обновлённых объектов.</returns>
        public int ApplyStyle(string? styleId)
        {
            var count = 0;
            for (var i = 0; i < _items.Count; i++)
            {
                count += _items[i] switch
                {
                    MapLayer layer => layer.ApplyStyle(styleId),
                    MapLayerSet set => set.ApplyStyle(styleId),
                    _ => 0
                };
            }
            return count;
        }
        #endregion

        #region ILotusViewModelBuilder methods
        /// <summary>
        /// Число дочерних узлов для дерева.
        /// </summary>
        public int GetCountChildrenNode() => _items.Count;

        /// <summary>
        /// Дочерний узел по индексу (как в <see cref="Items"/>).
        /// </summary>
        public object GetChildrenNode(int index) => _items[index];
        #endregion

        #region ILotusSupportEditInspector
        /// <inheritdoc />
        public override string InspectorTypeName => "Группа слоёв";

        /// <inheritdoc />
        public override CPropertyDesc[] GetPropertiesDesc()
        {
            var list = new List<CPropertyDesc>(base.GetPropertiesDesc())
            {
                CPropertyDesc.OverrideHide<MapLayerSet>(nameof(ItemCount)),
                CPropertyDesc.OverrideHide<MapLayerSet>(nameof(Items))
            };
            return list.ToArray();
        }
        #endregion
    }
}
