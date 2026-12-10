namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Определение сырья/полуфабриката
    /// </summary>
    public class ResourceRawDefinition
    {
        /// <summary>
        /// Идентификатор сырья/полуфабриката
        /// </summary>
        public string Id { get; set; }
        
        /// <summary> 
        /// Название сырья/полуфабриката
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Описание сырья/полуфабриката
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Тип сырья/полуфабриката
        /// </summary>
        public TResourceRawDomain Domain { get; set; }

        /// <summary>
        /// Характеристики сырья/полуфабриката
        /// </summary>
        public List<string> Characteristics { get; set; } = new List<string>();

        /// <summary>
        /// Свойства сырья/полуфабриката
        /// </summary>
        public List<KeyValuePair<string, string>> Properties { get; set; } = new List<KeyValuePair<string, string>>();

        /// <summary>
        /// Умения, необходимые для обработки сырья/полуфабриката
        /// </summary>
        public List<KeyValuePair<string, string>> Skills { get; set; } = new List<KeyValuePair<string, string>>();

        /// <summary>
        /// Сооружения первичной переработки (Tier 1 → Tier 2)
        /// </summary>
        public List<ConstructionMaterialDefinition> Constructions { get; set; } = new List<ConstructionMaterialDefinition>();
    }
}