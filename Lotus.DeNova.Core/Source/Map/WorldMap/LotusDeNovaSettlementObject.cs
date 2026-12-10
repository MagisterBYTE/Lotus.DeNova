namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Точечный объект поселения на карте мира.
    /// </summary>
    public class SettlementObject : MapPointObject
    {
        #region Constructors
        /// <summary>
        /// Создать объект поселения.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchor">Привязка к центру или углу ячейки.</param>
        public SettlementObject(MapField field, MapVoronoiAnchor anchor)
            : base(field, anchor)
        {
        }

        /// <summary>
        /// Создать объект поселения с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="anchor">Привязка к центру или углу ячейки.</param>
        public SettlementObject(Guid id, MapField field, MapVoronoiAnchor anchor)
            : base(id, field, anchor)
        {
        }

        /// <summary>
        /// Создать объект поселения с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchor">Привязка.</param>
        public SettlementObject(string fieldId, MapVoronoiAnchor anchor)
            : base(fieldId, anchor)
        {
        }

        /// <summary>
        /// Создать объект поселения с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="anchor">Привязка.</param>
        public SettlementObject(Guid id, string fieldId, MapVoronoiAnchor anchor)
            : base(id, fieldId, anchor)
        {
        }
        #endregion
    }
}
