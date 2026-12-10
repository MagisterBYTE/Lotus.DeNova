namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Металлические материалы (слитки и побочные продукты плавки)
    /// </summary>
    public enum TResourceMaterialMetals
    {
        /// <summary>
        /// Оловянный слиток
        /// </summary>
        TinIngot,

        /// <summary>
        /// Медный слиток
        /// </summary>
        CopperIngot,

        /// <summary>
        /// Бронзовый слиток
        /// </summary>
        BronzeIngot,

        /// <summary>
        /// Кричное железо
        /// </summary>
        BloomIron,

        /// <summary>
        /// Слиток качественной стали
        /// </summary>
        SteelIngot,

        /// <summary>
        /// Слиток свинца
        /// </summary>
        LeadIngot,

        /// <summary>
        /// Слиток цинка
        /// </summary>
        ZincIngot,

        /// <summary>
        /// Латунный слиток
        /// </summary>
        BrassIngot,

        /// <summary>
        /// Серебряный слиток
        /// </summary>
        SilverIngot,

        /// <summary>
        /// Золотой слиток
        /// </summary>
        GoldIngot,

        /// <summary>
        /// Кровавая / воронёная сталь
        /// </summary>
        BloodSteel,

        /// <summary>
        /// Слиток мифрила (лунное серебро)
        /// </summary>
        MithrilIngot,

        /// <summary>
        /// Слиток адамантина
        /// </summary>
        AdamantineIngot,

        /// <summary>
        /// Токопроводящий булат
        /// </summary>
        ConductiveBulat,

        /// <summary>
        /// Слиток орихалка
        /// </summary>
        OrichalcumIngot,

        /// <summary>
        /// Слиток небесной стали
        /// </summary>
        CelestialSteel,

        /// <summary>
        /// Эфирный металл
        /// </summary>
        EtherMetal,

        /// <summary>
        /// Шлак
        /// </summary>
        Slag
    }

    /// <summary>
    /// Определение металлического материала
    /// </summary>
    public class ResourceMaterialMetalDefinition : ResourceMaterialDefinition
    {
        /// <summary>
        /// Тип металлического материала
        /// </summary>
        public TResourceMaterialMetals Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения металлических материалов
    /// </summary>
    public static class ResourceMaterialMetalDefinitions
    {
        #region Fields
        /// <summary>
        /// Оловянный слиток
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition TinIngot = new()
        {
            Type = TResourceMaterialMetals.TinIngot,
            Id = nameof(TResourceMaterialMetals.TinIngot),
            Name = "Оловянный слиток",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Мягкий серебристый слиток; основа бронзы и пайки"
            ],
            Properties =
            [
                new("Вход", "Оловянная руда + топливо + простой флюс"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Бронза, пайка деталей")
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
        /// Медный слиток
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition CopperIngot = new()
        {
            Type = TResourceMaterialMetals.CopperIngot,
            Id = nameof(TResourceMaterialMetals.CopperIngot),
            Name = "Медный слиток",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Красноватый слиток: проводник волн Радио, основа бронзы и латуни"
            ],
            Properties =
            [
                new("Вход", "Медная руда + топливо + простой флюс"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Катушки, маяки, проволока, сплавы")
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
        /// Бронзовый слиток
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition BronzeIngot = new()
        {
            Type = TResourceMaterialMetals.BronzeIngot,
            Id = nameof(TResourceMaterialMetals.BronzeIngot),
            Name = "Бронзовый слиток",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Сплав меди и олова: твёрже чистой меди, основа раннего оружия и инструментов"
            ],
            Properties =
            [
                new("Вход", "Медный слиток + оловянный слиток"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Оружие ополчения, топоры, скобы")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "1-2")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1
            ]
        };

        /// <summary>
        /// Кричное железо
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition BloomIron = new()
        {
            Type = TResourceMaterialMetals.BloomIron,
            Id = nameof(TResourceMaterialMetals.BloomIron),
            Name = "Кричное железо",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Пористое железо из болотной руды: дёшево, быстро изнашивается"
            ],
            Properties =
            [
                new("Вход", "Болотная железная руда + торф / дрова + простой флюс"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Гвозди, подковы, скобы, дешёвое оружие")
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
        /// Слиток качественной стали
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition SteelIngot = new()
        {
            Type = TResourceMaterialMetals.SteelIngot,
            Id = nameof(TResourceMaterialMetals.SteelIngot),
            Name = "Слиток качественной стали",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Закаливаемая сталь из магнетита на каменном угле с известняковым флюсом"
            ],
            Properties =
            [
                new("Вход", "Магнитный железняк + каменный уголь + известняк"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Мечи, латы, пружины, арбалетные дуги")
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
        /// Слиток свинца
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition LeadIngot = new()
        {
            Type = TResourceMaterialMetals.LeadIngot,
            Id = nameof(TResourceMaterialMetals.LeadIngot),
            Name = "Слиток свинца",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Тяжёлый слиток: экранирует излучение радиокамней"
            ],
            Properties =
            [
                new("Вход", "Свинцово-цинковая руда + топливо + флюс"),
                new("Побочный выход", "Шлак; попутно цинк"),
                new("Применение", "Контейнеры для радиокамней, экраны лабораторий")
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
        /// Слиток цинка
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition ZincIngot = new()
        {
            Type = TResourceMaterialMetals.ZincIngot,
            Id = nameof(TResourceMaterialMetals.ZincIngot),
            Name = "Слиток цинка",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Цинк из сфалерита: защита сплавов от коррозии, основа латуни"
            ],
            Properties =
            [
                new("Вход", "Свинцово-цинковая руда + топливо + флюс"),
                new("Побочный выход", "Шлак; попутно свинец"),
                new("Применение", "Латунь, антикоррозионные покрытия")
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
        /// Латунный слиток
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition BrassIngot = new()
        {
            Type = TResourceMaterialMetals.BrassIngot,
            Id = nameof(TResourceMaterialMetals.BrassIngot),
            Name = "Латунный слиток",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Сплав меди и цинка: шестерни, втулки, низкое трение"
            ],
            Properties =
            [
                new("Вход", "Медный слиток + слиток цинка"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Механика, шестерни, фурнитура")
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
        /// Серебряный слиток
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition SilverIngot = new()
        {
            Type = TResourceMaterialMetals.SilverIngot,
            Id = nameof(TResourceMaterialMetals.SilverIngot),
            Name = "Серебряный слиток",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Чистый серебряный слиток: урон по нежити, оправы, алхимия"
            ],
            Properties =
            [
                new("Вход", "Серебряная руда + топливо + флюс"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Клинки против нежити, ювелирные оправы, катализатор")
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
        /// Золотой слиток
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition GoldIngot = new()
        {
            Type = TResourceMaterialMetals.GoldIngot,
            Id = nameof(TResourceMaterialMetals.GoldIngot),
            Name = "Золотой слиток",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Мягкий, не ржавеет; максимальная ёмкость для магии и рун"
            ],
            Properties =
            [
                new("Вход", "Золотоносный кварц / самородный песок + топливо"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Монеты, инкрустация, рунные цепи и талисманы")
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
        /// Кровавая сталь
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition BloodSteel = new()
        {
            Type = TResourceMaterialMetals.BloodSteel,
            Id = nameof(TResourceMaterialMetals.BloodSteel),
            Name = "Кровавая сталь",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Тяжёлая воронёная сталь из гематита: пробитие брони, усиление кровотечения"
            ],
            Properties =
            [
                new("Вход", "Кровавый железняк + каменный уголь + известняк"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Двуручные мечи, боевые молоты, осадные тараны")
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
        /// Слиток мифрила
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition MithrilIngot = new()
        {
            Type = TResourceMaterialMetals.MithrilIngot,
            Id = nameof(TResourceMaterialMetals.MithrilIngot),
            Name = "Слиток мифрила",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Лунное серебро: лёгкость и высокая скорость атаки"
            ],
            Properties =
            [
                new("Вход", "Мифриловая руда + уголь + вулканическая соль / катализатор"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Лёгкие доспехи, клинки эль'гоу, лунные талисманы")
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
        /// Слиток адамантина
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition AdamantineIngot = new()
        {
            Type = TResourceMaterialMetals.AdamantineIngot,
            Id = nameof(TResourceMaterialMetals.AdamantineIngot),
            Name = "Слиток адамантина",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Сверхтвёрдый слиток: непробиваемые латы и бронебойные болты"
            ],
            Properties =
            [
                new("Вход", "Адамантиновая руда + уголь + вулканическая соль / катализатор"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Латы, болты, инструменты мастера")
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
        /// Токопроводящий булат
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition ConductiveBulat = new()
        {
            Type = TResourceMaterialMetals.ConductiveBulat,
            Id = nameof(TResourceMaterialMetals.ConductiveBulat),
            Name = "Токопроводящий булат",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Особая выплавка адамантина: основа радиомечей и брони сфероидов"
            ],
            Properties =
            [
                new("Вход", "Адамантиновая руда + уголь + катализатор + рунная настройка"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Радиомечи, токопроводящая броня")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "4-5")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Слиток орихалка
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition OrichalcumIngot = new()
        {
            Type = TResourceMaterialMetals.OrichalcumIngot,
            Id = nameof(TResourceMaterialMetals.OrichalcumIngot),
            Name = "Слиток орихалка",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Солнечная медь: усиление Школы Света и рунических талисманов"
            ],
            Properties =
            [
                new("Вход", "Орихалковая руда + уголь + флюорит"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Храмовые доспехи, жезлы, ритуальные светильники")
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
        /// Слиток небесной стали
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition CelestialSteel = new()
        {
            Type = TResourceMaterialMetals.CelestialSteel,
            Id = nameof(TResourceMaterialMetals.CelestialSteel),
            Name = "Слиток небесной стали",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Звёздный металл Голгарда: глушит и разряжает приборы Радио"
            ],
            Properties =
            [
                new("Вход", "Небесное железо + уголь + флюорит / катализатор"),
                new("Побочный выход", "Шлак"),
                new("Применение", "Именные клинки, броня охотников на автоматонов")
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
        /// Эфирный металл
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition EtherMetal = new()
        {
            Type = TResourceMaterialMetals.EtherMetal,
            Id = nameof(TResourceMaterialMetals.EtherMetal),
            Name = "Эфирный металл",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Металл из астральной руды: ранит духов, сердца высших големов"
            ],
            Properties =
            [
                new("Вход", "Астральная руда + уголь + катализатор"),
                new("Побочный выход", "Осколки сфер / шлак"),
                new("Применение", "Сердца големов, реликвии, клинки против призраков")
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
        /// Шлак
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition Slag = new()
        {
            Type = TResourceMaterialMetals.Slag,
            Id = nameof(TResourceMaterialMetals.Slag),
            Name = "Шлак",
            Domain = TResourceRawDomain.Metals,
            Characteristics =
            [
                "Побочный продукт плавки: пустая порода, связанная флюсом"
            ],
            Properties =
            [
                new("Вход", "Попутно при любой выплавке"),
                new("Применение", "Отсыпка дорог, заполнение ям, дешёвый щебень")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "1")
            ],
            Constructions =
            [
                ConstructionMaterialDefinitions.SmeltingFurnace1,
                ConstructionMaterialDefinitions.SmeltingFurnace2
            ]
        };

        /// <summary>
        /// Все металлические материалы
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition[] All =
        [
            TinIngot,
            CopperIngot,
            BronzeIngot,
            BloomIron,
            SteelIngot,
            LeadIngot,
            ZincIngot,
            BrassIngot,
            SilverIngot,
            GoldIngot,
            BloodSteel,
            MithrilIngot,
            AdamantineIngot,
            ConductiveBulat,
            OrichalcumIngot,
            CelestialSteel,
            EtherMetal,
            Slag
        ];

        /// <summary>
        /// Базовые слитки (сыродутная печь)
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition[] Bloomery =
        [
            TinIngot,
            CopperIngot,
            BronzeIngot,
            BloomIron
        ];

        /// <summary>
        /// Слитки доменной печи и сплавы среднего круга
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition[] BlastFurnace =
        [
            SteelIngot,
            LeadIngot,
            ZincIngot,
            BrassIngot,
            SilverIngot,
            GoldIngot,
            BloodSteel
        ];

        /// <summary>
        /// Высшие и аномальные металлы
        /// </summary>
        public static readonly ResourceMaterialMetalDefinition[] Exotic =
        [
            MithrilIngot,
            AdamantineIngot,
            ConductiveBulat,
            OrichalcumIngot,
            CelestialSteel,
            EtherMetal
        ];
        #endregion
    }
}
