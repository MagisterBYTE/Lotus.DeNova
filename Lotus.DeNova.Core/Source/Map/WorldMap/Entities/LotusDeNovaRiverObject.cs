namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Сущность реки на карте мира (опциональная линейная геометрия).
    /// </summary>
    public class RiverObject : WorldMapEntity
    {
        #region Constructors
        /// <summary>
        /// Создать реку.
        /// </summary>
        /// <param name="id">Доменный идентификатор.</param>
        /// <param name="line">Опциональный линейный объект карты.</param>
        public RiverObject(string id, MapLineObject? line = null)
            : base(id, line)
        {
        }
        #endregion

        #region Properties
        /// <summary>
        /// Линейный объект карты, если задан.
        /// </summary>
        public MapLineObject? Line
        {
            get => MapObject as MapLineObject;
            set => MapObject = value;
        }
        #endregion
    }
}
