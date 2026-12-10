    namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Природное месторождение или узел на клетке карты (Tier 0)
    /// </summary>
    public class ResourceNode
    {
        /// <summary>
        /// Идентификатор узла
        /// </summary>
        public string NodeId { get; set; }

        /// <summary>
        /// Название узла
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Тип узла
        /// </summary>
        public TResourceDepositType Type { get; set; }

        /// <summary>
        /// Запасы узла
        /// </summary>
        /// <remarks>
        /// -1 для возобновляемых (лес/пастбище)
        /// </remarks>
        public int Reserves { get; set; } 

        /// <summary>
        /// Требуемый уровень инструмента
        /// </summary>
        public int RequiredToolTier { get; set; }
        
        /// <summary>
        /// Основной дроп и побочные ресурсы (например, пирит при добыче железа или смола в лесу)
        /// </summary>
        public List<ResourceNodeYield> Yields { get; set; } = new List<ResourceNodeYield>();

        /// <summary>
        /// Признак альтернативного режима сбора (например, сбор смолы вместо вырубки леса)
        /// </summary>
        public bool IsAlternativeHarvestMode { get; set; } 
    }

    /// <summary>
    /// Ресурс, получаемый с узла
    /// </summary>
    public class ResourceNodeYield
    {
        /// <summary>
        /// Идентификатор ресурса
        /// </summary>
        public string RawItemId { get; set; }

        /// <summary>
        /// Базовое количество ресурса
        /// </summary>
        public int BaseAmount { get; set; }

        /// <summary>
        /// Вероятность получения ресурса
        /// </summary>
        /// <remarks>
        /// 1.0 = 100%, 0.15 = 15% (побочный ресурс)
        /// </remarks>
        public float DropChance { get; set; } = 1.0f; 
    }
}