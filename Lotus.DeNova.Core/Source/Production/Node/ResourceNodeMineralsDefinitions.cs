namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Статический класс для определения природных узлов минералов
    /// </summary>
    public static class ResourceNodeMineralsDefinitions
    {
        #region Fields
        /// <summary>
        /// Торфяник
        /// </summary>
        public static readonly ResourceNodeDefinition Peat = new()
        {
            Id = nameof(TResourceRawMinerals.Peat),
            Name = "Торфяник",
            Type = TResourceDepositType.Seam,
            RawItems =
            [
                ResourceRawMineralDefinitions.Peat
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.SwampMine1,
                ConstructionNodeDefinitions.SwampMine2,
                ConstructionNodeDefinitions.SwampMine3,
                ConstructionNodeDefinitions.Quarry1
            ]
        };

        /// <summary>
        /// Угольный пласт
        /// </summary>
        public static readonly ResourceNodeDefinition Coal = new()
        {
            Id = nameof(TResourceRawMinerals.Coal),
            Name = "Угольный пласт",
            Type = TResourceDepositType.Seam,
            RawItems =
            [
                ResourceRawMineralDefinitions.Coal,
                ResourceRawMineralDefinitions.Pyrite
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3,
                ConstructionNodeDefinitions.FortifiedMine1
            ]
        };

        /// <summary>
        /// Соляной пласт
        /// </summary>
        public static readonly ResourceNodeDefinition RockSalt = new()
        {
            Id = nameof(TResourceRawMinerals.RockSalt),
            Name = "Соляной пласт",
            Type = TResourceDepositType.Seam,
            RawItems =
            [
                ResourceRawMineralDefinitions.RockSalt
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry1,
                ConstructionNodeDefinitions.SaltWorks1,
                ConstructionNodeDefinitions.SaltWorks2
            ]
        };

        /// <summary>
        /// Кварцевые наносы
        /// </summary>
        public static readonly ResourceNodeDefinition QuartzSand = new()
        {
            Id = nameof(TResourceRawMinerals.QuartzSand),
            Name = "Кварцевые наносы",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawMineralDefinitions.QuartzSand
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.OpenIncision2,
                ConstructionNodeDefinitions.Quarry2
            ]
        };

        /// <summary>
        /// Кварцевая жила
        /// </summary>
        public static readonly ResourceNodeDefinition CrystalQuartz = new()
        {
            Id = nameof(TResourceRawMinerals.CrystalQuartz),
            Name = "Кварцевая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMineralDefinitions.CrystalQuartz,
                ResourceRawMineralDefinitions.QuartzSand
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry3,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3
            ]
        };

        /// <summary>
        /// Обсидиановый разлом
        /// </summary>
        public static readonly ResourceNodeDefinition Obsidian = new()
        {
            Id = nameof(TResourceRawMinerals.Obsidian),
            Name = "Обсидиановый разлом",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMineralDefinitions.Obsidian
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3
            ]
        };

        /// <summary>
        /// Вкрапления пирита
        /// </summary>
        /// <remarks>
        /// Основной источник — побочный дроп при добыче железной руды и угля;
        /// отдельный узел редкий.
        /// </remarks>
        public static readonly ResourceNodeDefinition Pyrite = new()
        {
            Id = nameof(TResourceRawMinerals.Pyrite),
            Name = "Вкрапления пирита",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMineralDefinitions.Pyrite
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.ShallowShaft1,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.Quarry2
            ]
        };

        /// <summary>
        /// Выход киновари
        /// </summary>
        public static readonly ResourceNodeDefinition Cinnabar = new()
        {
            Id = nameof(TResourceRawMinerals.Cinnabar),
            Name = "Выход киновари",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMineralDefinitions.Cinnabar
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry1,
                ConstructionNodeDefinitions.ShallowShaft1,
                ConstructionNodeDefinitions.ShallowShaft2
            ]
        };

        /// <summary>
        /// Лазуритовая жила
        /// </summary>
        public static readonly ResourceNodeDefinition LapisLazuli = new()
        {
            Id = nameof(TResourceRawMinerals.LapisLazuli),
            Name = "Лазуритовая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMineralDefinitions.LapisLazuli
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3,
                ConstructionNodeDefinitions.FortifiedMine1
            ]
        };

        /// <summary>
        /// Малахитовая жила
        /// </summary>
        public static readonly ResourceNodeDefinition Malachite = new()
        {
            Id = nameof(TResourceRawMinerals.Malachite),
            Name = "Малахитовая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMineralDefinitions.Malachite
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.ShallowShaft1,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.Quarry2
            ]
        };

        /// <summary>
        /// Залежи охры
        /// </summary>
        public static readonly ResourceNodeDefinition Ochre = new()
        {
            Id = nameof(TResourceRawMinerals.Ochre),
            Name = "Залежи охры",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawMineralDefinitions.Ochre
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.OpenIncision2,
                ConstructionNodeDefinitions.Quarry1
            ]
        };

        /// <summary>
        /// Флюоритовая жила
        /// </summary>
        public static readonly ResourceNodeDefinition Fluorite = new()
        {
            Id = nameof(TResourceRawMinerals.Fluorite),
            Name = "Флюоритовая жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawMineralDefinitions.Fluorite
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.ShallowShaft2,
                ConstructionNodeDefinitions.ShallowShaft3,
                ConstructionNodeDefinitions.FortifiedMine1
            ]
        };

        /// <summary>
        /// Список всех природных узлов минералов
        /// </summary>
        public static readonly ResourceNodeDefinition[] All =
        [
            Peat,
            Coal,
            RockSalt,
            QuartzSand,
            CrystalQuartz,
            Obsidian,
            Pyrite,
            Cinnabar,
            LapisLazuli,
            Malachite,
            Ochre,
            Fluorite
        ];
        #endregion
    }
}
