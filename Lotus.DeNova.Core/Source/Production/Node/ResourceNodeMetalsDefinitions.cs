namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Статический класс для определения природных узлов металлов
    /// </summary>
    public static class ResourceNodeMetalsDefinition
    {
        #region Fields
        /// <summary>
        /// Оловянная россыпь
        /// </summary>
        public static readonly ResourceNodeDefinition TinOre = new()
        {
            Id = nameof(TResourceRawMetals.TinOre),
            Name = "Оловянная россыпь",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawMetalDefinitions.TinOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.ShallowShaft1,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.Quarry1
            ]
        };

        /// <summary>
        /// Медная жила
        /// </summary>
        public static readonly ResourceNodeDefinition CopperOre = new()
        {
            Id = nameof(TResourceRawMetals.CopperOre),
            Name = "Медная жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.CopperOre,
                ResourceRawMineralDefinitions.Malachite,
                ResourceRawGemDefinitions.Agate
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.ShallowShaft1,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.Quarry2
            ]
        };

        /// <summary>
        /// Россыпь болотной руды
        /// </summary>
        public static readonly ResourceNodeDefinition BogIronOre = new()
        {
            Id = nameof(TResourceRawMetals.BogIronOre),
            Name = "Россыпь болотной руды",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawMetalDefinitions.BogIronOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.SwampMine1,
                ConstructionNodeDefinitions.SwampMine2,
                ConstructionNodeDefinitions.SwampMine3
            ]
        };

        /// <summary>
        /// Жила магнитного железняка
        /// </summary>
        public static readonly ResourceNodeDefinition Magnetite = new()
        {
            Id = nameof(TResourceRawMetals.Magnetite),
            Name = "Жила магнитного железняка",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.Magnetite
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3,
                ConstructionNodeDefinitions.FortifiedMine1
            ]
        };

        /// <summary>
        /// Свинцово-цинковая жила
        /// </summary>
        public static readonly ResourceNodeDefinition LeadZincOre = new()
        {
            Id = nameof(TResourceRawMetals.LeadZincOre),
            Name = "Свинцово-цинковая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.LeadZincOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3,
                ConstructionNodeDefinitions.Quarry1
            ]
        };

        /// <summary>
        /// Серебряная жила
        /// </summary>
        public static readonly ResourceNodeDefinition SilverOre = new()
        {
            Id = nameof(TResourceRawMetals.SilverOre),
            Name = "Серебряная жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.SilverOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry1,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3
            ]
        };

        /// <summary>
        /// Золотоносная кварцевая жила
        /// </summary>
        public static readonly ResourceNodeDefinition GoldBearingQuartz = new()
        {
            Id = nameof(TResourceRawMetals.GoldBearingQuartz),
            Name = "Золотоносная кварцевая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.GoldBearingQuartz
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry1,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3
            ]
        };

        /// <summary>
        /// Золотоносная россыпь
        /// </summary>
        public static readonly ResourceNodeDefinition NativeSand = new()
        {
            Id = nameof(TResourceRawMetals.NativeSand),
            Name = "Золотоносная россыпь",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawMetalDefinitions.NativeSand
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.PlacerWorks1,
                ConstructionNodeDefinitions.PlacerWorks2,
                ConstructionNodeDefinitions.PlacerWorks3
            ]
        };

        /// <summary>
        /// Жила кровавого железняка
        /// </summary>
        public static readonly ResourceNodeDefinition Hematite = new()
        {
            Id = nameof(TResourceRawMetals.Hematite),
            Name = "Жила кровавого железняка",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.Hematite
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine2,
                ConstructionNodeDefinitions.FortifiedMine3,
                ConstructionNodeDefinitions.Quarry3
            ]
        };

        /// <summary>
        /// Мифриловая жила
        /// </summary>
        public static readonly ResourceNodeDefinition MithrilOre = new()
        {
            Id = nameof(TResourceRawMetals.MithrilOre),
            Name = "Мифриловая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.MithrilOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine3,
                ConstructionNodeDefinitions.Quarry3,
                ConstructionNodeDefinitions.DeepBorehole1
            ]
        };

        /// <summary>
        /// Адамантиновая жила
        /// </summary>
        public static readonly ResourceNodeDefinition AdamantineOre = new()
        {
            Id = nameof(TResourceRawMetals.AdamantineOre),
            Name = "Адамантиновая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.AdamantineOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine3,
                ConstructionNodeDefinitions.Quarry3,
                ConstructionNodeDefinitions.DeepBorehole2
            ]
        };

        /// <summary>
        /// Орихалковая жила
        /// </summary>
        public static readonly ResourceNodeDefinition OrichalcumOre = new()
        {
            Id = nameof(TResourceRawMetals.OrichalcumOre),
            Name = "Орихалковая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMetalDefinitions.OrichalcumOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.FortifiedMine2,
                ConstructionNodeDefinitions.FortifiedMine3,
                ConstructionNodeDefinitions.Quarry3
            ]
        };

        /// <summary>
        /// Кратер небесного железа
        /// </summary>
        public static readonly ResourceNodeDefinition CelestialIron = new()
        {
            Id = nameof(TResourceRawMetals.CelestialIron),
            Name = "Кратер небесного железа",
            Type = TResourceDepositType.Anomaly,
            RawItems =
            [
                ResourceRawMetalDefinitions.CelestialIron
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.SkyfallWorks1,
                ConstructionNodeDefinitions.SkyfallWorks2
            ]
        };

        /// <summary>
        /// Астральная аномалия
        /// </summary>
        public static readonly ResourceNodeDefinition AstralOre = new()
        {
            Id = nameof(TResourceRawMetals.AstralOre),
            Name = "Астральная аномалия",
            Type = TResourceDepositType.Anomaly,
            RawItems =
            [
                ResourceRawMetalDefinitions.AstralOre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.VeilWorks1,
                ConstructionNodeDefinitions.VeilWorks2
            ]
        };

        /// <summary>
        /// Список всех природных узлов металлов
        /// </summary>
        public static readonly ResourceNodeDefinition[] All =
        [
            TinOre,
            CopperOre,
            BogIronOre,
            Magnetite,
            LeadZincOre,
            SilverOre,
            GoldBearingQuartz,
            NativeSand,
            Hematite,
            MithrilOre,
            AdamantineOre,
            OrichalcumOre,
            CelestialIron,
            AstralOre
        ];
        #endregion
    }
}
