namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Руды металлов
    /// </summary>
    public enum TResourceRawMetals
    {
        /// <summary>
        /// Оловянная руда (касситерит)
        /// </summary>
        TinOre,

        /// <summary>
        /// Медная руда (малахит, халькопирит)
        /// </summary>
        CopperOre,

        /// <summary>
        /// Болотная железная руда (бурый железняк)
        /// </summary>
        BogIronOre,

        /// <summary>
        /// Магнитный железняк (магнетит)
        /// </summary>
        Magnetite,

        /// <summary>
        /// Свинцово-цинковая руда (галенит и сфалерит)
        /// </summary>
        LeadZincOre,

        /// <summary>
        /// Серебряная руда (аргентит)
        /// </summary>
        SilverOre,

        /// <summary>
        /// Золотоносный кварц
        /// </summary>
        GoldBearingQuartz,

        /// <summary>
        /// Самородный песок
        /// </summary>
        NativeSand,

        /// <summary>
        /// Кровавый железняк (гематит)
        /// </summary>
        Hematite,

        /// <summary>
        /// Мифриловая руда (сиенит)
        /// </summary>
        MithrilOre,

        /// <summary>
        /// Адамантиновая руда (чёрный камень)
        /// </summary>
        AdamantineOre,

        /// <summary>
        /// Орихалковая руда (солнечная медь)
        /// </summary>
        OrichalcumOre,

        /// <summary>
        /// Небесное железо (магнитная руда Голгарда)
        /// </summary>
        CelestialIron,

        /// <summary>
        /// Астральная руда (эфирный кристаллит)
        /// </summary>
        AstralOre
    }

    /// <summary>
    /// Определение руды металлов
    /// </summary>
    public class ResourceRawMetalDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип руды
        /// </summary>
        public TResourceRawMetals Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения всех руд металлов
    /// </summary>
    public static class ResourceRawMetalDefinitions
    {
        #region Fields
        /// <summary>
        /// Оловянная руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition TinOre = new()
        {
            Type = TResourceRawMetals.TinOre,
            Id = nameof(TResourceRawMetals.TinOre),
            Name = "Оловянная руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Тяжёлая тёмно-бурая галька, часто находимая при промывке речного песка"
            ],
            Properties =
            [
                new("Минерал", "Касситерит"),
                new("Результат переработки", "Оловянный слиток"),
                new("Где встречается", "Речные наносы равнины Эхоби, долины Вестермана и ручьи лесов Галфальд"),
                new("Инструмент для добычи", "Кирка(1)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "1")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1
            ]
        };

        /// <summary>
        /// Медная руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition CopperOre = new()
        {
            Type = TResourceRawMetals.CopperOre,
            Id = nameof(TResourceRawMetals.CopperOre),
            Name = "Медная руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Мягкая порода с характерными зеленоватыми или золотистыми прожилками, выходящая на склоны холмов"
            ],
            Properties =
            [
                new("Минерал", "Малахит, Халькопирит"),
                new("Результат переработки", "Медный слиток"),
                new("Где встречается", "Предгорья Красных гор, отроги Баракзига и Гримтира, в виде самородков и поверхностных жил в предгорьях и каменных отрогах"),
                new("Инструмент для добычи", "Кирка(2)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "1")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1
            ]
        };

        /// <summary>
        /// Болотная железная руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition BogIronOre = new()
        {
            Type = TResourceRawMetals.BogIronOre,
            Id = nameof(TResourceRawMetals.BogIronOre),
            Name = "Болотная железная руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Пористые ржавые комья, образующиеся на дне торфяников, болот и лесных озёр"
            ],
            Properties =
            [
                new("Минерал", "Бурый железняк"),
                new("Результат переработки", "Кричное железо"),
                new("Где встречается", "Окраины болот Нар'тусс, топи Янакучи, низины залива Хазанар и северные торфяники"),
                new("Инструмент для добычи", "Лопата")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "1")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1
            ]
        };

        /// <summary>
        /// Магнитный железняк
        /// </summary>
        public static readonly ResourceRawMetalDefinition Magnetite = new()
        {
            Type = TResourceRawMetals.Magnetite,
            Id = nameof(TResourceRawMetals.Magnetite),
            Name = "Магнитный железняк",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Плотная чёрная руда с металлическим блеском, способная притягивать мелкие железные предметы"
            ],
            Properties =
            [
                new("Минерал", "Магнетит"),
                new("Результат переработки", "Слиток качественной стали"),
                new("Где встречается", "Глубокие шахты гор Гримтира, Баракзига и хребта Уаскаран"),
                new("Инструмент для добычи", "Кирка(3)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "2")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Свинцово-цинковая руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition LeadZincOre = new()
        {
            Type = TResourceRawMetals.LeadZincOre,
            Id = nameof(TResourceRawMetals.LeadZincOre),
            Name = "Свинцово-цинковая руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Тяжёлые свинцово-серые кубы (галенит) в соседстве с бурыми или желтоватыми кристаллами с жирным блеском (сфалерит)"
            ],
            Properties =
            [
                new("Минерал", "Галенит и Сфалерит"),
                new("Результат переработки", "Слиток свинца/Слиток цинка"),
                new("Где встречается", "Средние горизонты шахт трибов в Эрии и Триберии, прибрежные скалы Фергарии"),
                new("Инструмент для добычи", "Кирка(2)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "2")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1,
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Серебряная руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition SilverOre = new()
        {
            Type = TResourceRawMetals.SilverOre,
            Id = nameof(TResourceRawMetals.SilverOre),
            Name = "Серебряная руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Тёмно-серые прожилки в белых кварцевых породах, тускнеющие на воздухе"
            ],
            Properties =
            [
                new("Минерал", "Аргентит"),
                new("Результат переработки", "Серебряный слиток"),
                new("Где встречается", "Кварцевые жилы Северных гор, предгорья Красных гор и Уаскарана"),
                new("Инструмент для добычи", "Кирка(2)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "2")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1,
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Золотоносный кварц
        /// </summary>
        public static readonly ResourceRawMetalDefinition GoldBearingQuartz = new()
        {
            Type = TResourceRawMetals.GoldBearingQuartz,
            Id = nameof(TResourceRawMetals.GoldBearingQuartz),
            Name = "Золотоносный кварц",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Прожилки ярко-жёлтого металла в белом кварце"
            ],
            Properties =
            [
                new("Результат переработки", "Слиток золота"),
                new("Где встречается", "Реки Края Чайных Террас, россыпи саванны Ороккауа и жилы Баракзига"),
                new("Инструмент для добычи", "Кирка(2)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "2")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1,
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Самородный песок
        /// </summary>
        public static readonly ResourceRawMetalDefinition NativeSand = new()
        {
            Type = TResourceRawMetals.NativeSand,
            Id = nameof(TResourceRawMetals.NativeSand),
            Name = "Самородный песок",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Тяжёлые крупицы ярко-жёлтого металла в речных отложениях"
            ],
            Properties =
            [
                new("Результат переработки", "Слиток золота"),
                new("Инструмент для добычи", "Старательский лоток")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "2")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1,
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Кровавый железняк
        /// </summary>
        public static readonly ResourceRawMetalDefinition Hematite = new()
        {
            Type = TResourceRawMetals.Hematite,
            Id = nameof(TResourceRawMetals.Hematite),
            Name = "Кровавый железняк",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Тяжёлая тёмно-красная руда, окрашивающая воду при промывке в цвет крови"
            ],
            Properties =
            [
                new("Минерал", "Гематит"),
                new("Результат переработки", "Воронёная / Кровавая сталь"),
                new("Где встречается", "Недра Красных гор и нижние ярусы Баракзига"),
                new("Инструмент для добычи", "Кирка(3)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "3")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Мифриловая руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition MithrilOre = new()
        {
            Type = TResourceRawMetals.MithrilOre,
            Id = nameof(TResourceRawMetals.MithrilOre),
            Name = "Мифриловая руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Серебристо-голубые прожилки в тёмной породе, слабо светящиеся в ночи полной луны Сиены"
            ],
            Properties =
            [
                new("Минерал", "Сиенит"),
                new("Результат переработки", "Слиток лунного серебра (мифрила)"),
                new("Где встречается", "Высокогорные пещеры у залива Ундалар, глубокие скалы на востоке Анравии и северные утёсы Йорнмота"),
                new("Инструмент для добычи", "Адамантиновая кирка")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "4")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Адамантиновая руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition AdamantineOre = new()
        {
            Type = TResourceRawMetals.AdamantineOre,
            Id = nameof(TResourceRawMetals.AdamantineOre),
            Name = "Адамантиновая руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Сверхтвёрдая тёмно-фиолетовая порода, способная затупить обычную стальную кирку"
            ],
            Properties =
            [
                new("Минерал", "Чёрный камень"),
                new("Результат переработки", "Слиток адамантина / Токопроводящий булат"),
                new("Где встречается", "Дно Подземелий Креста (Баракзиг) и вулканические разломы хребта Уаскаран"),
                new("Инструмент для добычи", "Мифриловая кирка / Рунный клевец")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "4")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Орихалковая руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition OrichalcumOre = new()
        {
            Type = TResourceRawMetals.OrichalcumOre,
            Id = nameof(TResourceRawMetals.OrichalcumOre),
            Name = "Орихалковая руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Редкие золотисто-оранжевые кристаллы, тёплые на ощупь даже в лютый мороз и вбирающие свет Светила (Ока Творца)"
            ],
            Properties =
            [
                new("Минерал", "Солнечная медь"),
                new("Результат переработки", "Слиток орихалка"),
                new("Где встречается", "Древние руины в сердце пустыни Эстахар, котловина Каруака и солнечные пики Уаскарана"),
                new("Инструмент для добычи", "Кирка(3)")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "4")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Небесное железо
        /// </summary>
        public static readonly ResourceRawMetalDefinition CelestialIron = new()
        {
            Type = TResourceRawMetals.CelestialIron,
            Id = nameof(TResourceRawMetals.CelestialIron),
            Name = "Небесное железо",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Оплавленные тёмно-серые глыбы с ярко-серыми вкраплениями, рождённые ударом сил Великого Хаоса в эпоху Распыления"
            ],
            Properties =
            [
                new("Минерал", "Магнитная руда Голгарда"),
                new("Результат переработки", "Слиток небесной стали"),
                new("Где встречается", "Кратеры и острые скалы в центре аномальной Пустоши Голгард (Шрам Эфира) в Триберии"),
                new("Инструмент для добычи", "Рунный резонатор / Кирка из мифрило-адамантинового сплава")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "5")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Астральная руда
        /// </summary>
        public static readonly ResourceRawMetalDefinition AstralOre = new()
        {
            Type = TResourceRawMetals.AstralOre,
            Id = nameof(TResourceRawMetals.AstralOre),
            Name = "Астральная руда",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Полупрозрачные радужные друзы, растущие в местах истончения границ между Астральным, Физическим и Ментальным мирами"
            ],
            Properties =
            [
                new("Минерал", "Эфирный кристаллит"),
                new("Результат переработки", "Эфирный металл / Осколки сфер"),
                new("Где встречается", "Дно чёрного озера Ашлетеас в Пустоши Кальдрас, затонувшие святилища болот Нар'тусс и обсидиановые гроты мыса Ашур"),
                new("Инструмент для добычи", "Эфирный сифон / Мифриловая кирка с рунами привязки")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "5")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Список всех руд металлов
        /// </summary>
        public static readonly ResourceRawMetalDefinition[] All =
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
