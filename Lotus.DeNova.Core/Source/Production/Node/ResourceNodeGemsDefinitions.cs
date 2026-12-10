namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Статический класс для определения природных узлов драгоценных камней
    /// </summary>
    public static class ResourceNodeGemsDefinitions
    {
        #region Fields
        /// <summary>
        /// Янтарная россыпь
        /// </summary>
        public static readonly ResourceNodeDefinition Amber = new()
        {
            Id = nameof(TResourceRawGems.Amber),
            Name = "Янтарная россыпь",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawGemDefinitions.Amber
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.PlacerWorks1,
                ConstructionNodeDefinitions.PlacerWorks2
            ]
        };

        /// <summary>
        /// Жемчужные отмели
        /// </summary>
        public static readonly ResourceNodeDefinition RiverPearl = new()
        {
            Id = nameof(TResourceRawGems.RiverPearl),
            Name = "Жемчужные отмели",
            Type = TResourceDepositType.Living,
            RawItems =
            [
                ResourceRawGemDefinitions.RiverPearl
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.PlacerWorks1,
                ConstructionNodeDefinitions.PlacerWorks2,
                ConstructionNodeDefinitions.PlacerWorks3
            ]
        };

        /// <summary>
        /// Агатовая россыпь
        /// </summary>
        public static readonly ResourceNodeDefinition Agate = new()
        {
            Id = nameof(TResourceRawGems.Agate),
            Name = "Агатовая россыпь",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawGemDefinitions.Agate
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.OpenIncision2,
                ConstructionNodeDefinitions.Quarry1
            ]
        };

        /// <summary>
        /// Жеода горного хрусталя
        /// </summary>
        public static readonly ResourceNodeDefinition RockCrystal = new()
        {
            Id = nameof(TResourceRawGems.RockCrystal),
            Name = "Жеода горного хрусталя",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.RockCrystal
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.Quarry3,
                ConstructionNodeDefinitions.ShallowShaft2
            ]
        };

        /// <summary>
        /// Гранатовая жила
        /// </summary>
        public static readonly ResourceNodeDefinition Garnet = new()
        {
            Id = nameof(TResourceRawGems.Garnet),
            Name = "Гранатовая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.Garnet
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3
            ]
        };

        /// <summary>
        /// Аметистовая жеода
        /// </summary>
        public static readonly ResourceNodeDefinition Amethyst = new()
        {
            Id = nameof(TResourceRawGems.Amethyst),
            Name = "Аметистовая жеода",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.Amethyst
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.Quarry3,
                ConstructionNodeDefinitions.ShallowShaft2
            ]
        };

        /// <summary>
        /// Корундовая жила
        /// </summary>
        public static readonly ResourceNodeDefinition Corundum = new()
        {
            Id = "Corundum",
            Name = "Корундовая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.Ruby,
                ResourceRawGemDefinitions.Sapphire
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine1,
                ConstructionNodeDefinitions.FortifiedMine2,
                ConstructionNodeDefinitions.DeepBorehole1
            ]
        };

        /// <summary>
        /// Берилловая жила
        /// </summary>
        public static readonly ResourceNodeDefinition Emerald = new()
        {
            Id = nameof(TResourceRawGems.Emerald),
            Name = "Берилловая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.Emerald
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine1,
                ConstructionNodeDefinitions.FortifiedMine2,
                ConstructionNodeDefinitions.Quarry3
            ]
        };

        /// <summary>
        /// Глубинная алмазная жила
        /// </summary>
        public static readonly ResourceNodeDefinition Diamond = new()
        {
            Id = nameof(TResourceRawGems.Diamond),
            Name = "Глубинная алмазная жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.Diamond
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine2,
                ConstructionNodeDefinitions.FortifiedMine3,
                ConstructionNodeDefinitions.DeepBorehole2,
                ConstructionNodeDefinitions.DeepBorehole3
            ]
        };

        /// <summary>
        /// Опаловая жила
        /// </summary>
        public static readonly ResourceNodeDefinition BlackOpal = new()
        {
            Id = nameof(TResourceRawGems.BlackOpal),
            Name = "Опаловая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.BlackOpal
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine2,
                ConstructionNodeDefinitions.FortifiedMine3,
                ConstructionNodeDefinitions.DeepBorehole2
            ]
        };

        /// <summary>
        /// Парная жила дня и ночи
        /// </summary>
        public static readonly ResourceNodeDefinition Moonstone = new()
        {
            Id = nameof(TResourceRawGems.Moonstone),
            Name = "Парная жила дня и ночи",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawGemDefinitions.Moonstone,
                ResourceRawGemDefinitions.Sunstone
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine2,
                ConstructionNodeDefinitions.FortifiedMine3,
                ConstructionNodeDefinitions.DeepBorehole1
            ]
        };

        /// <summary>
        /// Драконий разлом
        /// </summary>
        public static readonly ResourceNodeDefinition DragonsTear = new()
        {
            Id = nameof(TResourceRawGems.DragonsTear),
            Name = "Драконий разлом",
            Type = TResourceDepositType.Anomaly,
            RawItems =
            [
                ResourceRawGemDefinitions.DragonsTear
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.DeepBorehole3,
                ConstructionNodeDefinitions.SkyfallWorks1,
                ConstructionNodeDefinitions.SkyfallWorks2
            ]
        };

        /// <summary>
        /// Звёздный разлом
        /// </summary>
        public static readonly ResourceNodeDefinition StarSapphire = new()
        {
            Id = nameof(TResourceRawGems.StarSapphire),
            Name = "Звёздный разлом",
            Type = TResourceDepositType.Anomaly,
            RawItems =
            [
                ResourceRawGemDefinitions.StarSapphire
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.VeilWorks1,
                ConstructionNodeDefinitions.VeilWorks2,
                ConstructionNodeDefinitions.DeepBorehole3
            ]
        };

        /// <summary>
        /// Список всех природных узлов драгоценных камней
        /// </summary>
        /// <remarks>
        /// Философский кристалл синтетический и на карте не встречается.
        /// </remarks>
        public static readonly ResourceNodeDefinition[] All =
        [
            Amber,
            RiverPearl,
            Agate,
            RockCrystal,
            Garnet,
            Amethyst,
            Corundum,
            Emerald,
            Diamond,
            BlackOpal,
            Moonstone,
            DragonsTear,
            StarSapphire
        ];
        #endregion
    }
}
