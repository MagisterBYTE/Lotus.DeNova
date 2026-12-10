namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Побочные ресурсы леса (сбор / промысел без обязательной вырубки)
    /// </summary>
    public enum TResourceRawForestByproducts
    {
        /// <summary>
        /// Живица (смола)
        /// </summary>
        Resin,

        /// <summary>
        /// Сосновая хвоя
        /// </summary>
        PineNeedles,

        /// <summary>
        /// Кедровый орех
        /// </summary>
        CedarNuts,

        /// <summary>
        /// Дубовая кора
        /// </summary>
        OakBark,

        /// <summary>
        /// Береста
        /// </summary>
        BirchBark,

        /// <summary>
        /// Берёзовый сок
        /// </summary>
        BirchSap,

        /// <summary>
        /// Дикий мёд
        /// </summary>
        WildHoney,

        /// <summary>
        /// Пчелиный воск (дикий)
        /// </summary>
        Beeswax,

        /// <summary>
        /// Лоза
        /// </summary>
        Vine,

        /// <summary>
        /// Лыко
        /// </summary>
        Bast,

        /// <summary>
        /// Камыш
        /// </summary>
        Reed,

        /// <summary>
        /// Мох-сфагнум
        /// </summary>
        Sphagnum,

        /// <summary>
        /// Редкие лесные грибы
        /// </summary>
        RareForestMushrooms,

        /// <summary>
        /// Лекарственные / ядовитые травы чащи
        /// </summary>
        ThicketHerbs
    }

    /// <summary>
    /// Определение побочного ресурса леса
    /// </summary>
    public class ResourceRawForestByproductDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип побочного ресурса
        /// </summary>
        public TResourceRawForestByproducts Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения побочных ресурсов леса
    /// </summary>
    public static class ResourceRawForestByproductDefinitions
    {
        #region Fields
        /// <summary>
        /// Живица
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition Resin = new()
        {
            Type = TResourceRawForestByproducts.Resin,
            Id = nameof(TResourceRawForestByproducts.Resin),
            Name = "Живица",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Смола хвойных, собираемая подрубкой или скребками без валки ствола"
            ],
            Properties =
            [
                new("Результат переработки", "Дёготь / Скипидар"),
                new("Где встречается", "Хвойный бор"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Смазка осей, смоляные факелы, гидроизоляция")
            ]
        };

        /// <summary>
        /// Сосновая хвоя
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition PineNeedles = new()
        {
            Type = TResourceRawForestByproducts.PineNeedles,
            Id = nameof(TResourceRawForestByproducts.PineNeedles),
            Name = "Сосновая хвоя",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Свежие сосновые иглы; после выварки в щёлоке дают мягкое смолистое волокно"
            ],
            Properties =
            [
                new("Результат переработки", "Хвойное волокно / нити"),
                new("Где встречается", "Хвойный бор"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Тёплые носки, пояса, лечебная одежда для суставов")
            ]
        };

        /// <summary>
        /// Кедровый орех
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition CedarNuts = new()
        {
            Type = TResourceRawForestByproducts.CedarNuts,
            Id = nameof(TResourceRawForestByproducts.CedarNuts),
            Name = "Кедровый орех",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Орехи и попутная хвоя кедровых насаждений"
            ],
            Properties =
            [
                new("Результат переработки", "Масло / снедь"),
                new("Где встречается", "Хвойный бор"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Пища экспедиций, масло для алхимии и кухни")
            ]
        };

        /// <summary>
        /// Дубовая кора
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition OakBark = new()
        {
            Type = TResourceRawForestByproducts.OakBark,
            Id = nameof(TResourceRawForestByproducts.OakBark),
            Name = "Дубовая кора",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Кора дуба, богатая танинами, снимаемая без полной вырубки"
            ],
            Properties =
            [
                new("Результат переработки", "Дубильный экстракт (танин)"),
                new("Где встречается", "Дубрава"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Выделка кожи; без танина шкуры не станут бронёй")
            ]
        };

        /// <summary>
        /// Береста
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition BirchBark = new()
        {
            Type = TResourceRawForestByproducts.BirchBark,
            Id = nameof(TResourceRawForestByproducts.BirchBark),
            Name = "Береста",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Белая кора берёзы, снимаемая пластами"
            ],
            Properties =
            [
                new("Результат переработки", "Берестяные пластины"),
                new("Где встречается", "Дубрава / светлые рощи"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Дешёвая тара и свитки вместо пергамента на старте")
            ]
        };

        /// <summary>
        /// Берёзовый сок
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition BirchSap = new()
        {
            Type = TResourceRawForestByproducts.BirchSap,
            Id = nameof(TResourceRawForestByproducts.BirchSap),
            Name = "Берёзовый сок",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Весенний сок берёзы, собираемый подсочкой"
            ],
            Properties =
            [
                new("Результат переработки", "Сырец для браги / напитков"),
                new("Где встречается", "Дубрава"),
                new("Режим", "Промысел / Сбор (весна)"),
                new("Применение", "Брага и лёгкие напитки для лагерей")
            ]
        };

        /// <summary>
        /// Дикий мёд
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition WildHoney = new()
        {
            Type = TResourceRawForestByproducts.WildHoney,
            Id = nameof(TResourceRawForestByproducts.WildHoney),
            Name = "Дикий мёд",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Мёд из диких бортей в липовом и цветочном подлеске"
            ],
            Properties =
            [
                new("Результат переработки", "Патока / очищенный мёд"),
                new("Где встречается", "Цветочный подлесок"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Медовуха, консервация фруктов и ягод")
            ]
        };

        /// <summary>
        /// Пчелиный воск
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition Beeswax = new()
        {
            Type = TResourceRawForestByproducts.Beeswax,
            Id = nameof(TResourceRawForestByproducts.Beeswax),
            Name = "Пчелиный воск",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Воск диких бортей, попутный к меду"
            ],
            Properties =
            [
                new("Результат переработки", "Очищенный воск"),
                new("Где встречается", "Цветочный подлесок"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Свечи, печати договоров с ярлом, герметизация тары")
            ]
        };

        /// <summary>
        /// Лоза
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition Vine = new()
        {
            Type = TResourceRawForestByproducts.Vine,
            Id = nameof(TResourceRawForestByproducts.Vine),
            Name = "Лоза",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Гибкие побеги сырого леса для плетения"
            ],
            Properties =
            [
                new("Результат переработки", "Плетёные заготовки"),
                new("Где встречается", "Сырой лес"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Корзины и мешки — больше объём обоза")
            ]
        };

        /// <summary>
        /// Лыко
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition Bast = new()
        {
            Type = TResourceRawForestByproducts.Bast,
            Id = nameof(TResourceRawForestByproducts.Bast),
            Name = "Лыко",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Лыковое волокно с молодых стволов сырого леса"
            ],
            Properties =
            [
                new("Результат переработки", "Пенька / верёвки"),
                new("Где встречается", "Сырой лес"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Верёвки, лапти, грубая тара")
            ]
        };

        /// <summary>
        /// Камыш
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition Reed = new()
        {
            Type = TResourceRawForestByproducts.Reed,
            Id = nameof(TResourceRawForestByproducts.Reed),
            Name = "Камыш",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Стебли камыша с окраин сырого леса и топей"
            ],
            Properties =
            [
                new("Результат переработки", "Плетёные заготовки / кровля"),
                new("Где встречается", "Сырой лес"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Корзины, лёгкая кровля лагерей")
            ]
        };

        /// <summary>
        /// Мох-сфагнум
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition Sphagnum = new()
        {
            Type = TResourceRawForestByproducts.Sphagnum,
            Id = nameof(TResourceRawForestByproducts.Sphagnum),
            Name = "Мох-сфагнум",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Антисептический мох топей и сырого леса"
            ],
            Properties =
            [
                new("Результат переработки", "Перевязочные пакеты"),
                new("Где встречается", "Сырой лес / топи"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Лечение RPG-героев, набивка и уплотнение")
            ]
        };

        /// <summary>
        /// Редкие лесные грибы
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition RareForestMushrooms = new()
        {
            Type = TResourceRawForestByproducts.RareForestMushrooms,
            Id = nameof(TResourceRawForestByproducts.RareForestMushrooms),
            Name = "Редкие лесные грибы",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Редкие грибы древней чащи для алхимии"
            ],
            Properties =
            [
                new("Результат переработки", "Алхимическая вытяжка / настойка"),
                new("Где встречается", "Древняя чаща"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Зелья лечения, противоядия, яды для клинков")
            ]
        };

        /// <summary>
        /// Травы чащи
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition ThicketHerbs = new()
        {
            Type = TResourceRawForestByproducts.ThicketHerbs,
            Id = nameof(TResourceRawForestByproducts.ThicketHerbs),
            Name = "Травы чащи",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Лекарственные и ядовитые травы реликтового леса"
            ],
            Properties =
            [
                new("Результат переработки", "Вытяжки и эссенции"),
                new("Где встречается", "Древняя чаща"),
                new("Режим", "Промысел / Сбор"),
                new("Применение", "Зелья, антидоты, яды")
            ]
        };

        /// <summary>
        /// Список всех побочных ресурсов леса
        /// </summary>
        public static readonly ResourceRawForestByproductDefinition[] All =
        [
            Resin,
            PineNeedles,
            CedarNuts,
            OakBark,
            BirchBark,
            BirchSap,
            WildHoney,
            Beeswax,
            Vine,
            Bast,
            Reed,
            Sphagnum,
            RareForestMushrooms,
            ThicketHerbs
        ];
        #endregion
    }
}
