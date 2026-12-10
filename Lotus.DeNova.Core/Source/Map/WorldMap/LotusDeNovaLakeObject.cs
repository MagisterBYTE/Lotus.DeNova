namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Площадной объект озера на карте мира.
    /// </summary>
    public class LakeObject : MapAreaObject
    {
        #region Constructors
        /// <summary>
        /// Создать объект озера на ячейках поля.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public LakeObject(MapField field, int[] cellIds)
            : base(field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект озера с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public LakeObject(Guid id, MapField field, int[] cellIds)
            : base(id, field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект озера с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public LakeObject(string fieldId, int[] cellIds)
            : base(fieldId, cellIds)
        {
        }

        /// <summary>
        /// Создать объект озера с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public LakeObject(Guid id, string fieldId, int[] cellIds)
            : base(id, fieldId, cellIds)
        {
        }
        #endregion
    }
}
