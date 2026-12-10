namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Определение природного узла ресурса
    /// </summary>
    public class ResourceNodeDefinition
    {
        /// <summary>
        /// Идентификатор узла
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Название узла
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Описание узла
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Тип узла
        /// </summary>
        public TResourceDepositType Type { get; set; }

        /// <summary>
        /// Виды ресурсов, которые можно получить с узла
        /// </summary>
        public List<ResourceRawDefinition> RawItems { get; set; } = new List<ResourceRawDefinition>();

        /// <summary>
        /// Сооружения, необходимые для добычи сырья/полуфабриката
        /// </summary>
        public List<ConstructionNodeDefinition> Constructions { get; set; } = new List<ConstructionNodeDefinition>();
  }
}
