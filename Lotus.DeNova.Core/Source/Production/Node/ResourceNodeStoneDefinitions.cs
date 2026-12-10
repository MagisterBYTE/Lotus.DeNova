namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Статический класс для определения природных узлов камня и строительных пород
    /// </summary>
    public static class ResourceNodeStoneDefinitions
    {
        #region Fields
        /// <summary>
        /// Каменная осыпь
        /// </summary>
        public static readonly ResourceNodeDefinition StoneScree = new()
        {
            Id = "StoneScree",
            Name = "Каменная осыпь",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawStoneDefinitions.Cobble
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.OpenIncision2,
                ConstructionNodeDefinitions.Quarry1
            ]
        };

        /// <summary>
        /// Гранитный массив
        /// </summary>
        public static readonly ResourceNodeDefinition GraniteMassif = new()
        {
            Id = "GraniteMassif",
            Name = "Гранитный массив",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawStoneDefinitions.StoneMonolith
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry2,
                ConstructionNodeDefinitions.Quarry3,
                ConstructionNodeDefinitions.DeepBorehole1,
                ConstructionNodeDefinitions.DeepBorehole2,
                ConstructionNodeDefinitions.DeepBorehole3
            ]
        };

        /// <summary>
        /// Известняковый уступ
        /// </summary>
        public static readonly ResourceNodeDefinition LimestoneLedge = new()
        {
            Id = "LimestoneLedge",
            Name = "Известняковый уступ",
            Type = TResourceDepositType.Seam,
            RawItems =
            [
                ResourceRawStoneDefinitions.Limestone
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.OpenIncision2,
                ConstructionNodeDefinitions.Quarry1,
                ConstructionNodeDefinitions.Quarry2
            ]
        };

        /// <summary>
        /// Глиняный карьер
        /// </summary>
        public static readonly ResourceNodeDefinition ClayPit = new()
        {
            Id = "ClayPit",
            Name = "Глиняный карьер",
            Type = TResourceDepositType.Seam,
            RawItems =
            [
                ResourceRawStoneDefinitions.RawClay
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.Quarry1,
                ConstructionNodeDefinitions.Quarry2
            ]
        };

        /// <summary>
        /// Речная отмель
        /// </summary>
        public static readonly ResourceNodeDefinition RiverShoal = new()
        {
            Id = "RiverShoal",
            Name = "Речная отмель",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawStoneDefinitions.RiverSand
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.OpenIncision1,
                ConstructionNodeDefinitions.OpenIncision2,
                ConstructionNodeDefinitions.Quarry1
            ]
        };

        /// <summary>
        /// Мраморная жила
        /// </summary>
        public static readonly ResourceNodeDefinition MarbleVein = new()
        {
            Id = "MarbleVein",
            Name = "Мраморная жила",
            Type = TResourceDepositType.Vein,
            RawItems =
            [
                ResourceRawStoneDefinitions.Marble,
                ResourceRawStoneDefinitions.Gypsum
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.Quarry3,
                ConstructionNodeDefinitions.DeepBorehole1,
                ConstructionNodeDefinitions.DeepBorehole2
            ]
        };

        /// <summary>
        /// Залежи рунного ила
        /// </summary>
        public static readonly ResourceNodeDefinition RunicSilt = new()
        {
            Id = "RunicSilt",
            Name = "Залежи рунного ила",
            Type = TResourceDepositType.Placer,
            RawItems =
            [
                ResourceRawStoneDefinitions.GolemClay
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
        /// Кристаллитовый выход
        /// </summary>
        public static readonly ResourceNodeDefinition CrystalliteOutcrop = new()
        {
            Id = "CrystalliteOutcrop",
            Name = "Кристаллитовый выход",
            Type = TResourceDepositType.Anomaly,
            RawItems =
            [
                ResourceRawStoneDefinitions.Crystallite
            ],
            Constructions =
            [
                ConstructionNodeDefinitions.DeepBorehole2,
                ConstructionNodeDefinitions.DeepBorehole3,
                ConstructionNodeDefinitions.SkyfallWorks2
            ]
        };

        /// <summary>
        /// Список всех природных узлов камня и строительных пород
        /// </summary>
        public static readonly ResourceNodeDefinition[] All =
        [
            StoneScree,
            GraniteMassif,
            LimestoneLedge,
            ClayPit,
            RiverShoal,
            MarbleVein,
            RunicSilt,
            CrystalliteOutcrop
        ];
        #endregion
    }
}
