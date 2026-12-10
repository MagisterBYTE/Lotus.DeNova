namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Линейный объект реки на карте мира.
    /// </summary>
    public class RiverObject : MapLineObject
    {
        #region Constructors
        /// <summary>
        /// Создать объект реки.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public RiverObject(MapField field, MapVoronoiAnchor[] anchors)
            : base(field, anchors)
        {
        }

        /// <summary>
        /// Создать объект реки с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public RiverObject(Guid id, MapField field, MapVoronoiAnchor[] anchors)
            : base(id, field, anchors)
        {
        }

        /// <summary>
        /// Создать объект реки с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public RiverObject(string fieldId, MapVoronoiAnchor[] anchors)
            : base(fieldId, anchors)
        {
        }

        /// <summary>
        /// Создать объект реки с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchors">Узлы ломаной.</param>
        public RiverObject(Guid id, string fieldId, MapVoronoiAnchor[] anchors)
            : base(id, fieldId, anchors)
        {
        }
        #endregion
    }
}
