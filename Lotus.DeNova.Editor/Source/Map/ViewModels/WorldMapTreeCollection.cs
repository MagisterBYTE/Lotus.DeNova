using Lotus.Core;
using Lotus.DeNova.Map;

namespace Lotus.DeNova.Editor.Map
{
    /// <summary>
    /// Дерево обозревателя: <see cref="WorldMap"/> → поля/слои → объекты.
    /// </summary>
    public sealed class WorldMapTreeCollection : CollectionViewModelHierarchy<WorldMapTreeNode, object>
    {
        /// <summary>
        /// Создать коллекцию для карты мира.
        /// </summary>
        /// <param name="map">Документ карты.</param>
        /// <param name="onInvalidate">Перерисовка вьюера после смены видимости.</param>
        public WorldMapTreeCollection(WorldMap map, Action? onInvalidate = null)
            : base(ResolveName(map), map)
        {
            IsNotify = true;
            OnInvalidate = onInvalidate;
        }

        /// <summary>
        /// Колбэк перерисовки карты.
        /// </summary>
        public Action? OnInvalidate { get; set; }

        /// <summary>
        /// Запросить перерисовку активного вьюера карты.
        /// </summary>
        public void RequestMapInvalidate() => OnInvalidate?.Invoke();

        /// <inheritdoc />
        public override ILotusViewModelHierarchy CreateViewModelHierarchy(object model, ILotusViewModelHierarchy? parent) =>
            new WorldMapTreeNode(model, parent, ResolveName(model));

        private static string ResolveName(object? model) =>
            model switch
            {
                WorldMap map => string.IsNullOrWhiteSpace(map.Name) ? "WorldMap" : map.Name!,
                MapField field => string.IsNullOrWhiteSpace(field.Name) ? field.Id : field.Name!,
                MapLayer layer => string.IsNullOrWhiteSpace(layer.Name) ? layer.Id : layer.Name!,
                MapLayerSet set => string.IsNullOrWhiteSpace(set.Name) ? set.Id : set.Name!,
                MapObject obj => string.IsNullOrWhiteSpace(obj.Name) ? obj.Id.ToString("D") : obj.Name!,
                null => "?",
                _ => model.ToString() ?? model.GetType().Name
            };
    }
}
