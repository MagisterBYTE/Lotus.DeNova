namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Определение материала / полуфабриката (Tier 2)
    /// </summary>
    public class ResourceMaterialDefinition
    {
        /// <summary>
        /// Идентификатор материала
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Название материала
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Описание материала
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Домен материала
        /// </summary>
        public TResourceRawDomain Domain { get; set; }

        /// <summary>
        /// Характеристики материала
        /// </summary>
        public List<string> Characteristics { get; set; } = new List<string>();

        /// <summary>
        /// Свойства материала
        /// </summary>
        public List<KeyValuePair<string, string>> Properties { get; set; } = new List<KeyValuePair<string, string>>();

        /// <summary>
        /// Умения, необходимые для получения материала
        /// </summary>
        public List<KeyValuePair<string, string>> Skills { get; set; } = new List<KeyValuePair<string, string>>();

        /// <summary>
        /// Сооружения первичной переработки (Tier 1 → Tier 2)
        /// </summary>
        public List<ConstructionMaterialDefinition> Constructions { get; set; } = new List<ConstructionMaterialDefinition>();
    }
}
