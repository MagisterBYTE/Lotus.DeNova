namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Площадной объект провинции на карте мира.
    /// </summary>
    public class ProvinceObject : MapAreaObject
    {
        #region Constructors
        /// <summary>
        /// Создать объект провинции на ячейках поля.
        /// </summary>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public ProvinceObject(MapField field, int[] cellIds)
            : base(field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект провинции с заданным идентификатором.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="field">Логическое поле карты.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public ProvinceObject(Guid id, MapField field, int[] cellIds)
            : base(id, field, cellIds)
        {
        }

        /// <summary>
        /// Создать объект провинции с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public ProvinceObject(string fieldId, int[] cellIds)
            : base(fieldId, cellIds)
        {
        }

        /// <summary>
        /// Создать объект провинции с отложенным резолвом поля по Id.
        /// </summary>
        /// <param name="id">Уникальный идентификатор.</param>
        /// <param name="fieldId">Идентификатор поля.</param>
        /// <param name="cellIds">StableId ячеек.</param>
        public ProvinceObject(Guid id, string fieldId, int[] cellIds)
            : base(id, fieldId, cellIds)
        {
        }
        #endregion
    }
}
