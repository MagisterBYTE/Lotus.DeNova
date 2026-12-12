namespace Lotus.DeNova.Map
{
    /// <summary>
    /// Сущность озера на карте мира (опциональная площадная геометрия).
    /// </summary>
    public class LakeObject : WorldMapEntity
    {
        #region Constructors
        /// <summary>
        /// Создать озеро.
        /// </summary>
        /// <param name="id">Доменный идентификатор.</param>
        /// <param name="area">Опциональный площадной объект карты.</param>
        public LakeObject(string id, MapAreaObject? area = null)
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
