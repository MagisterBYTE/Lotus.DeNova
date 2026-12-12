namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Сущность биома на карте мира (опциональная площадная геометрия).
    /// </summary>
    public class BiomeObject : WorldMapEntity
    {
        #region Constructors
        /// <summary>
        /// Создать биом.
        /// </summary>
        /// <param name="id">Доменный идентификатор.</param>
        /// <param name="area">Опциональный площадной объект карты.</param>
        public BiomeObject(string id, MapAreaObject? area = null)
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
