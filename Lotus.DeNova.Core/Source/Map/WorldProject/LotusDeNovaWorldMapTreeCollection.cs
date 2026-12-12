using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Коллекция дерева обозревателя: <see cref="WorldMap"/> → поля/слои → объекты.
    /// Платформо-независимая база; WPF-обёртка переопределяет создание узлов.
    /// </summary>
    public class WorldMapTreeCollection : CollectionViewModelHierarchy<WorldMapTreeNode, object>
    {
        #region Properties
        /// <summary>
        /// Документ карты мира.
        /// </summary>
        public WorldMap WorldMap { get; }

        /// <summary>
        /// Колбэк перерисовки карты.
        /// </summary>
        public Action? OnInvalidate { get; set; }
        #endregion

        #region Constructors
        /// <summary>
        /// Создать коллекцию для карты мира.
        /// </summary>
        /// <param name="map">Документ карты мира.</param>
        /// <param name="onInvalidate">Перерисовка вьюера после смены видимости.</param>
        public WorldMapTreeCollection(WorldMap map, Action? onInvalidate = null)
            : base(ResolveName(map), map)
        {
            ArgumentNullException.ThrowIfNull(map);
            IsNotify = true;
            WorldMap = map;
            OnInvalidate = onInvalidate;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Запросить перерисовку активного вьюера карты.
        /// </summary>
        public void RequestMapInvalidate() => OnInvalidate?.Invoke();

        /// <inheritdoc />
        public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent) =>
            CreateNode(model, parent, ResolveName(model));

        /// <summary>
        /// Создать узел дерева. WPF-наследник возвращает свой тип узла.
        /// </summary>
        protected virtual WorldMapTreeNode CreateNode(
            object model,
            ILotusViewModelHierarchy? parent,
            string name) =>
            new WorldMapTreeNode(model, parent, name);

        /// <summary>
        /// Отображаемое имя модели.
        /// </summary>
        protected static string ResolveName(object? model) =>
            model switch
            {
                WorldMap map => string.IsNullOrWhiteSpace(map.Name) ? "WorldMap" : map.Name!,
                MapData data => string.IsNullOrWhiteSpace(data.Name) ? "MapData" : data.Name!,
                MapField field => string.IsNullOrWhiteSpace(field.Name) ? field.Id : field.Name!,
                MapLayer layer => string.IsNullOrWhiteSpace(layer.Name) ? layer.Id : layer.Name!,
                MapLayerSet set => string.IsNullOrWhiteSpace(set.Name) ? set.Id : set.Name!,
                MapObject obj => string.IsNullOrWhiteSpace(obj.Name) ? obj.Id.ToString("D") : obj.Name!,
                LayerPreset preset => string.IsNullOrWhiteSpace(preset.Name) ? preset.Id : preset.Name!,
                null => "?",
                _ => model.ToString() ?? model.GetType().Name
            };
        #endregion
    }
}
