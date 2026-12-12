using System.ComponentModel;

using Lotus.Core;
using Lotus.Core.Inspector;

namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Слой карты: совокупность объектов <see cref="MapObject"/> для организации видимости.
    /// </summary>
    public class MapLayer : MapLayerBase, ILotusViewModelBuilder
    {
        #region Fields
        /// <summary>
        /// Объекты слоя.
        /// </summary>
        private readonly List<MapObject> _objects = new();
        #endregion

        #region Properties
        /// <summary>
        /// Объекты слоя (порядок отображения внутри слоя).
        /// </summary>
        [Browsable(false)]
        public IReadOnlyList<MapObject> Objects => _objects;

        /// <summary>
        /// Число объектов в слое.
        /// </summary>
        [Browsable(false)]
        public int ObjectCount => _objects.Count;
        #endregion

        #region Constructors
        /// <summary>
        /// Создать слой.
        /// </summary>
        /// <param name="id">Уникальный строковый идентификатор.</param>
        public MapLayer(string id)
            : base(id)
        {
        }
        #endregion

        #region Main methods
        /// <summary>
        /// Добавить объект в слой.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        public void Add(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            if (_objects.Contains(mapObject))
            {
                if (!ReferenceEquals(mapObject.Layer, this))
                    mapObject.Layer = this;
                return;
            }

            mapObject.Order = _objects.Count * 10;
            _objects.Add(mapObject);
            mapObject.Layer = this;
            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
        }

        /// <summary>
        /// Вставить объект в слой по индексу.
        /// </summary>
        /// <param name="index">Индекс вставки.</param>
        /// <param name="mapObject">Объект карты.</param>
        public void Insert(int index, MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            if (_objects.Contains(mapObject))
            {
                if (!ReferenceEquals(mapObject.Layer, this))
                    mapObject.Layer = this;
                return;
            }

            if (index < 0)
                index = 0;
            if (index > _objects.Count)
                index = _objects.Count;

            _objects.Insert(index, mapObject);
            mapObject.Layer = this;
            for (var i = 0; i < _objects.Count; i++)
                _objects[i].Order = i * 10;

            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
        }

        /// <summary>
        /// Переставить объект внутри слоя.
        /// </summary>
        /// <param name="oldIndex">Текущий индекс.</param>
        /// <param name="newIndex">Новый индекс (после удаления на старом месте).</param>
        public void Move(int oldIndex, int newIndex)
        {
            if (oldIndex < 0 || oldIndex >= _objects.Count)
                return;
            if (newIndex < 0)
                newIndex = 0;
            if (newIndex >= _objects.Count)
                newIndex = _objects.Count - 1;
            if (oldIndex == newIndex)
                return;

            var item = _objects[oldIndex];
            _objects.RemoveAt(oldIndex);
            _objects.Insert(newIndex, item);
            for (var i = 0; i < _objects.Count; i++)
                _objects[i].Order = i * 10;

            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
        }

        /// <summary>
        /// Удалить объект из слоя.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        /// <returns><c>true</c>, если объект был удалён.</returns>
        public bool Remove(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            if (!_objects.Remove(mapObject))
                return false;

            if (ReferenceEquals(mapObject.Layer, this))
                mapObject.Layer = null;

            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
            return true;
        }

        /// <summary>
        /// Убрать объект из списка без сброса <see cref="MapObject.Layer"/> (для переноса).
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
        /// Очистить слой.
        /// </summary>
        public void Clear()
        {
            if (_objects.Count == 0)
                return;

            for (var i = 0; i < _objects.Count; i++)
            {
                if (ReferenceEquals(_objects[i].Layer, this))
                    _objects[i].Layer = null;
            }

            _objects.Clear();
            OnPropertyChanged(nameof(Objects));
            OnPropertyChanged(nameof(ObjectCount));
        }

        /// <summary>
        /// Проверить наличие объекта в слое.
        /// </summary>
        /// <param name="mapObject">Объект карты.</param>
        /// <returns><c>true</c>, если объект в слое.</returns>
        public bool Contains(MapObject mapObject)
        {
            ArgumentNullException.ThrowIfNull(mapObject);
            return _objects.Contains(mapObject);
        }

        /// <summary>
        /// Назначить стиль всем объектам слоя (регистрирует стиль в <see cref="MapLayerBase.Data"/> при необходимости).
        /// </summary>
        /// <param name="style">Стиль карты.</param>
        /// <returns>Число обновлённых объектов.</returns>
        public int ApplyStyle(MapStyleBase style)
        {
            ArgumentNullException.ThrowIfNull(style);
            var resolved = Data?.EnsureStyle(style) ?? style;
            var count = 0;
            for (var i = 0; i < _objects.Count; i++)
            {
                _objects[i].Style = resolved;
                count++;
            }
            return count;
        }

        /// <summary>
        /// Назначить стиль по идентификатору всем объектам слоя.
        /// </summary>
        /// <param name="styleId">Идентификатор стиля; <c>null</c>/<c>""</c> сбрасывает стиль.</param>
        /// <returns>Число обновлённых объектов.</returns>
        public int ApplyStyle(string? styleId)
        {
            var count = 0;
            for (var i = 0; i < _objects.Count; i++)
            {
                _objects[i].StyleId = styleId;
                count++;
            }
            return count;
        }
        #endregion

        #region ILotusViewModelBuilder methods
        /// <summary>
        /// Число объектов слоя для дерева.
        /// </summary>
        public int GetCountChildrenNode() => _objects.Count;

        /// <summary>
        /// Объект слоя по индексу (как в <see cref="Objects"/>).
        /// </summary>
        public object GetChildrenNode(int index) => _objects[index];
        #endregion

        #region ILotusSupportEditInspector
        /// <inheritdoc />
        public override string InspectorTypeName => "Слой";

        /// <inheritdoc />
        public override CPropertyDesc[] GetPropertiesDesc()
        {
            var list = new List<CPropertyDesc>(base.GetPropertiesDesc())
            {
                CPropertyDesc.OverrideHide<MapLayer>(nameof(ObjectCount)),
                CPropertyDesc.OverrideHide<MapLayer>(nameof(Objects))
            };
            return list.ToArray();
        }
        #endregion
    }
}
