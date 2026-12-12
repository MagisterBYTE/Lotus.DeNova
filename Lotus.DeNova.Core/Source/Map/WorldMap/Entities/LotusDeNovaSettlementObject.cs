namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Сущность поселения на карте мира (опциональная точечная геометрия).
    /// </summary>
    public class SettlementObject : WorldMapEntity
    {
        #region Constructors
        /// <summary>
        /// Создать поселение.
        /// </summary>
        /// <param name="id">Доменный идентификатор.</param>
        /// <param name="point">Опциональный точечный объект карты.</param>
        public SettlementObject(string id, MapPointObject? point = null)
            : base(id, point)
        {
        }
        #endregion

        #region Properties
        /// <summary>
        /// Точечный объект карты, если задан.
        /// </summary>
        public MapPointObject? Point
        {
            get => MapObject as MapPointObject;
            set => MapObject = value;
        }
        #endregion
    }
}
