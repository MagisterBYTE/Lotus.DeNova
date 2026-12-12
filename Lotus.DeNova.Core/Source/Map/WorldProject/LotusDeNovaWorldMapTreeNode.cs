using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Узел обозревателя карты мира: видимость, тип сущности, имя, цвет.
    /// Платформо-независимая база; WPF-обёртка задаёт иконки как <see cref="object"/>.
    /// </summary>
    public class WorldMapTreeNode : ViewModelHierarchy<object>
    {
        #region Fields
        /// <summary>
        /// Подавление записи Visible обратно в модель при синхронизации.
        /// </summary>
        private bool _syncing;

        /// <summary>
        /// Видимость узла.
        /// </summary>
        private bool _isVisible = true;

        /// <summary>
        /// Иконка «видимость вкл» (платформенный ресурс).
        /// </summary>
        private object? _iconVisibleOn;

        /// <summary>
        /// Иконка «видимость выкл» (платформенный ресурс).
        /// </summary>
        private object? _iconVisibleOff;
        #endregion

        #region Properties
        /// <summary>
        /// Показывать ли управление видимостью.
        /// </summary>
        public bool SupportsVisibility =>
            Model is MapLayerBase or MapObject or MapField;

        /// <summary>
        /// Иконка типа сущности (платформенный объект, например ImageSource).
        /// </summary>
        public object? EntityIcon { get; protected set; }

        /// <summary>
        /// Иконка видимости (вкл/выкл).
        /// </summary>
        public object? VisibilityIcon =>
            _isVisible ? _iconVisibleOn : _iconVisibleOff;

        /// <summary>
        /// Цвет объекта (заливка или обводка); <c>null</c>, если цвета нет.
        /// </summary>
        public TColor? Color { get; protected set; }

        /// <summary>
        /// Показывать ли цветовой индикатор.
        /// </summary>
        public bool HasColorSwatch => Color.HasValue;

        /// <summary>
        /// Видимость узла (слой / объект / поле).
        /// </summary>
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                if (_isVisible == value)
                    return;

                _isVisible = value;
                NotifyPropertyChanged(nameof(IsVisible));
                NotifyPropertyChanged(nameof(VisibilityIcon));

                if (_syncing)
                    return;

                ApplyVisibleToModel(value);
                (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать узел дерева.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        /// <param name="parent">Родительский узел.</param>
        /// <param name="name">Отображаемое имя.</param>
        public WorldMapTreeNode(object model, ILotusViewModelHierarchy? parent, string name)
            : base(model, parent, name)
        {
            IsNotify = true;
            EntityIcon = ResolveEntityIcon(model);
            Color = ResolveColor(model);
            SyncVisibleFromModel();
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Переключить видимость.
        /// </summary>
        public void ToggleVisibility()
        {
            if (!SupportsVisibility)
                return;
            IsVisible = !IsVisible;
        }

        /// <inheritdoc />
        public override bool IsSupportViewModel(ILotusViewModelHierarchy viewModel)
        {
            if (viewModel is not WorldMapTreeNode source || ReferenceEquals(source, this))
                return false;
            if (!ReferenceEquals(source.IParent, IParent) || IParent == null)
                return false;

            return CanReorderModels(source.Model, Model);
        }

        /// <inheritdoc />
        public override bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel)
        {
            if (viewModel is not WorldMapTreeNode source || ReferenceEquals(source, this))
                return false;
            if (Model is not MapLayerSet targetSet)
                return false;

            return source.Model switch
            {
                MapLayer => true,
                MapLayerSet sourceSet => !IsLayerSetInSubtree(sourceSet, targetSet),
                _ => false
            };
        }

        /// <summary>
        /// Прочитать Visible из модели.
        /// </summary>
        public void SyncVisibleFromModel()
        {
            _syncing = true;
            try
            {
                _isVisible = Model switch
                {
                    MapLayerBase layer => layer.Visible,
                    MapObject obj => obj.Visible,
                    MapField field => field.Visible,
                    _ => true
                };
                NotifyPropertyChanged(nameof(IsVisible));
                NotifyPropertyChanged(nameof(VisibilityIcon));
                NotifyPropertyChanged(nameof(SupportsVisibility));
            }
            finally
            {
                _syncing = false;
            }
        }

        /// <summary>
        /// Задать иконки видимости (вызывается WPF-обёрткой).
        /// </summary>
        /// <param name="visibleOn">Иконка «вкл».</param>
        /// <param name="visibleOff">Иконка «выкл».</param>
        public void SetVisibilityIcons(object? visibleOn, object? visibleOff)
        {
            _iconVisibleOn = visibleOn;
            _iconVisibleOff = visibleOff;
            NotifyPropertyChanged(nameof(VisibilityIcon));
        }

        /// <summary>
        /// Переместить слой относительно цели: соседний reorder или вложение в <see cref="MapLayerSet"/>.
        /// </summary>
        /// <param name="source">Перемещаемый слой.</param>
        /// <param name="target">Целевая модель (слой или группа слоёв).</param>
        /// <param name="position">Before/After — соседи; Into — внутрь группы.</param>
        /// <returns><c>true</c>, если порядок/родитель изменены.</returns>
        public bool MoveLayer(MapLayer source, object target, TWorldMapTreeDropPosition position)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            if (!ReferenceEquals(Model, source))
                return false;

            if (position == TWorldMapTreeDropPosition.Into)
                return MoveLayerInto(source, target);

            if (target is not MapLayerBase)
                return false;

            var insertAfter = position == TWorldMapTreeDropPosition.After;
            if (!TryMoveSiblingViewModels(target, insertAfter, out var parent))
                return false;

            if (source.ParentSet != null)
                SyncLayerSetOrderFromParent(source.ParentSet, parent);
            else if (source.Data != null)
                source.Data.ReorderLayers(CollectOrphanLayerIds(parent));

            (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            return true;
        }

        /// <summary>
        /// Переместить группу слоёв (пока не реализовано).
        /// </summary>
        public bool MoveLayerSet(MapLayerSet source, object target, TWorldMapTreeDropPosition position)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            return false;
        }

        /// <summary>
        /// Переместить объект карты (пока не реализовано).
        /// </summary>
        public bool MoveObject(MapObject source, object target, TWorldMapTreeDropPosition position)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            return false;
        }

        /// <summary>
        /// Переместить группу объектов (пока не реализовано).
        /// </summary>
        public bool MoveListObject(MapListObject source, object target, TWorldMapTreeDropPosition position)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            return false;
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Разрешить иконку типа сущности. В Core по умолчанию <c>null</c>;
        /// WPF-наследник переопределяет и возвращает ImageSource.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        protected virtual object? ResolveEntityIcon(object model) => null;

        /// <summary>
        /// Цвет из модели объекта карты.
        /// </summary>
        /// <param name="model">Модель узла.</param>
        protected virtual TColor? ResolveColor(object model) =>
            model switch
            {
                MapAreaObject area => area.FillColor ?? area.StrokeColor ??
                    (area.Style is MapStyleArea style ? style.Color : null),
                MapLineObject line => line.StrokeColor ??
                    (line.Style is MapStyleLine style ? style.Color : null),
                MapPointObject point => point.Style is MapStylePoint style ? style.Color : null,
                _ => null
            };

        /// <summary>
        /// Можно ли менять порядок source относительно target на одном уровне.
        /// </summary>
        protected static bool CanReorderModels(object? source, object? target) =>
            (source is MapLayerBase && target is MapLayerBase) ||
            (source is MapObject && target is MapObject);

        /// <summary>
        /// <paramref name="candidate"/> лежит в поддереве <paramref name="root"/> (цикл при вложении).
        /// </summary>
        private static bool IsLayerSetInSubtree(MapLayerSet root, MapLayerSet candidate)
        {
            if (ReferenceEquals(root, candidate))
                return true;

            for (var i = 0; i < root.ItemCount; i++)
            {
                if (root.Items[i] is MapLayerSet child && IsLayerSetInSubtree(child, candidate))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Записать видимость в модель.
        /// </summary>
        private void ApplyVisibleToModel(bool visible)
        {
            switch (Model)
            {
                case MapLayerBase layer:
                    layer.Visible = visible;
                    break;
                case MapObject obj:
                    obj.Visible = visible;
                    break;
                case MapField field:
                    field.Visible = visible;
                    break;
            }
        }

        /// <summary>
        /// Вложить слой в <see cref="MapLayerSet"/> и пересобрать дерево.
        /// </summary>
        private bool MoveLayerInto(MapLayer source, object target)
        {
            if (target is not MapLayerSet targetSet)
                return false;
            if (ReferenceEquals(source.ParentSet, targetSet))
                return false;

            targetSet.Add(source);
            RebuildWorldMapTree();
            (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            return true;
        }

        /// <summary>
        /// Пересобрать дочерние узлы от корня <see cref="WorldMap"/>.
        /// </summary>
        private void RebuildWorldMapTree()
        {
            if (IOwner is not ILotusCollectionViewModelHierarchy owner)
                return;

            var root = this;
            while (root.IParent is WorldMapTreeNode parent)
                root = parent;

            if (root.Model is not WorldMap)
                return;

            root.IViewModels.Clear();
            CollectionViewModelHierarchy<WorldMapTreeNode, object>.BuildFromParent(root, owner);
            root.IsExpanded = true;
        }

        /// <summary>
        /// Переставить узлы ViewModel на одном уровне (как в Editor DnD).
        /// </summary>
        private bool TryMoveSiblingViewModels(object targetModel, bool insertAfter, out WorldMapTreeNode parent)
        {
            parent = null!;

            if (IParent is not WorldMapTreeNode parentNode)
                return false;

            WorldMapTreeNode? targetNode = null;
            for (var i = 0; i < parentNode.Count; i++)
            {
                if (parentNode[i] is WorldMapTreeNode node && ReferenceEquals(node.Model, targetModel))
                {
                    targetNode = node;
                    break;
                }
            }

            if (targetNode == null || !ReferenceEquals(targetNode.IParent, parentNode))
                return false;

            var sourceIndex = parentNode.IndexOf(this);
            var targetIndex = parentNode.IndexOf(targetNode);
            if (sourceIndex < 0 || targetIndex < 0)
                return false;

            var insertIndex = insertAfter ? targetIndex + 1 : targetIndex;
            if (sourceIndex < insertIndex)
                insertIndex--;

            if (sourceIndex == insertIndex)
                return false;

            parentNode.Move(sourceIndex, insertIndex);
            parent = parentNode;
            return true;
        }

        /// <summary>
        /// Id корневых слоёв (без ParentSet) в порядке узлов родителя.
        /// </summary>
        private static List<string> CollectOrphanLayerIds(WorldMapTreeNode parent)
        {
            var ids = new List<string>();
            for (var i = 0; i < parent.Count; i++)
            {
                if (parent[i] is WorldMapTreeNode { Model: MapLayer layer } && layer.ParentSet == null)
                    ids.Add(layer.Id);
            }

            return ids;
        }

        /// <summary>
        /// Индекс слоя/набора в <see cref="MapLayerSet.Items"/>.
        /// </summary>
        private static int IndexOfInLayerSet(MapLayerSet set, MapLayerBase item)
        {
            for (var i = 0; i < set.ItemCount; i++)
            {
                if (ReferenceEquals(set.Items[i], item))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Выровнять <see cref="MapLayerSet.Items"/> по порядку дочерних узлов родителя.
        /// </summary>
        private static void SyncLayerSetOrderFromParent(MapLayerSet set, WorldMapTreeNode parent)
        {
            var desired = new List<MapLayerBase>();
            for (var i = 0; i < parent.Count; i++)
            {
                if (parent[i] is WorldMapTreeNode { Model: MapLayerBase layerBase } &&
                    ReferenceEquals(layerBase.ParentSet, set))
                {
                    desired.Add(layerBase);
                }
            }

            for (var i = 0; i < desired.Count; i++)
            {
                var current = IndexOfInLayerSet(set, desired[i]);
                if (current >= 0 && current != i)
                    set.Move(current, i);
            }
        }
        #endregion
    }
}
