namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Подтип сельскохозяйственного сырья
    /// </summary>
    public enum TAgricultureSubkind
    {
        /// <summary>
        /// Зерновые
        /// </summary>
        Grains,

        /// <summary>
        /// Технические / прядильные культуры
        /// </summary>
        Fibers,

        /// <summary>
        /// Сады и хмельники
        /// </summary>
        Orchard,

        /// <summary>
        /// Грибы
        /// </summary>
        Fungi,

        /// <summary>
        /// Лекарственные и ядовитые травы
        /// </summary>
        Herbs
    }

    /// <summary>
    /// Сельскохозяйственное сырьё
    /// </summary>
    public enum TResourceRawAgriculture
    {
        // --- Grains ---
        /// <summary>
        /// Рожь
        /// </summary>
        Rye,

        /// <summary>
        /// Пшеница
        /// </summary>
        Wheat,

        /// <summary>
        /// Овёс
        /// </summary>
        Oats,

        /// <summary>
        /// Ячмень
        /// </summary>
        Barley,

        /// <summary>
        /// Солома
        /// </summary>
        Straw,

        // --- Fibers ---
        /// <summary>
        /// Лён
        /// </summary>
        Flax,

        /// <summary>
        /// Конопля
        /// </summary>
        Hemp,

        /// <summary>
        /// Крапива
        /// </summary>
        Nettle,

        /// <summary>
        /// Хлопчатник
        /// </summary>
        Cotton,

        /// <summary>
        /// Сизаль
        /// </summary>
        Sisal,

        // --- Orchard ---
        /// <summary>
        /// Яблоки
        /// </summary>
        Apples,

        /// <summary>
        /// Ягоды
        /// </summary>
        Berries,

        /// <summary>
        /// Хмель
        /// </summary>
        Hops,

        // --- Fungi ---
        /// <summary>
        /// Съедобные грибы
        /// </summary>
        EdibleMushrooms,

        /// <summary>
        /// Кровавый мухомор
        /// </summary>
        BloodFlyAgaric,

        /// <summary>
        /// Светящийся пещерный мох
        /// </summary>
        GlowingCaveMoss,

        /// <summary>
        /// Эфирный трюфель
        /// </summary>
        EtherTruffle,

        // --- Herbs ---
        /// <summary>
        /// Подорожник
        /// </summary>
        Plantain,

        /// <summary>
        /// Тысячелистник
        /// </summary>
        Yarrow,

        /// <summary>
        /// Мята
        /// </summary>
        Mint,

        /// <summary>
        /// Ромашка
        /// </summary>
        Chamomile,

        /// <summary>
        /// Вороний глаз
        /// </summary>
        CrowEye,

        /// <summary>
        /// Белена
        /// </summary>
        Henbane,

        /// <summary>
        /// Болотный багульник
        /// </summary>
        MarshRosemary,

        /// <summary>
        /// Клюква
        /// </summary>
        Cranberry,

        /// <summary>
        /// Женьшень
        /// </summary>
        Ginseng,

        /// <summary>
        /// Белладонна
        /// </summary>
        Belladonna,

        /// <summary>
        /// Аконит
        /// </summary>
        Aconite,

        /// <summary>
        /// Огнецвет
        /// </summary>
        Firebloom,

        /// <summary>
        /// Ледяная слеза
        /// </summary>
        IceTear,

        /// <summary>
        /// Кричащая мандрагора
        /// </summary>
        ScreamingMandrake,

        /// <summary>
        /// Лунная трава
        /// </summary>
        MoonHerb,

        /// <summary>
        /// Пепельный лотос
        /// </summary>
        AshLotus
    }

    /// <summary>
    /// Определение сельскохозяйственного сырья
    /// </summary>
    public class ResourceRawAgricultureDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип сырья
        /// </summary>
        public TResourceRawAgriculture Type { get; set; }

        /// <summary>
        /// Подтип (зерно, волокно, сад, грибы, травы)
        /// </summary>
        public TAgricultureSubkind Subkind { get; set; }
    }

    /// <summary>
    /// Статический класс для определения сельскохозяйственного сырья
    /// </summary>
    public static class ResourceRawAgricultureDefinitions
    {
        #region Fields
        #region Grains
        /// <summary>
        /// Рожь
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Rye = new()
        {
            Type = TResourceRawAgriculture.Rye,
            Subkind = TAgricultureSubkind.Grains,
            Id = nameof(TResourceRawAgriculture.Rye),
            Name = "Рожь",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Зерно плодородных равнин — основа дешёвого хлеба для рабочих"
            ],
            Properties =
            [
                new("Подтип", "Зерновые"),
                new("Результат переработки", "Мука"),
                new("Где встречается", "Пашня: зерновые"),
                new("Применение", "Хлеб / сухари")
            ],
            Skills =
            [
                new("Земледелие", "1-20")
            ]
        };

        /// <summary>
        /// Пшеница
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Wheat = new()
        {
            Type = TResourceRawAgriculture.Wheat,
            Subkind = TAgricultureSubkind.Grains,
            Id = nameof(TResourceRawAgriculture.Wheat),
            Name = "Пшеница",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Зерно плодородных равнин для муки и хлеба"
            ],
            Properties =
            [
                new("Подтип", "Зерновые"),
                new("Результат переработки", "Мука"),
                new("Где встречается", "Пашня: зерновые"),
                new("Применение", "Хлеб / сухари")
            ],
            Skills =
            [
                new("Земледелие", "1-20")
            ]
        };

        /// <summary>
        /// Овёс
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Oats = new()
        {
            Type = TResourceRawAgriculture.Oats,
            Subkind = TAgricultureSubkind.Grains,
            Id = nameof(TResourceRawAgriculture.Oats),
            Name = "Овёс",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Зерно и основа фуража для тяглового скота"
            ],
            Properties =
            [
                new("Подтип", "Зерновые"),
                new("Результат переработки", "Фураж / сено"),
                new("Где встречается", "Пашня: зерновые"),
                new("Применение", "Корм для волов и лошадей логистики")
            ],
            Skills =
            [
                new("Земледелие", "1-20")
            ]
        };

        /// <summary>
        /// Ячмень
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Barley = new()
        {
            Type = TResourceRawAgriculture.Barley,
            Subkind = TAgricultureSubkind.Grains,
            Id = nameof(TResourceRawAgriculture.Barley),
            Name = "Ячмень",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Зерно для солода и эля; также сеется у хмельников"
            ],
            Properties =
            [
                new("Подтип", "Зерновые"),
                new("Результат переработки", "Солод и сусло"),
                new("Где встречается", "Пашня: зерновые; сады и хмельники"),
                new("Применение", "Эль / пиво")
            ],
            Skills =
            [
                new("Земледелие", "1-40")
            ]
        };

        /// <summary>
        /// Солома
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Straw = new()
        {
            Type = TResourceRawAgriculture.Straw,
            Subkind = TAgricultureSubkind.Grains,
            Id = nameof(TResourceRawAgriculture.Straw),
            Name = "Солома",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Побочный продукт зерновой жатвы"
            ],
            Properties =
            [
                new("Подтип", "Зерновые"),
                new("Результат переработки", "Фураж / подстилка"),
                new("Где встречается", "Пашня: зерновые"),
                new("Применение", "Кровля хижин, подстилка, корм")
            ]
        };
        #endregion

        #region Fibers
        /// <summary>
        /// Лён
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Flax = new()
        {
            Type = TResourceRawAgriculture.Flax,
            Subkind = TAgricultureSubkind.Fibers,
            Id = nameof(TResourceRawAgriculture.Flax),
            Name = "Лён",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Стебли льна для гладкой дышащей ткани; в многослойной стёжке гасит удары"
            ],
            Properties =
            [
                new("Подтип", "Технические культуры / Fibers"),
                new("Тир", "2"),
                new("Результат переработки", "Льняное полотно / холст / льняное масло"),
                new("Где встречается", "Пашня: технические культуры"),
                new("Применение", "Гамбезоны, плащи следопытов, одежда горожан, олифа")
            ],
            Skills =
            [
                new("Земледелие/ткачество", "21-40")
            ]
        };

        /// <summary>
        /// Конопля
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Hemp = new()
        {
            Type = TResourceRawAgriculture.Hemp,
            Subkind = TAgricultureSubkind.Fibers,
            Id = nameof(TResourceRawAgriculture.Hemp),
            Name = "Конопля",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Прочные растительные волокна для грубых износостойких тканей"
            ],
            Properties =
            [
                new("Подтип", "Технические культуры / Fibers"),
                new("Тир", "1"),
                new("Результат переработки", "Пенька / верёвки / парусина / мешковина"),
                new("Где встречается", "Пашня: технические культуры; повсеместно"),
                new("Применение", "Канаты, сети, мешки, парусина, обмотки")
            ],
            Skills =
            [
                new("Земледелие/ткачество", "1-20")
            ]
        };

        /// <summary>
        /// Крапива
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Nettle = new()
        {
            Type = TResourceRawAgriculture.Nettle,
            Subkind = TAgricultureSubkind.Fibers,
            Id = nameof(TResourceRawAgriculture.Nettle),
            Name = "Крапива",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Дешёвые прочные волокна серо-бежевого цвета"
            ],
            Properties =
            [
                new("Подтип", "Технические культуры / Fibers"),
                new("Тир", "1"),
                new("Результат переработки", "Домотканый холст / мешковина"),
                new("Где встречается", "Опушки, пустыри; поля земледельца"),
                new("Применение", "Походные мешки, обмотки, простейшие рубахи")
            ],
            Skills =
            [
                new("Земледелие/ткачество", "1-20")
            ]
        };

        /// <summary>
        /// Хлопчатник
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Cotton = new()
        {
            Type = TResourceRawAgriculture.Cotton,
            Subkind = TAgricultureSubkind.Fibers,
            Id = nameof(TResourceRawAgriculture.Cotton),
            Name = "Хлопчатник",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Мягкое растительное волокно коробочек хлопчатника"
            ],
            Properties =
            [
                new("Подтип", "Технические культуры / Fibers"),
                new("Тир", "2"),
                new("Результат переработки", "Хлопчатая пряжа / тонкие ткани"),
                new("Где встречается", "Пашня: технические культуры (тёплые равнины)"),
                new("Применение", "Лёгкая одежда, набивка, тонкий холст")
            ],
            Skills =
            [
                new("Земледелие/ткачество", "21-40")
            ]
        };

        /// <summary>
        /// Сизаль
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Sisal = new()
        {
            Type = TResourceRawAgriculture.Sisal,
            Subkind = TAgricultureSubkind.Fibers,
            Id = nameof(TResourceRawAgriculture.Sisal),
            Name = "Сизаль",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Волокно из листьев агавы: очень грубое и сверхпрочное"
            ],
            Properties =
            [
                new("Подтип", "Технические культуры / Fibers"),
                new("Тир", "2"),
                new("Результат переработки", "Морские канаты / щётки"),
                new("Где встречается", "Пашня: технические культуры (сухие/тёплые клетки)"),
                new("Применение", "Сверхпрочные канаты, такелаж, грубые щётки")
            ],
            Skills =
            [
                new("Земледелие/ткачество", "21-40")
            ]
        };
        #endregion

        #region Orchard
        /// <summary>
        /// Яблоки
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Apples = new()
        {
            Type = TResourceRawAgriculture.Apples,
            Subkind = TAgricultureSubkind.Orchard,
            Id = nameof(TResourceRawAgriculture.Apples),
            Name = "Яблоки",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Плоды садов на холмах, защищённых от ветра"
            ],
            Properties =
            [
                new("Подтип", "Сады и хмельники"),
                new("Результат переработки", "Сухофрукты / сидр"),
                new("Где встречается", "Сады и хмельники"),
                new("Применение", "Сидр, дорожные пайки")
            ],
            Skills =
            [
                new("Земледелие", "1-40")
            ]
        };

        /// <summary>
        /// Ягоды
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Berries = new()
        {
            Type = TResourceRawAgriculture.Berries,
            Subkind = TAgricultureSubkind.Orchard,
            Id = nameof(TResourceRawAgriculture.Berries),
            Name = "Ягоды",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Садовые и опушечные ягоды для сушки и напитков"
            ],
            Properties =
            [
                new("Подтип", "Сады и хмельники"),
                new("Результат переработки", "Сухофрукты"),
                new("Где встречается", "Сады и хмельники"),
                new("Применение", "Дорожные пайки, варка напитков")
            ],
            Skills =
            [
                new("Земледелие", "1-20")
            ]
        };

        /// <summary>
        /// Хмель
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Hops = new()
        {
            Type = TResourceRawAgriculture.Hops,
            Subkind = TAgricultureSubkind.Orchard,
            Id = nameof(TResourceRawAgriculture.Hops),
            Name = "Хмель",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Шишки хмеля для эля и пива"
            ],
            Properties =
            [
                new("Подтип", "Сады и хмельники"),
                new("Результат переработки", "Сусло"),
                new("Где встречается", "Сады и хмельники"),
                new("Применение", "Эль / пиво — буст морали и добычи")
            ],
            Skills =
            [
                new("Земледелие", "21-40")
            ]
        };
        #endregion

        #region Fungi
        /// <summary>
        /// Съедобные грибы
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition EdibleMushrooms = new()
        {
            Type = TResourceRawAgriculture.EdibleMushrooms,
            Subkind = TAgricultureSubkind.Fungi,
            Id = nameof(TResourceRawAgriculture.EdibleMushrooms),
            Name = "Съедобные грибы",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Белые и прочие съедобные грибы пещерных ферм"
            ],
            Properties =
            [
                new("Подтип", "Грибы"),
                new("Результат переработки", "Сушёные грибы / грибная мука"),
                new("Где встречается", "Грибные гроты / подземные фермы"),
                new("Применение", "Корм для квамов, замена мясу")
            ]
        };

        /// <summary>
        /// Кровавый мухомор
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition BloodFlyAgaric = new()
        {
            Type = TResourceRawAgriculture.BloodFlyAgaric,
            Subkind = TAgricultureSubkind.Fungi,
            Id = nameof(TResourceRawAgriculture.BloodFlyAgaric),
            Name = "Кровавый мухомор",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Ярко-красный гриб с белыми пятнами у корней старых берёз и елей",
                "Стихия Огня; резко повышает силу и болевой порог ценой токсичности"
            ],
            Properties =
            [
                new("Подтип", "Грибы"),
                new("Минерал", "Берсерк-гриб"),
                new("Тир", "2"),
                new("Стихия", "Огонь"),
                new("Результат переработки", "Эликсир берсерка / боевые стимуляторы"),
                new("Где встречается", "Берёзовые и еловые рощи; грибные гроты")
            ],
            Skills =
            [
                new("Алхимия/травничество", "21-40")
            ]
        };

        /// <summary>
        /// Светящийся пещерный мох
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition GlowingCaveMoss = new()
        {
            Type = TResourceRawAgriculture.GlowingCaveMoss,
            Subkind = TAgricultureSubkind.Fungi,
            Id = nameof(TResourceRawAgriculture.GlowingCaveMoss),
            Name = "Светящийся пещерный мох",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Бирюзовый нарост на сырых стенах пещер, излучающий холодный свет"
            ],
            Properties =
            [
                new("Подтип", "Грибы"),
                new("Минерал", "Лунный лишайник"),
                new("Тир", "3"),
                new("Стихия", "Воздух / Вода"),
                new("Результат переработки", "Биолюминесцентная паста / зелье ночного зрения"),
                new("Где встречается", "Глубокие пещеры; грибные гроты"),
                new("Применение", "Светящиеся метки и факелы без дыма, эликсиры маны, чернила для рун")
            ],
            Skills =
            [
                new("Алхимия/травничество", "41-60")
            ]
        };

        /// <summary>
        /// Эфирный трюфель
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition EtherTruffle = new()
        {
            Type = TResourceRawAgriculture.EtherTruffle,
            Subkind = TAgricultureSubkind.Fungi,
            Id = nameof(TResourceRawAgriculture.EtherTruffle),
            Name = "Эфирный трюфель",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Редчайший подземный гриб на жилах эфирного кристаллита",
                "Концентрированная чистая мана в органической форме"
            ],
            Properties =
            [
                new("Подтип", "Грибы"),
                new("Минерал", "Кристаллический гриб"),
                new("Тир", "5"),
                new("Результат переработки", "Панацея / эликсир архимага / эссенция для големов"),
                new("Где встречается", "Эфирные разломы; глубокие грибные гроты")
            ],
            Skills =
            [
                new("Алхимия/травничество", "81-100")
            ]
        };
        #endregion

        #region Herbs
        /// <summary>
        /// Подорожник
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Plantain = new()
        {
            Type = TResourceRawAgriculture.Plantain,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Plantain),
            Name = "Подорожник",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Неприхотливая трава с плотными листьями; мягкое кровоостанавливающее действие"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "1"),
                new("Стихия", "Земля / Жизнь"),
                new("Результат переработки", "Базовые лечебные отвары, мази, бинты"),
                new("Где встречается", "Лесные опушки, вдоль дорог; аптекарский огород")
            ],
            Skills =
            [
                new("Алхимия/травничество", "1-20")
            ]
        };

        /// <summary>
        /// Тысячелистник
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Yarrow = new()
        {
            Type = TResourceRawAgriculture.Yarrow,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Yarrow),
            Name = "Тысячелистник",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Трава с мелкими белыми соцветиями; заживление без токсичности"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "1"),
                new("Стихия", "Земля / Жизнь"),
                new("Результат переработки", "Базовые лечебные отвары, мази, бинты"),
                new("Где встречается", "Лесные опушки, вдоль дорог; аптекарский огород")
            ],
            Skills =
            [
                new("Алхимия/травничество", "1-20")
            ]
        };

        /// <summary>
        /// Мята
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Mint = new()
        {
            Type = TResourceRawAgriculture.Mint,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Mint),
            Name = "Мята",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Ароматная полевая трава у ручьев; успокаивает и снимает усталость"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "1"),
                new("Стихия", "Вода / Воздух"),
                new("Результат переработки", "Зелье бодрости, отвары маны, снотворное"),
                new("Где встречается", "Берега ручьев, солнечные луга")
            ],
            Skills =
            [
                new("Алхимия/травничество", "1-20")
            ]
        };

        /// <summary>
        /// Ромашка
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Chamomile = new()
        {
            Type = TResourceRawAgriculture.Chamomile,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Chamomile),
            Name = "Ромашка",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Ароматные полевые цветы солнечных лугов (сон-трава)"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Сон-трава"),
                new("Тир", "1"),
                new("Стихия", "Вода / Воздух"),
                new("Результат переработки", "Зелье бодрости, отвары маны, снотворное"),
                new("Где встречается", "Солнечные луга; аптекарский огород")
            ],
            Skills =
            [
                new("Алхимия/травничество", "1-20")
            ]
        };

        /// <summary>
        /// Вороний глаз
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition CrowEye = new()
        {
            Type = TResourceRawAgriculture.CrowEye,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.CrowEye),
            Name = "Вороний глаз",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Ядовитое лесное растение с чёрными ягодами"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "1"),
                new("Стихия", "Земля / Тьма"),
                new("Результат переработки", "Слабые яды / сырьё для противоядий"),
                new("Где встречается", "Тёмный лес; травяные угодья")
            ],
            Skills =
            [
                new("Алхимия/травничество", "1-20")
            ]
        };

        /// <summary>
        /// Белена
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Henbane = new()
        {
            Type = TResourceRawAgriculture.Henbane,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Henbane),
            Name = "Белена",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Ядовитое растение с дурно пахнущими жёлтыми цветами"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "1"),
                new("Стихия", "Земля / Тьма"),
                new("Результат переработки", "Слабые яды / сырьё для противоядий"),
                new("Где встречается", "Тёмный лес; травяные угодья")
            ],
            Skills =
            [
                new("Алхимия/травничество", "1-20")
            ]
        };

        /// <summary>
        /// Болотный багульник
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition MarshRosemary = new()
        {
            Type = TResourceRawAgriculture.MarshRosemary,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.MarshRosemary),
            Name = "Болотный багульник",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Вечнозелёный кустарник с резким дурманящим запахом на мшистых кочках"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "2"),
                new("Стихия", "Вода"),
                new("Результат переработки", "Противоядия, согревающие настойки, растворители для дубления"),
                new("Где встречается", "Торфяные болота")
            ],
            Skills =
            [
                new("Алхимия/травничество", "21-40")
            ]
        };

        /// <summary>
        /// Клюква
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Cranberry = new()
        {
            Type = TResourceRawAgriculture.Cranberry,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Cranberry),
            Name = "Клюква",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Алые ягоды на мшистых кочках болот; очищает кровь и выводит яды"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "2"),
                new("Стихия", "Вода"),
                new("Результат переработки", "Противоядия, согревающие настойки"),
                new("Где встречается", "Торфяные болота, мшистые кочки")
            ],
            Skills =
            [
                new("Алхимия/травничество", "21-40")
            ]
        };

        /// <summary>
        /// Женьшень
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Ginseng = new()
        {
            Type = TResourceRawAgriculture.Ginseng,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Ginseng),
            Name = "Женьшень",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Редкий ветвистый корень, напоминающий фигурку человека"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Золотой корень"),
                new("Тир", "2"),
                new("Стихия", "Баланс всех стихий"),
                new("Результат переработки", "Концентрированные зелья лечения и выносливости"),
                new("Где встречается", "Глухие предгорья")
            ],
            Skills =
            [
                new("Алхимия/травничество", "21-40")
            ]
        };

        /// <summary>
        /// Белладонна
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Belladonna = new()
        {
            Type = TResourceRawAgriculture.Belladonna,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Belladonna),
            Name = "Белладонна",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Тёмно-фиолетовые цветы; сильнейшие нервно-паралитические алкалоиды"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Красавка"),
                new("Тир", "3"),
                new("Стихия", "Тьма"),
                new("Результат переработки", "Парализующие яды"),
                new("Где встречается", "Горные склоны, тенистые ущелья")
            ],
            Skills =
            [
                new("Алхимия/травничество", "41-60")
            ]
        };

        /// <summary>
        /// Аконит
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Aconite = new()
        {
            Type = TResourceRawAgriculture.Aconite,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Aconite),
            Name = "Аконит",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Тёмно-фиолетовые цветы горных склонов; смертельно опасен при передозировке"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Борец"),
                new("Тир", "3"),
                new("Стихия", "Тьма"),
                new("Результат переработки", "Парализующие яды, яд против оборотней"),
                new("Где встречается", "Горные склоны, тенистые ущелья")
            ],
            Skills =
            [
                new("Алхимия/травничество", "41-60")
            ]
        };

        /// <summary>
        /// Огнецвет
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition Firebloom = new()
        {
            Type = TResourceRawAgriculture.Firebloom,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.Firebloom),
            Name = "Огнецвет",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Алый бутон с лепестками-языками пламени у лавовых потоков"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Саламандров цвет"),
                new("Тир", "4"),
                new("Стихия", "Огонь"),
                new("Результат переработки", "Эликсир огнеупорности, греческий огонь, масло закалки"),
                new("Где встречается", "Лавовые потоки, гейзеры, вулканы")
            ],
            Skills =
            [
                new("Алхимия/травничество", "61-80")
            ]
        };

        /// <summary>
        /// Ледяная слеза
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition IceTear = new()
        {
            Type = TResourceRawAgriculture.IceTear,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.IceTear),
            Name = "Ледяная слеза",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Полупрозрачный голубой цветок сквозь вечную мерзлоту"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Снежный лотос"),
                new("Тир", "4"),
                new("Стихия", "Вода / Лёд"),
                new("Результат переработки", "Ледяные гранаты, зелья защиты от жара, стабилизаторы"),
                new("Где встречается", "Высокогорные ледники")
            ],
            Skills =
            [
                new("Алхимия/травничество", "61-80")
            ]
        };

        /// <summary>
        /// Кричащая мандрагора
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition ScreamingMandrake = new()
        {
            Type = TResourceRawAgriculture.ScreamingMandrake,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.ScreamingMandrake),
            Name = "Кричащая мандрагора",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Магический корень древних проклятых лесов; визжит при выкапывании"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Тир", "4"),
                new("Стихия", "Земля / Дух"),
                new("Результат переработки", "Эликсиры каменной кожи, зелья снятия проклятий, основа трансмутации"),
                new("Где встречается", "Древние проклятые леса / древние чащи"),
                new("Инструмент для добычи", "Затычки для ушей")
            ],
            Skills =
            [
                new("Алхимия/травничество", "61-80")
            ]
        };

        /// <summary>
        /// Лунная трава
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition MoonHerb = new()
        {
            Type = TResourceRawAgriculture.MoonHerb,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.MoonHerb),
            Name = "Лунная трава",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Серебристое растение полнолуния на древних алтарях; исчезает с рассветом"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Звездоцвет"),
                new("Тир", "5"),
                new("Стихия", "Воздух / Эфир"),
                new("Результат переработки", "Зелье невидимости, эликсир астрального шага, магическая пыль"),
                new("Где встречается", "Места силы; древние алтари в полнолуние")
            ],
            Skills =
            [
                new("Алхимия/травничество", "81-100")
            ]
        };

        /// <summary>
        /// Пепельный лотос
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition AshLotus = new()
        {
            Type = TResourceRawAgriculture.AshLotus,
            Subkind = TAgricultureSubkind.Herbs,
            Id = nameof(TResourceRawAgriculture.AshLotus),
            Name = "Пепельный лотос",
            Domain = TResourceRawDomain.Agriculture,
            Characteristics =
            [
                "Золотисто-оранжевый цветок из пепла мест древних магических битв"
            ],
            Properties =
            [
                new("Подтип", "Травы"),
                new("Минерал", "Цветок Феникса"),
                new("Тир", "5"),
                new("Стихия", "Жизнь / Огонь"),
                new("Результат переработки", "Эликсир Феникса / синтез Философского камня"),
                new("Где встречается", "Места древних магических битв, гнёзда феникса")
            ],
            Skills =
            [
                new("Алхимия/травничество", "81-100")
            ]
        };
        #endregion

        /// <summary>
        /// Список всего сельскохозяйственного сырья
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition[] All =
        [
            Rye, Wheat, Oats, Barley, Straw,
            Flax, Hemp, Nettle, Cotton, Sisal,
            Apples, Berries, Hops,
            EdibleMushrooms, BloodFlyAgaric, GlowingCaveMoss, EtherTruffle,
            Plantain, Yarrow, Mint, Chamomile, CrowEye, Henbane,
            MarshRosemary, Cranberry, Ginseng, Belladonna, Aconite,
            Firebloom, IceTear, ScreamingMandrake, MoonHerb, AshLotus
        ];

        /// <summary>
        /// Зерновые
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition[] Grains =
        [
            Rye, Wheat, Oats, Barley, Straw
        ];

        /// <summary>
        /// Прядильные / технические волокна
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition[] Fibers =
        [
            Flax, Hemp, Nettle, Cotton, Sisal
        ];

        /// <summary>
        /// Сады и хмельники
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition[] Orchard =
        [
            Apples, Berries, Hops, Barley
        ];

        /// <summary>
        /// Грибы
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition[] Fungi =
        [
            EdibleMushrooms, BloodFlyAgaric, GlowingCaveMoss, EtherTruffle
        ];

        /// <summary>
        /// Травы
        /// </summary>
        public static readonly ResourceRawAgricultureDefinition[] Herbs =
        [
            Plantain, Yarrow, Mint, Chamomile, CrowEye, Henbane,
            MarshRosemary, Cranberry, Ginseng, Belladonna, Aconite,
            Firebloom, IceTear, ScreamingMandrake, MoonHerb, AshLotus
        ];
        #endregion
    }
}
