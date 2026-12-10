namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Площадной объект биома на карте мира.
    /// </summary>
    public class BiomeObject : MapAreaObject
    {
        #region Constructors
        /// <summary>
        /// Создать объект биома на ячейках поля.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public BiomeObject(MapField field, int[] cellIds)
            : base(field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект биома с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public BiomeObject(Guid id, MapField field, int[] cellIds)
            : base(id, field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект биома с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public BiomeObject(string fieldId, int[] cellIds)
            : base(fieldId, cellIds)
        {
        }

        /// <summary>
        /// Создать объект биома с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public BiomeObject(Guid id, string fieldId, int[] cellIds)
            : base(id, fieldId, cellIds)
        {
        }
        #endregion
    }
}
