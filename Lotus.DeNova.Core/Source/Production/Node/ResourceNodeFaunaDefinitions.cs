namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Статический класс для определения природных узлов животного мира
    /// </summary>
    public static class ResourceNodeFaunaDefinitions
    {
        #region Fields
        /// <summary>
        /// Охотничьи угодья / Звериные тропы
        /// </summary>
        public static readonly ResourceNodeDefinition HuntingGrounds = new()
        {
            Id = "HuntingGrounds",
            Name = "Охотничьи угодья / Звериные тропы",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawFaunaDefinitions.Hunting
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.HuntWorks1,
                ConstructionNodeDefinitions.HuntWorks2
            ]
        };

        /// <summary>
        /// Пушной промысел
        /// </summary>
        public static readonly ResourceNodeDefinition FurTrapping = new()
        {
            Id = "FurTrapping",
            Name = "Пушной промысел",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawFaunaDefinitions.Fur
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.HuntWorks1,
                ConstructionNodeDefinitions.HuntWorks2
            ]
        };

        /// <summary>
        /// Пастбище / Загон
        /// </summary>
        public static readonly ResourceNodeDefinition Pasture = new()
        {
            Id = "Pasture",
            Name = "Пастбище / Загон",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawFaunaDefinitions.LivestockItems
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.PastureWorks1,
                ConstructionNodeDefinitions.PastureWorks2
            ]
        };

        /// <summary>
        /// Логово монстров / Альфа-хищников
        /// </summary>
        public static readonly ResourceNodeDefinition MonsterDen = new()
        {
            Id = "MonsterDen",
            Name = "Логово монстров / Альфа-хищников",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawFaunaDefinitions.Trophy
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.MonsterHunt1,
                ConstructionNodeDefinitions.MonsterHunt2
            ]
        };

        /// <summary>
        /// Паучье логово / Коконы в чаще
        /// </summary>
        public static readonly ResourceNodeDefinition SpiderLair = new()
        {
            Id = "SpiderLair",
            Name = "Паучье логово / Коконы в чаще",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawFaunaDefinitions.Arachnid
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.SpiderWorks1,
                ConstructionNodeDefinitions.SpiderWorks2
            ]
        };

        /// <summary>
        /// Пасека / Дикие борти
        /// </summary>
        public static readonly ResourceNodeDefinition Apiary = new()
        {
            Id = "Apiary",
            Name = "Пасека / Дикие борти",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawFaunaDefinitions.Apiculture
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Apiary1,
                ConstructionNodeDefinitions.Apiary2
            ]
        };

        /// <summary>
        /// Подземная кладка / Хитиновые норы
        /// </summary>
        public static readonly ResourceNodeDefinition ChitinBurrows = new()
        {
            Id = "ChitinBurrows",
            Name = "Подземная кладка / Хитиновые норы",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ..ResourceRawFaunaDefinitions.Chitinous
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.MushroomCave1,
                ConstructionNodeDefinitions.MushroomCave2
            ]
        };

        /// <summary>
        /// Список узлов животного мира
        /// </summary>
        public static readonly ResourceNodeDefinition[] All =
        [
            HuntingGrounds,
            FurTrapping,
            Pasture,
            MonsterDen,
            SpiderLair,
            Apiary,
            ChitinBurrows
        ];
        #endregion
    }
}
