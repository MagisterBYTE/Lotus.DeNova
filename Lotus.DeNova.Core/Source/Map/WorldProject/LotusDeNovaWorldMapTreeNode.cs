using System.ComponentModel;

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
            if (Model is INotifyPropertyChanged npc)
                npc.PropertyChanged += OnModelPropertyChanged;
        }
        #endregion

        #region Main methods
        /// <inheritdoc />
        public override void UnsetModel()
        {
            if (Model is INotifyPropertyChanged npc)
                npc.PropertyChanged -= OnModelPropertyChanged;
            base.UnsetModel();
        }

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

            // Один родитель — обычный sibling reorder.
            if (ReferenceEquals(source.IParent, IParent) && IParent != null)
                return CanReorderModels(source.Model, Model);

            // Разные родители: группу слоёв можно поставить Before/After цели.
            if (source.Model is MapLayerSet sourceSet && Model is MapLayerBase targetBase)
            {
                if (targetBase is MapLayerSet targetSet && IsLayerSetInSubtree(sourceSet, targetSet))
                    return false;
                if (targetBase.ParentSet != null && IsLayerSetInSubtree(sourceSet, targetBase.ParentSet))
                    return false;
                return true;
            }

            // Разные родители: объект / группу объектов — рядом с целью.
            if (source.Model is MapObject sourceObj && Model is MapObject targetObj)
            {
                if (sourceObj is MapListObject sourceList)
                {
                    if (IsListObjectInSubtree(sourceList, targetObj))
                        return false;
                    if (targetObj.ParentList != null &&
                        IsListObjectInSubtree(sourceList, targetObj.ParentList))
                        return false;
                }

                return true;
            }

            return false;
        }

        /// <inheritdoc />
        public override bool CanAcceptChildViewModel(ILotusViewModelHierarchy viewModel)
        {
            if (viewModel is not WorldMapTreeNode source || ReferenceEquals(source, this))
                return false;

            return Model switch
            {
                MapLayerSet targetSet => source.Model switch
                {
                    MapLayer layer => !ReferenceEquals(layer.ParentSet, targetSet),
                    MapLayerSet sourceSet =>
                        !ReferenceEquals(sourceSet.ParentSet, targetSet) &&
                        !IsLayerSetInSubtree(sourceSet, targetSet),
                    _ => false
                },
                MapListObject targetList => source.Model switch
                {
                    MapListObject sourceList =>
                        !ReferenceEquals(sourceList.ParentList, targetList) &&
                        !IsListObjectInSubtree(sourceList, targetList),
                    MapObject obj => !ReferenceEquals(obj.ParentList, targetList),
                    _ => false
                },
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
        /// Переместить группу слоёв относительно цели: соседний reorder, вложение Into
        /// или перенос к другому родителю (Before/After относительно узла в другой ветке).
        /// </summary>
        /// <param name="source">Перемещаемая группа.</param>
        /// <param name="target">Целевая модель (слой или группа слоёв).</param>
        /// <param name="position">Before/After — рядом с целью; Into — внутрь группы.</param>
        /// <returns><c>true</c>, если порядок/родитель изменены.</returns>
        public bool MoveLayerSet(MapLayerSet source, object target, TWorldMapTreeDropPosition position)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            if (!ReferenceEquals(Model, source))
                return false;

            if (position == TWorldMapTreeDropPosition.Into)
                return MoveLayerSetInto(source, target);

            if (target is not MapLayerBase targetBase)
                return false;

            var insertAfter = position == TWorldMapTreeDropPosition.After;

            // Один родитель — только reorder VM + sync модели.
            if (ReferenceEquals(source.ParentSet, targetBase.ParentSet))
            {
                if (!TryMoveSiblingViewModels(target, insertAfter, out var parent))
                    return false;

                if (source.ParentSet != null)
                    SyncLayerSetOrderFromParent(source.ParentSet, parent);
                else if (source.Data != null)
                    source.Data.ReorderLayerSets(CollectRootLayerSetIds(parent));

                (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
                return true;
            }

            // Разные родители / корень ↔ группа: вставить рядом с target.
            return MoveLayerSetNextTo(source, targetBase, insertAfter);
        }

        /// <summary>
        /// Переместить объект карты. Если источник — <see cref="MapListObject"/>, делегирует в
        /// <see cref="MoveListObject"/>.
        /// </summary>
        public bool MoveObject(MapObject source, object target, TWorldMapTreeDropPosition position)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            if (source is MapListObject listObject)
                return MoveListObject(listObject, target, position);
            if (!ReferenceEquals(Model, source))
                return false;

            return MoveMapObjectCore(source, target, position);
        }

        /// <summary>
        /// Переместить группу объектов: sibling reorder, Into в другую группу или рядом с целью.
        /// </summary>
        public bool MoveListObject(MapListObject source, object target, TWorldMapTreeDropPosition position)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);
            if (!ReferenceEquals(Model, source))
                return false;

            return MoveMapObjectCore(source, target, position);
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
        /// <paramref name="candidate"/> лежит в поддереве группы объектов <paramref name="root"/>.
        /// </summary>
        private static bool IsListObjectInSubtree(MapListObject root, MapObject candidate)
        {
            if (ReferenceEquals(root, candidate))
                return true;

            for (var i = 0; i < root.ObjectCount; i++)
            {
                var child = root.Objects[i];
                if (ReferenceEquals(child, candidate))
                    return true;
                if (child is MapListObject childList && IsListObjectInSubtree(childList, candidate))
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
        /// Синхронизация узла с изменениями модели (инспектор свойств и др.).
        /// </summary>
        private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Name":
                    SyncNameFromModel();
                    break;
                case "Visible":
                    SyncVisibleFromModel();
                    (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
                    break;
                case "Transparency":
                    (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
                    break;
            }
        }

        /// <summary>
        /// Обновить отображаемое имя узла из модели.
        /// </summary>
        private void SyncNameFromModel()
        {
            var next = Model switch
            {
                MapLayerBase layer => string.IsNullOrWhiteSpace(layer.Name) ? layer.Id : layer.Name!,
                MapObject obj => string.IsNullOrWhiteSpace(obj.Name) ? obj.Id.ToString("D") : obj.Name!,
                MapField field => string.IsNullOrWhiteSpace(field.Name) ? field.Id : field.Name!,
                _ => Name
            };
            if (Name != next)
                Name = next;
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
        /// Вложить группу слоёв в другую <see cref="MapLayerSet"/> и обновить затронутые узлы дерева.
        /// </summary>
        private bool MoveLayerSetInto(MapLayerSet source, object target)
        {
            if (target is not MapLayerSet targetSet)
                return false;
            if (ReferenceEquals(source, targetSet) || IsLayerSetInSubtree(source, targetSet))
                return false;
            if (ReferenceEquals(source.ParentSet, targetSet))
                return false;

            var oldParentVm = IParent as WorldMapTreeNode;
            var targetVm = FindNodeByModel(targetSet);
            var data = source.Data;

            targetSet.Add(source);
            data?.RemoveRootLayerSetId(source.Id);
            RefreshAfterReparent(oldParentVm, targetVm);
            (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            return true;
        }

        /// <summary>
        /// Общая логика перемещения <see cref="MapObject"/> / <see cref="MapListObject"/>.
        /// </summary>
        private bool MoveMapObjectCore(MapObject source, object target, TWorldMapTreeDropPosition position)
        {
            if (position == TWorldMapTreeDropPosition.Into)
                return MoveObjectInto(source, target);

            if (target is not MapObject targetObj)
                return false;

            var insertAfter = position == TWorldMapTreeDropPosition.After;

            if (ReferenceEquals(source.ParentList, targetObj.ParentList))
            {
                if (!TryMoveSiblingViewModels(target, insertAfter, out var parent))
                    return false;

                SyncMapObjectOrderFromParent(source, parent);
                (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
                return true;
            }

            return MoveObjectNextTo(source, targetObj, insertAfter);
        }

        /// <summary>
        /// Вложить объект в <see cref="MapListObject"/>.
        /// </summary>
        private bool MoveObjectInto(MapObject source, object target)
        {
            if (target is not MapListObject targetList)
                return false;
            if (source is MapListObject sourceList && IsListObjectInSubtree(sourceList, targetList))
                return false;
            if (ReferenceEquals(source.ParentList, targetList))
                return false;

            var oldParentVm = IParent as WorldMapTreeNode;
            var targetVm = FindNodeByModel(targetList);
            targetList.Add(source);
            RefreshAfterReparent(oldParentVm, targetVm);
            (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            return true;
        }

        /// <summary>
        /// Вставить объект рядом с <paramref name="target"/> (в ParentList цели или в слой).
        /// </summary>
        private bool MoveObjectNextTo(MapObject source, MapObject target, bool insertAfter)
        {
            if (ReferenceEquals(source, target))
                return false;
            if (source is MapListObject sourceList && IsListObjectInSubtree(sourceList, target))
                return false;

            var oldParentVm = IParent as WorldMapTreeNode;

            if (target.ParentList != null)
            {
                var newParent = target.ParentList;
                if (source is MapListObject sl && IsListObjectInSubtree(sl, newParent))
                    return false;

                var index = IndexOfInListObject(newParent, target);
                if (index < 0)
                    return false;

                var insertIndex = insertAfter ? index + 1 : index;
                newParent.Insert(insertIndex, source);
                var newParentVm = FindNodeByModel(newParent);
                RefreshAfterReparent(oldParentVm, newParentVm);
                (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
                return true;
            }

            // Цель на уровне слоя (без ParentList).
            var layer = target.Layer ?? source.Layer;
            if (layer == null)
                return false;

            if (source.ParentList != null)
                source.ParentList.Remove(source);

            var indexInLayer = IndexOfInLayer(layer, target);
            if (indexInLayer < 0)
                return false;

            var insertAt = insertAfter ? indexInLayer + 1 : indexInLayer;
            if (!ReferenceEquals(source.Layer, layer))
            {
                source.Layer?.Detach(source);
                layer.Insert(insertAt, source);
            }
            else
            {
                var sourceIndex = IndexOfInLayer(layer, source);
                if (sourceIndex < 0)
                    return false;
                if (sourceIndex < insertAt)
                    insertAt--;
                if (sourceIndex != insertAt)
                    layer.Move(sourceIndex, insertAt);
            }

            var layerVm = FindNodeByModel(layer);
            RefreshAfterReparent(oldParentVm, layerVm);
            (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            return true;
        }

        /// <summary>
        /// Выровнять порядок объектов в ParentList / Layer по дочерним VM.
        /// </summary>
        private static void SyncMapObjectOrderFromParent(MapObject source, WorldMapTreeNode parent)
        {
            if (source.ParentList != null)
            {
                SyncListObjectOrderFromParent(source.ParentList, parent);
                return;
            }

            if (source.Layer != null)
                SyncLayerObjectOrderFromParent(source.Layer, parent);
        }

        /// <summary>
        /// Выровнять <see cref="MapListObject.Objects"/> по порядку узлов родителя.
        /// </summary>
        private static void SyncListObjectOrderFromParent(MapListObject list, WorldMapTreeNode parent)
        {
            var desired = new List<MapObject>();
            for (var i = 0; i < parent.Count; i++)
            {
                if (parent[i] is WorldMapTreeNode { Model: MapObject obj } &&
                    ReferenceEquals(obj.ParentList, list))
                {
                    desired.Add(obj);
                }
            }

            for (var i = 0; i < desired.Count; i++)
            {
                var current = IndexOfInListObject(list, desired[i]);
                if (current >= 0 && current != i)
                    list.Move(current, i);
            }
        }

        /// <summary>
        /// Выровнять корневые (без ParentList) объекты <see cref="MapLayer"/> по узлам родителя.
        /// </summary>
        private static void SyncLayerObjectOrderFromParent(MapLayer layer, WorldMapTreeNode parent)
        {
            var desired = new List<MapObject>();
            for (var i = 0; i < parent.Count; i++)
            {
                if (parent[i] is WorldMapTreeNode { Model: MapObject obj } &&
                    ReferenceEquals(obj.Layer, layer) &&
                    obj.ParentList == null)
                {
                    desired.Add(obj);
                }
            }

            for (var i = 0; i < desired.Count; i++)
            {
                var current = IndexOfInLayer(layer, desired[i]);
                if (current >= 0 && current != i)
                    layer.Move(current, i);
            }
        }

        /// <summary>
        /// Индекс объекта в <see cref="MapListObject.Objects"/>.
        /// </summary>
        private static int IndexOfInListObject(MapListObject list, MapObject item)
        {
            for (var i = 0; i < list.ObjectCount; i++)
            {
                if (ReferenceEquals(list.Objects[i], item))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Индекс объекта в <see cref="MapLayer.Objects"/>.
        /// </summary>
        private static int IndexOfInLayer(MapLayer layer, MapObject item)
        {
            for (var i = 0; i < layer.ObjectCount; i++)
            {
                if (ReferenceEquals(layer.Objects[i], item))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Вставить группу рядом с <paramref name="target"/> (в её родителя или в корень MapData).
        /// </summary>
        private bool MoveLayerSetNextTo(MapLayerSet source, MapLayerBase target, bool insertAfter)
        {
            if (ReferenceEquals(source, target))
                return false;
            if (target is MapLayerSet asSet && IsLayerSetInSubtree(source, asSet))
                return false;

            var oldParentVm = IParent as WorldMapTreeNode;
            var data = source.Data ?? target.Data;

            if (target.ParentSet != null)
            {
                var newParent = target.ParentSet;
                if (IsLayerSetInSubtree(source, newParent))
                    return false;

                var index = IndexOfInLayerSet(newParent, target);
                if (index < 0)
                    return false;

                var insertIndex = insertAfter ? index + 1 : index;
                // После Detach в Insert индекс цели может сдвинуться, если source был выше в том же наборе —
                // сюда попадаем только при разных ParentSet, поэтому индекс стабилен.
                newParent.Insert(insertIndex, source);
                data?.RemoveRootLayerSetId(source.Id);

                var newParentVm = FindNodeByModel(newParent);
                RefreshAfterReparent(oldParentVm, newParentVm);
                (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
                return true;
            }

            // Цель в корне MapData: source тоже становится корневым рядом с целью.
            if (data == null)
                return false;

            var worldRoot = FindWorldMapNode();
            if (worldRoot == null)
                return false;

            var orderedIds = CollectRootLayerSetIds(worldRoot);
            orderedIds.Remove(source.Id);
            var targetIndex = orderedIds.IndexOf(target.Id);
            if (target is MapLayerSet && targetIndex >= 0)
            {
                var insertAt = insertAfter ? targetIndex + 1 : targetIndex;
                orderedIds.Insert(insertAt, source.Id);
            }
            else
            {
                // Цель — корневой слой: группы остаются блоком перед сиротами-слоями.
                orderedIds.Add(source.Id);
            }

            if (source.ParentSet != null)
                source.ParentSet.Remove(source);

            data.AddRootLayerSetId(source.Id);
            data.ReorderLayerSets(orderedIds);
            RebuildWorldMapTree();
            (IOwner as WorldMapTreeCollection)?.RequestMapInvalidate();
            return true;
        }

        /// <summary>
        /// Корневой узел дерева с моделью <see cref="WorldMap"/>.
        /// </summary>
        private WorldMapTreeNode? FindWorldMapNode()
        {
            var root = this;
            while (root.IParent is WorldMapTreeNode parent)
                root = parent;

            return root.Model is WorldMap ? root : null;
        }

        /// <summary>
        /// Обновить VM старого и нового родителя после смены ParentSet.
        /// </summary>
        private void RefreshAfterReparent(WorldMapTreeNode? oldParentVm, WorldMapTreeNode? newParentVm)
        {
            if (oldParentVm != null && !ReferenceEquals(oldParentVm, newParentVm))
                RebuildNodeChildren(oldParentVm);

            if (newParentVm != null)
            {
                RebuildNodeChildren(newParentVm);
                newParentVm.IsExpanded = true;
                return;
            }

            RebuildWorldMapTree();
        }

        /// <summary>
        /// Пересобрать детей одного узла из модели (с сохранением IsExpanded).
        /// </summary>
        private void RebuildNodeChildren(WorldMapTreeNode node) =>
            RebuildChildrenPreservingExpansion(node);

        /// <summary>
        /// Пересобрать детей узла, сохранив раскрытость по моделям.
        /// </summary>
        protected internal static void RebuildChildrenPreservingExpansion(WorldMapTreeNode node)
        {
            if (node.IOwner is not ILotusCollectionViewModelHierarchy owner)
                return;

            var expanded = CaptureExpandedModels(node);
            node.IViewModels.Clear();
            CollectionViewModelHierarchy<WorldMapTreeNode, object>.BuildFromParent(node, owner);
            RestoreExpandedModels(node, expanded);
        }

        /// <summary>
        /// Найти узел дерева по модели (от корня WorldMap).
        /// </summary>
        private WorldMapTreeNode? FindNodeByModel(object model)
        {
            var root = this;
            while (root.IParent is WorldMapTreeNode parent)
                root = parent;

            return FindNodeByModel(root, model);
        }

        /// <summary>
        /// Рекурсивный поиск узла по модели.
        /// </summary>
        private static WorldMapTreeNode? FindNodeByModel(WorldMapTreeNode node, object model)
        {
            if (ReferenceEquals(node.Model, model))
                return node;

            for (var i = 0; i < node.Count; i++)
            {
                if (node[i] is WorldMapTreeNode child)
                {
                    var found = FindNodeByModel(child, model);
                    if (found != null)
                        return found;
                }
            }

            return null;
        }

        /// <summary>
        /// Пересобрать дочерние узлы от корня <see cref="WorldMap"/> (с сохранением IsExpanded).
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

            var expanded = CaptureExpandedModels(root);
            root.IViewModels.Clear();
            CollectionViewModelHierarchy<WorldMapTreeNode, object>.BuildFromParent(root, owner);
            RestoreExpandedModels(root, expanded);
            root.IsExpanded = true;
        }

        /// <summary>
        /// Собрать модели раскрытых узлов поддерева (по ссылке на Model).
        /// </summary>
        private static HashSet<object> CaptureExpandedModels(WorldMapTreeNode node)
        {
            var expanded = new HashSet<object>(ReferenceEqualityComparer.Instance);
            CollectExpandedModels(node, expanded);
            return expanded;
        }

        /// <summary>
        /// Рекурсивно добавить раскрытые модели.
        /// </summary>
        private static void CollectExpandedModels(WorldMapTreeNode node, HashSet<object> expanded)
        {
            if (node.IsExpanded && node.Model != null)
                expanded.Add(node.Model);

            for (var i = 0; i < node.Count; i++)
            {
                if (node[i] is WorldMapTreeNode child)
                    CollectExpandedModels(child, expanded);
            }
        }

        /// <summary>
        /// Восстановить IsExpanded по ранее сохранённым моделям.
        /// </summary>
        private static void RestoreExpandedModels(WorldMapTreeNode node, HashSet<object> expanded)
        {
            if (node.Model != null && expanded.Contains(node.Model))
                node.IsExpanded = true;

            for (var i = 0; i < node.Count; i++)
            {
                if (node[i] is WorldMapTreeNode child)
                    RestoreExpandedModels(child, expanded);
            }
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
        /// Id корневых групп слоёв (без ParentSet) в порядке узлов родителя.
        /// </summary>
        private static List<string> CollectRootLayerSetIds(WorldMapTreeNode parent)
        {
            var ids = new List<string>();
            for (var i = 0; i < parent.Count; i++)
            {
                if (parent[i] is WorldMapTreeNode { Model: MapLayerSet set } && set.ParentSet == null)
                    ids.Add(set.Id);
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
