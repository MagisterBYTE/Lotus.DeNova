using Lotus.Core;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Фиктивный объект-группа: содержит список <see cref="MapObject"/> и сам не рисуется.
    /// Для каскада отображения детей актуальны <see cref="MapObject.Visible"/> и <see cref="MapObject.Transparency"/>
    /// (входят в <see cref="MapObject.ActualVisible"/> / <see cref="MapObject.ActualTransparency"/>).
    /// </summary>
    public class MapListObject : MapObject, ILotusViewModelBuilder
    {
        #region Fields
        /// <summary>
        /// Дочерние объекты группы.
        /// </summary>
        private readonly List<MapObject> _objects = new();
        #endregion

        #region Properties
        /// <inheritdoc />
        public override TMapObjectGeometryType GeometryType => TMapObjectGeometryType.List;

        /// <summary>
        /// Дочерние объекты (порядок внутри группы).
        /// </summary>
        public IReadOnlyList<MapObject> Objects => _objects;

        /// <summary>
        /// Число дочерних объектов.
        /// </summary>
        public int ObjectCount => _objects.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать группирующий объект.
        /// </summary>
        public MapListObject()
        {
        }

        /// <summary>
        /// Создать группирующий объект с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        public MapListObject(Guid id)
            : base(id)
        {
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Проверить, встречается ли <paramref name="node"/> в поддереве начиная с <paramref name="root"/>.
        /// </summary>
        private static bool ContainsInSubtree(MapObject root, MapObject node)
        {
            if (ReferenceEquals(root, node))
                return true;

            if (root is not MapListObject list)
                return false;

            for (var i = 0; i < list._objects.Count; i++)
            {
                if (ContainsInSubtree(list._objects[i], node))
                    return true;
            }

            return false;
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавить объект в группу.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        public void Add(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            if (_objects.Contains(mapObject))
            {
                if (!ReferenceEquals(mapObject.ParentList, this))
                    mapObject.ParentList = this;
                return;
            }

            if (ReferenceEquals(mapObject, this) || ContainsInSubtree(mapObject, this))
                throw new ArgumentException("Cannot add a list object that would create a cycle.", nameof(mapObject));

            var oldParent = mapObject.ParentList;
            if (oldParent != null && !ReferenceEquals(oldParent, this))
                oldParent.Detach(mapObject);

            mapObject.Order = _objects.Count * 10;
            _objects.Add(mapObject);
            mapObject.ParentList = this;
            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
        }

        /// <summary>
        /// Удалить объект из группы.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        /// <returns><c>true</c>, если объект был удалён.</returns>
        public bool Remove(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            if (!_objects.Remove(mapObject))
                return false;

            if (ReferenceEquals(mapObject.ParentList, this))
                mapObject.ParentList = null;

            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
            return true;
        }

        /// <summary>
        /// Убрать объект из списка без сброса <see cref="MapObject.ParentList"/> (для переноса).
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        /// <returns><c>true</c>, если объект был в списке.</returns>
        internal bool Detach(MapObject mapObject)
        {
            if (!_objects.Remove(mapObject))
                return false;

            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
            return true;
        }

        /// <summary>
        /// Очистить группу.
        /// </summary>
        public void Clear()
        {
            if (_objects.Count == 0)
                return;

            for (var i = 0; i < _objects.Count; i++)
            {
                if (ReferenceEquals(_objects[i].ParentList, this))
                    _objects[i].ParentList = null;
            }

            _objects.Clear();
            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
        }

        /// <summary>
        /// Проверить наличие объекта в группе (только прямые дети).
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        /// <returns><c>true</c>, если объект в группе.</returns>
        public bool Contains(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            return _objects.Contains(mapObject);
        }
        #endregion

        #region ILotusViewModelBuilder methods
        /// <summary>
        /// Число дочерних объектов для дерева.
        /// </summary>
        public int GetCountChildrenNode() => _objects.Count;

        /// <summary>
        /// Дочерний объект по индексу (как в <see cref="Objects"/>).
        /// </summary>
        public object GetChildrenNode(int index) => _objects[index];
        #endregion
    }
}
