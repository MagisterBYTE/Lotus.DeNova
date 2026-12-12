namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Сущность государства на карте мира (опциональная площадная геометрия).
    /// </summary>
    public class StateObject : WorldMapEntity
    {
        #region Constructors
        /// <summary>
        /// Создать государство.
        /// </summary>
        /// <param name="id">Доменный идентификатор.</param>
        /// <param name="area">Опциональный площадной объект карты.</param>
        public StateObject(string id, MapAreaObject? area = null)
            : base(id, area)
        {
        }
        #endregion

        #region Properties
        /// <summary>
        /// Площадной объект карты, если задан.
        /// </summary>
        public MapAreaObject? Area
        {
            get => MapObject as MapAreaObject;
            set => MapObject = value;
        }
        #endregion
    }
}
