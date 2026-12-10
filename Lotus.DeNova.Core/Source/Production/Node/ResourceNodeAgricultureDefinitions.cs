namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Статический класс для определения природных узлов земледелия
    /// </summary>
    public static class ResourceNodeAgricultureDefinitions
    {
        #region Fields
        /// <summary>
        /// Пашня: зерновые
        /// </summary>
        public static readonly ResourceNodeDefinition GrainField = new()
        {
            Id = "GrainField",
            Name = "Пашня: зерновые",
            Type = TResourceDepositType.Field,
            RawItems =
            [
                ..ResourceRawAgricultureDefinitions.Grains
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FieldWorks1,
                ConstructionNodeDefinitions.FieldWorks2
            ]
        };

        /// <summary>
        /// Пашня: технические культуры
        /// </summary>
        public static readonly ResourceNodeDefinition TechnicalCropsField = new()
        {
            Id = "TechnicalCropsField",
            Name = "Пашня: технические культуры",
            Type = TResourceDepositType.Field,
            RawItems =
            [
                ..ResourceRawAgricultureDefinitions.Fibers
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FieldWorks1,
                ConstructionNodeDefinitions.FieldWorks2
            ]
        };

        /// <summary>
        /// Сады и хмельники
        /// </summary>
        public static readonly ResourceNodeDefinition OrchardAndHops = new()
        {
            Id = "OrchardAndHops",
            Name = "Сады и хмельники",
            Type = TResourceDepositType.Field,
            RawItems =
            [
                ..ResourceRawAgricultureDefinitions.Orchard
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FieldWorks1,
                ConstructionNodeDefinitions.FieldWorks2
            ]
        };

        /// <summary>
        /// Грибной грот
        /// </summary>
        public static readonly ResourceNodeDefinition MushroomGrotto = new()
        {
            Id = "MushroomGrotto",
            Name = "Грибной грот",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawAgricultureDefinitions.Fungi
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.MushroomCave1,
                ConstructionNodeDefinitions.MushroomCave2
            ]
        };

        /// <summary>
        /// Травяные угодья
        /// </summary>
        public static readonly ResourceNodeDefinition HerbMeadow = new()
        {
            Id = "HerbMeadow",
            Name = "Травяные угодья",
            Type = TResourceDepositType.Field,
            RawItems =
            [
                ..ResourceRawAgricultureDefinitions.Herbs
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FieldWorks1,
                ConstructionNodeDefinitions.ForestryWorks1
            ]
        };

        /// <summary>
        /// Список узлов земледелия
        /// </summary>
        public static readonly ResourceNodeDefinition[] All =
        [
            GrainField,
            TechnicalCropsField,
            OrchardAndHops,
            MushroomGrotto,
            HerbMeadow
        ];
        #endregion
    }
}
