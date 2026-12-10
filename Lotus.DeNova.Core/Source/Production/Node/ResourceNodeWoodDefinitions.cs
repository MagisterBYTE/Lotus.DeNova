namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Статический класс для определения природных узлов древесины
    /// </summary>
    public static class ResourceNodeWoodDefinitions
    {
        #region Fields
        /// <summary>
        /// Хвойный бор
        /// </summary>
        public static readonly ResourceNodeDefinition ConiferousForest = new()
        {
            Id = "ConiferousForest",
            Name = "Хвойный бор",
            Type = TResourceDepositType.Forest,
            RawItems =
            [
                ResourceRawWoodDefinitions.Pine,
                ResourceRawWoodDefinitions.Spruce,
                ResourceRawWoodDefinitions.Larch,
                ResourceRawForestByproductDefinitions.Resin,
                ResourceRawForestByproductDefinitions.PineNeedles,
                ResourceRawForestByproductDefinitions.CedarNuts
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.LoggingCamp1,
                ConstructionNodeDefinitions.LoggingCamp2,
                ConstructionNodeDefinitions.ForestryWorks1,
                ConstructionNodeDefinitions.ForestryWorks2
            ]
        };

        /// <summary>
        /// Дубрава
        /// </summary>
        public static readonly ResourceNodeDefinition BroadleafGrove = new()
        {
            Id = "BroadleafGrove",
            Name = "Дубрава",
            Type = TResourceDepositType.Forest,
            RawItems =
            [
                ResourceRawWoodDefinitions.Oak,
                ResourceRawWoodDefinitions.Birch,
                ResourceRawWoodDefinitions.Ash,
                ResourceRawWoodDefinitions.Elm,
                ResourceRawForestByproductDefinitions.OakBark,
                ResourceRawForestByproductDefinitions.BirchBark,
                ResourceRawForestByproductDefinitions.BirchSap
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.LoggingCamp1,
                ConstructionNodeDefinitions.LoggingCamp2,
                ConstructionNodeDefinitions.ForestryWorks1,
                ConstructionNodeDefinitions.ForestryWorks2
            ]
        };

        /// <summary>
        /// Садовая роща
        /// </summary>
        public static readonly ResourceNodeDefinition OrchardGrove = new()
        {
            Id = "OrchardGrove",
            Name = "Садовая роща",
            Type = TResourceDepositType.Forest,
            RawItems =
            [
                ResourceRawWoodDefinitions.Cherry,
                ResourceRawWoodDefinitions.Pear,
                ResourceRawWoodDefinitions.Walnut
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.LoggingCamp1,
                ConstructionNodeDefinitions.LoggingCamp2,
                ConstructionNodeDefinitions.ForestryWorks1
            ]
        };

        /// <summary>
        /// Цветочный подлесок
        /// </summary>
        public static readonly ResourceNodeDefinition FloweringUnderstory = new()
        {
            Id = "FloweringUnderstory",
            Name = "Цветочный подлесок",
            Type = TResourceDepositType.Forest,
            RawItems =
            [
                ResourceRawForestByproductDefinitions.WildHoney,
                ResourceRawForestByproductDefinitions.Beeswax
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.ForestryWorks1,
                ConstructionNodeDefinitions.ForestryWorks2
            ]
        };

        /// <summary>
        /// Сырой лес
        /// </summary>
        public static readonly ResourceNodeDefinition WetWoodland = new()
        {
            Id = "WetWoodland",
            Name = "Сырой лес",
            Type = TResourceDepositType.Forest,
            RawItems =
            [
                ResourceRawForestByproductDefinitions.Vine,
                ResourceRawForestByproductDefinitions.Bast,
                ResourceRawForestByproductDefinitions.Reed,
                ResourceRawForestByproductDefinitions.Sphagnum
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.LoggingCamp1,
                ConstructionNodeDefinitions.ForestryWorks1,
                ConstructionNodeDefinitions.SwampMine1
            ]
        };

        /// <summary>
        /// Древняя чаща
        /// </summary>
        public static readonly ResourceNodeDefinition AncientThicket = new()
        {
            Id = "AncientThicket",
            Name = "Древняя чаща",
            Type = TResourceDepositType.Forest,
            RawItems =
            [
                ResourceRawWoodDefinitions.Yew,
                ResourceRawWoodDefinitions.Mahogany,
                ResourceRawWoodDefinitions.Ebony,
                ResourceRawWoodDefinitions.Ironwood,
                ResourceRawWoodDefinitions.GlowingWillow,
                ResourceRawForestByproductDefinitions.RareForestMushrooms,
                ResourceRawForestByproductDefinitions.ThicketHerbs
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.LoggingCamp2,
                ConstructionNodeDefinitions.ForestryWorks1,
                ConstructionNodeDefinitions.ForestryWorks2
            ]
        };

        /// <summary>
        /// Список всех природных узлов древесины
        /// </summary>
        public static readonly ResourceNodeDefinition[] All =
        [
            ConiferousForest,
            BroadleafGrove,
            OrchardGrove,
            FloweringUnderstory,
            WetWoodland,
            AncientThicket
        ];
        #endregion
    }
}
