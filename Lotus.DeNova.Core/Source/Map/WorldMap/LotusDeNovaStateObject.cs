namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Площадной объект государства на карте мира.
    /// </summary>
    public class StateObject : MapAreaObject
    {
        #region Constructors
        /// <summary>
        /// Создать объект государства на ячейках поля.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public StateObject(MapField field, int[] cellIds)
            : base(field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект государства с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public StateObject(Guid id, MapField field, int[] cellIds)
            : base(id, field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект государства с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public StateObject(string fieldId, int[] cellIds)
            : base(fieldId, cellIds)
        {
        }

        /// <summary>
        /// Создать объект государства с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public StateObject(Guid id, string fieldId, int[] cellIds)
            : base(id, fieldId, cellIds)
        {
        }
        #endregion
    }
}
