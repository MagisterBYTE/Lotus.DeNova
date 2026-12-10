namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Подтип животного сырья
    /// </summary>
    public enum TFaunaSubkind
    {
        /// <summary>
        /// Охота (дичь, шкуры, кости)
        /// </summary>
        Hunting,

        /// <summary>
        /// Пушной промысел
        /// </summary>
        Fur,

        /// <summary>
        /// Скотоводство
        /// </summary>
        Livestock,

        /// <summary>
        /// Трофеи альфа-хищников и монстров
        /// </summary>
        Trophy,

        /// <summary>
        /// Пауки
        /// </summary>
        Arachnid,

        /// <summary>
        /// Пчеловодство
        /// </summary>
        Apiculture,

        /// <summary>
        /// Подземная хитиновая фауна (аналог квама)
        /// </summary>
        Chitinous
    }

    /// <summary>
    /// Животное сырьё (охота, скотоводство, насекомые)
    /// </summary>
    public enum TResourceRawFauna
    {
        // --- Hunting ---
        /// <summary>
        /// Сырая дичь / мясо
        /// </summary>
        GameMeat,

        /// <summary>
        /// Невыделанная шкура
        /// </summary>
        RawHide,

        /// <summary>
        /// Кости
        /// </summary>
        Bones,

        /// <summary>
        /// Рога
        /// </summary>
        Horns,

        /// <summary>
        /// Сухожилия
        /// </summary>
        Tendons,

        /// <summary>
        /// Жир / сало
        /// </summary>
        AnimalFat,

        // --- Fur ---
        /// <summary>
        /// Пушнина
        /// </summary>
        FurPelts,

        // --- Livestock ---
        /// <summary>
        /// Молоко
        /// </summary>
        Milk,

        /// <summary>
        /// Шерсть
        /// </summary>
        Wool,

        /// <summary>
        /// Живой скот
        /// </summary>
        Livestock,

        /// <summary>
        /// Навоз
        /// </summary>
        Manure,

        // --- Trophy ---
        /// <summary>
        /// Трофейная шкура
        /// </summary>
        TrophyHide,

        /// <summary>
        /// Клыки
        /// </summary>
        Fangs,

        /// <summary>
        /// Железы монстров
        /// </summary>
        MonsterGlands,

        // --- Arachnid ---
        /// <summary>
        /// Паутина-сырец
        /// </summary>
        RawSpiderSilk,

        /// <summary>
        /// Ядовитые железы
        /// </summary>
        PoisonGlands,

        // --- Apiculture ---
        /// <summary>
        /// Медовые соты
        /// </summary>
        Honeycombs,

        /// <summary>
        /// Пчелиный подмор
        /// </summary>
        BeeMorts,

        /// <summary>
        /// Прополис
        /// </summary>
        Propolis,

        // --- Chitinous ---
        /// <summary>
        /// Крупные яйца
        /// </summary>
        LargeEggs,

        /// <summary>
        /// Хитиновые панцири
        /// </summary>
        ChitinShells,

        /// <summary>
        /// Живое желе / слизь
        /// </summary>
        LivingJelly
    }

    /// <summary>
    /// Определение животного сырья
    /// </summary>
    public class ResourceRawFaunaDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип животного сырья
        /// </summary>
        public TResourceRawFauna Type { get; set; }

        /// <summary>
        /// Подтип
        /// </summary>
        public TFaunaSubkind Subkind { get; set; }
    }

    /// <summary>
    /// Статический класс для определения животного сырья
    /// </summary>
    public static class ResourceRawFaunaDefinitions
    {
        #region Fields
        /// <summary>
        /// Сырая дичь
        /// </summary>
        public static readonly ResourceRawFaunaDefinition GameMeat = new()
        {
            Type = TResourceRawFauna.GameMeat,
            Subkind = TFaunaSubkind.Hunting,
            Id = nameof(TResourceRawFauna.GameMeat),
            Name = "Сырая дичь",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Свежее мясо лесной и горной дичи; быстро портится без соли и дыма"
            ],
            Properties =
            [
                new("Результат переработки", "Солонина / Копчёнина"),
                new("Где встречается", "Охотничьи угодья / Звериные тропы"),
                new("Режим", "Охота / Добыча"),
                new("Применение", "Провизия для дальних шахт и аванпостов")
            ],
            Skills =
            [
                new("Охотничье дело", "1-40")
            ]
        };

        /// <summary>
        /// Невыделанная шкура
        /// </summary>
        public static readonly ResourceRawFaunaDefinition RawHide = new()
        {
            Type = TResourceRawFauna.RawHide,
            Subkind = TFaunaSubkind.Hunting,
            Id = nameof(TResourceRawFauna.RawHide),
            Name = "Невыделанная шкура",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Сырая шкура дичи; требует дубильной коры и соли для выделки"
            ],
            Properties =
            [
                new("Результат переработки", "Выделанная кожа"),
                new("Где встречается", "Охотничьи угодья / Звериные тропы"),
                new("Режим", "Охота / Добыча"),
                new("Применение", "Ремни, сбруя, кожаная броня")
            ],
            Skills =
            [
                new("Охотничье дело", "1-40"),
                new("Кожевничество", "1-40")
            ]
        };

        /// <summary>
        /// Кости
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Bones = new()
        {
            Type = TResourceRawFauna.Bones,
            Subkind = TFaunaSubkind.Hunting,
            Id = nameof(TResourceRawFauna.Bones),
            Name = "Кости",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Кости дичи для клея, пластин и рукоятей"
            ],
            Properties =
            [
                new("Результат переработки", "Костяной клей / Пластины"),
                new("Где встречается", "Охотничьи угодья / Звериные тропы"),
                new("Режим", "Охота / Добыча"),
                new("Применение", "Клей для оружия, костяные пластины")
            ],
            Skills =
            [
                new("Охотничье дело", "1-40")
            ]
        };

        /// <summary>
        /// Рога
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Horns = new()
        {
            Type = TResourceRawFauna.Horns,
            Subkind = TFaunaSubkind.Hunting,
            Id = nameof(TResourceRawFauna.Horns),
            Name = "Рога",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Рога оленей и горных копытных для композитных луков и рукоятей"
            ],
            Properties =
            [
                new("Результат переработки", "Роговые пластины / заготовки"),
                new("Где встречается", "Охотничьи угодья / Звериные тропы"),
                new("Режим", "Охота / Добыча"),
                new("Применение", "Композитные луки, рукояти, амулеты")
            ],
            Skills =
            [
                new("Охотничье дело", "21-60")
            ]
        };

        /// <summary>
        /// Сухожилия
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Tendons = new()
        {
            Type = TResourceRawFauna.Tendons,
            Subkind = TFaunaSubkind.Hunting,
            Id = nameof(TResourceRawFauna.Tendons),
            Name = "Сухожилия",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Эластичные жилы с ног дичи; основа тетив и прочных нитей"
            ],
            Properties =
            [
                new("Результат переработки", "Тетивы / нити"),
                new("Где встречается", "Охотничьи угодья / Звериные тропы"),
                new("Режим", "Охота / Добыча"),
                new("Применение", "Композитные луки, сшивка брони, крепление лезвия")
            ],
            Skills =
            [
                new("Охотничье дело", "21-60")
            ]
        };

        /// <summary>
        /// Жир / сало
        /// </summary>
        public static readonly ResourceRawFaunaDefinition AnimalFat = new()
        {
            Type = TResourceRawFauna.AnimalFat,
            Subkind = TFaunaSubkind.Hunting,
            Id = nameof(TResourceRawFauna.AnimalFat),
            Name = "Жир / сало",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Жир дичи и скота: свечи, смазка механизмов и мыловарение"
            ],
            Properties =
            [
                new("Результат переработки", "Свечи / смазка / мыло"),
                new("Где встречается", "Охотничьи угодья; пастбище"),
                new("Режим", "Охота / Забой"),
                new("Применение", "Освещение шахт, смазка с дёгтем, мыло")
            ],
            Skills =
            [
                new("Охотничье дело", "1-40"),
                new("Животноводство", "1-40")
            ]
        };

        /// <summary>
        /// Пушнина
        /// </summary>
        public static readonly ResourceRawFaunaDefinition FurPelts = new()
        {
            Type = TResourceRawFauna.FurPelts,
            Subkind = TFaunaSubkind.Fur,
            Id = nameof(TResourceRawFauna.FurPelts),
            Name = "Пушнина",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Шкурки соболя, лисы и горностая из глухих северных и таёжных клеток",
                "Высокая цена при малом весе — удобна для уплаты аренды ярлу"
            ],
            Properties =
            [
                new("Результат переработки", "Выделанный мех"),
                new("Где встречается", "Пушной промысел"),
                new("Режим", "Охота / Промысел"),
                new("Применение", "Меховые плащи, зимняя одежда, «мягкая валюта»")
            ],
            Skills =
            [
                new("Охотничье дело", "21-80")
            ]
        };

        /// <summary>
        /// Молоко
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Milk = new()
        {
            Type = TResourceRawFauna.Milk,
            Subkind = TFaunaSubkind.Livestock,
            Id = nameof(TResourceRawFauna.Milk),
            Name = "Молоко",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Свежее молоко с пастбища; требует фуража и устойчивого загона"
            ],
            Properties =
            [
                new("Результат переработки", "Сыр / Топлёное масло"),
                new("Где встречается", "Пастбище / Загон"),
                new("Режим", "Скотоводство"),
                new("Применение", "Сыроварня, пайки, торговля")
            ],
            Skills =
            [
                new("Животноводство", "1-40")
            ]
        };

        /// <summary>
        /// Шерсть
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Wool = new()
        {
            Type = TResourceRawFauna.Wool,
            Subkind = TFaunaSubkind.Livestock,
            Id = nameof(TResourceRawFauna.Wool),
            Name = "Шерсть",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Овечья шерсть — главный холст для пигментов из минералов"
            ],
            Properties =
            [
                new("Результат переработки", "Шерстяная пряжа и сукно"),
                new("Где встречается", "Пастбище / Загон"),
                new("Режим", "Скотоводство"),
                new("Применение", "Тёплая одежда, знамёна, окраска киноварью и лазуритом")
            ],
            Skills =
            [
                new("Животноводство", "1-40")
            ]
        };

        /// <summary>
        /// Живой скот
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Livestock = new()
        {
            Type = TResourceRawFauna.Livestock,
            Subkind = TFaunaSubkind.Livestock,
            Id = nameof(TResourceRawFauna.Livestock),
            Name = "Живой скот",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Волы, лошади и прочий скот как живой ресурс пастбища",
                "Тягловые животные — модификатор логистики дальних клеток"
            ],
            Properties =
            [
                new("Результат переработки", "Вьючные и тягловые животные"),
                new("Где встречается", "Пастбище / Загон"),
                new("Режим", "Скотоводство"),
                new("Применение", "Упряжка волов (груз), вьючные лошади (скорость); требует фураж")
            ],
            Skills =
            [
                new("Животноводство", "21-80")
            ]
        };

        /// <summary>
        /// Навоз
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Manure = new()
        {
            Type = TResourceRawFauna.Manure,
            Subkind = TFaunaSubkind.Livestock,
            Id = nameof(TResourceRawFauna.Manure),
            Name = "Навоз",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Побочный ресурс пастбища; возвращается на пашню как удобрение"
            ],
            Properties =
            [
                new("Результат переработки", "Удобрение"),
                new("Где встречается", "Пастбище / Загон"),
                new("Режим", "Скотоводство / Сбор"),
                new("Применение", "Повышение урожайности полей")
            ],
            Skills =
            [
                new("Животноводство", "1-20")
            ]
        };

        /// <summary>
        /// Трофейная шкура
        /// </summary>
        public static readonly ResourceRawFaunaDefinition TrophyHide = new()
        {
            Type = TResourceRawFauna.TrophyHide,
            Subkind = TFaunaSubkind.Trophy,
            Id = nameof(TResourceRawFauna.TrophyHide),
            Name = "Трофейная шкура",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Шкура альфа-хищника или монстра; опасная добыча на опасных клетках"
            ],
            Properties =
            [
                new("Результат переработки", "Укреплённая чешуя / кожа"),
                new("Где встречается", "Логово монстров / Альфа-хищников"),
                new("Режим", "Охота на чудовищ"),
                new("Применение", "Элитная экипировка для героев")
            ],
            Skills =
            [
                new("Охотничье дело", "61-100")
            ]
        };

        /// <summary>
        /// Клыки
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Fangs = new()
        {
            Type = TResourceRawFauna.Fangs,
            Subkind = TFaunaSubkind.Trophy,
            Id = nameof(TResourceRawFauna.Fangs),
            Name = "Клыки",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Клыки и когти крупных хищников — RPG-трофей и материал рукоятей"
            ],
            Properties =
            [
                new("Результат переработки", "Трофейные вставки / рукояти"),
                new("Где встречается", "Логово монстров / Альфа-хищников"),
                new("Режим", "Охота на чудовищ"),
                new("Применение", "Элитное оружие, знаки статуса")
            ],
            Skills =
            [
                new("Охотничье дело", "61-100")
            ]
        };

        /// <summary>
        /// Железы монстров
        /// </summary>
        public static readonly ResourceRawFaunaDefinition MonsterGlands = new()
        {
            Type = TResourceRawFauna.MonsterGlands,
            Subkind = TFaunaSubkind.Trophy,
            Id = nameof(TResourceRawFauna.MonsterGlands),
            Name = "Железы монстров",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Алхимически активные железы альфа-хищников и монстров"
            ],
            Properties =
            [
                new("Результат переработки", "Алхимические экстракты"),
                new("Где встречается", "Логово монстров / Альфа-хищников"),
                new("Режим", "Охота на чудовищ"),
                new("Применение", "Мутагены / боевые эликсиры")
            ],
            Skills =
            [
                new("Охотничье дело", "61-100"),
                new("Алхимия", "41-100")
            ]
        };

        /// <summary>
        /// Паутина-сырец
        /// </summary>
        public static readonly ResourceRawFaunaDefinition RawSpiderSilk = new()
        {
            Type = TResourceRawFauna.RawSpiderSilk,
            Subkind = TFaunaSubkind.Arachnid,
            Id = nameof(TResourceRawFauna.RawSpiderSilk),
            Name = "Паутина-сырец",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Сырая паутина из логов и коконов в чаще; сбор опасен без зачистки клетки"
            ],
            Properties =
            [
                new("Результат переработки", "Паучий шёлк (нить и ткань)"),
                new("Где встречается", "Паучье логово / Коконы в чаще"),
                new("Режим", "Сбор / Охота"),
                new("Применение", "Лёгкая броня, тетивы, канаты для шахт")
            ],
            Skills =
            [
                new("Охотничье дело", "61-80")
            ]
        };

        /// <summary>
        /// Ядовитые железы
        /// </summary>
        public static readonly ResourceRawFaunaDefinition PoisonGlands = new()
        {
            Type = TResourceRawFauna.PoisonGlands,
            Subkind = TFaunaSubkind.Arachnid,
            Id = nameof(TResourceRawFauna.PoisonGlands),
            Name = "Ядовитые железы",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Железы гигантских пауков; основа концентрированного яда"
            ],
            Properties =
            [
                new("Результат переработки", "Концентрированный яд"),
                new("Где встречается", "Паучье логово / Коконы в чаще"),
                new("Режим", "Охота / Извлечение"),
                new("Применение", "Отравленные стрелы и клинки")
            ],
            Skills =
            [
                new("Охотничье дело", "61-80"),
                new("Алхимия", "41-80")
            ]
        };

        /// <summary>
        /// Медовые соты
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Honeycombs = new()
        {
            Type = TResourceRawFauna.Honeycombs,
            Subkind = TFaunaSubkind.Apiculture,
            Id = nameof(TResourceRawFauna.Honeycombs),
            Name = "Медовые соты",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Соты с пасеки или диких бортей; рядом с полями дают бонус опыления"
            ],
            Properties =
            [
                new("Результат переработки", "Очищенный мёд / Пчелиный воск"),
                new("Где встречается", "Пасека / Дикие борти"),
                new("Режим", "Сбор / Пчеловодство"),
                new("Применение", "Медовуха, сбитень, свечи, печати")
            ],
            Skills =
            [
                new("Пчеловодство", "1-40")
            ]
        };

        /// <summary>
        /// Пчелиный подмор
        /// </summary>
        public static readonly ResourceRawFaunaDefinition BeeMorts = new()
        {
            Type = TResourceRawFauna.BeeMorts,
            Subkind = TFaunaSubkind.Apiculture,
            Id = nameof(TResourceRawFauna.BeeMorts),
            Name = "Пчелиный подмор",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Сухие пчёлы со дна улья; сырьё для настоев и подкормки"
            ],
            Properties =
            [
                new("Результат переработки", "Настои / подкормка"),
                new("Где встречается", "Пасека / Дикие борти"),
                new("Режим", "Сбор"),
                new("Применение", "Алхимия, укрепление роя")
            ],
            Skills =
            [
                new("Пчеловодство", "1-40")
            ]
        };

        /// <summary>
        /// Прополис
        /// </summary>
        public static readonly ResourceRawFaunaDefinition Propolis = new()
        {
            Type = TResourceRawFauna.Propolis,
            Subkind = TFaunaSubkind.Apiculture,
            Id = nameof(TResourceRawFauna.Propolis),
            Name = "Прополис",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Пчелиный клей с бортей; основа заживляющих бальзамов"
            ],
            Properties =
            [
                new("Результат переработки", "Заживляющие бальзамы"),
                new("Где встречается", "Пасека / Дикие борти"),
                new("Режим", "Сбор"),
                new("Применение", "Лечение в отряде, герметизация")
            ],
            Skills =
            [
                new("Пчеловодство", "21-60"),
                new("Алхимия", "1-40")
            ]
        };

        /// <summary>
        /// Крупные яйца
        /// </summary>
        public static readonly ResourceRawFaunaDefinition LargeEggs = new()
        {
            Type = TResourceRawFauna.LargeEggs,
            Subkind = TFaunaSubkind.Chitinous,
            Id = nameof(TResourceRawFauna.LargeEggs),
            Name = "Крупные яйца",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Питательная масса из кладок подземных жуков; не требует пастбищ и солнца"
            ],
            Properties =
            [
                new("Результат переработки", "Яичный порошок / Сушёный белок"),
                new("Где встречается", "Подземная кладка / Хитиновые норы"),
                new("Режим", "Разведение / Сбор"),
                new("Применение", "«Шахтёрский паёк» — сытная еда для рабочих под землёй")
            ],
            Skills =
            [
                new("Животноводство", "21-60")
            ]
        };

        /// <summary>
        /// Хитиновые панцири
        /// </summary>
        public static readonly ResourceRawFaunaDefinition ChitinShells = new()
        {
            Type = TResourceRawFauna.ChitinShells,
            Subkind = TFaunaSubkind.Chitinous,
            Id = nameof(TResourceRawFauna.ChitinShells),
            Name = "Хитиновые панцири",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Панцири подземных жуков: легче металла, не ржавеют во влажных пещерах"
            ],
            Properties =
            [
                new("Результат переработки", "Вываренные хитиновые пластины"),
                new("Где встречается", "Подземная кладка / Хитиновые норы"),
                new("Режим", "Разведение / Добыча"),
                new("Применение", "Хитиновые доспехи и щиты для пещерных условий")
            ],
            Skills =
            [
                new("Животноводство", "41-80"),
                new("Кожевничество", "41-80")
            ]
        };

        /// <summary>
        /// Живое желе / слизь
        /// </summary>
        public static readonly ResourceRawFaunaDefinition LivingJelly = new()
        {
            Type = TResourceRawFauna.LivingJelly,
            Subkind = TFaunaSubkind.Chitinous,
            Id = nameof(TResourceRawFauna.LivingJelly),
            Name = "Живое желе",
            Domain = TResourceRawDomain.Fauna,
            Characteristics =
            [
                "Живая слизь из нор хитиновых тварей; реагент для клея и големьей глины"
            ],
            Properties =
            [
                new("Результат переработки", "Алхимический клей"),
                new("Где встречается", "Подземная кладка / Хитиновые норы"),
                new("Режим", "Сбор"),
                new("Применение", "Клей, реагент для големьей глины")
            ],
            Skills =
            [
                new("Животноводство", "41-80"),
                new("Алхимия", "21-60")
            ]
        };

        /// <summary>
        /// Все виды животного сырья
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] All =
        [
            GameMeat,
            RawHide,
            Bones,
            Horns,
            Tendons,
            AnimalFat,
            FurPelts,
            Milk,
            Wool,
            Livestock,
            Manure,
            TrophyHide,
            Fangs,
            MonsterGlands,
            RawSpiderSilk,
            PoisonGlands,
            Honeycombs,
            BeeMorts,
            Propolis,
            LargeEggs,
            ChitinShells,
            LivingJelly
        ];

        /// <summary>
        /// Охота
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] Hunting =
        [
            GameMeat,
            RawHide,
            Bones,
            Horns,
            Tendons,
            AnimalFat
        ];

        /// <summary>
        /// Пушной промысел
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] Fur =
        [
            FurPelts
        ];

        /// <summary>
        /// Скотоводство
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] LivestockItems =
        [
            Milk,
            Wool,
            Livestock,
            Manure,
            AnimalFat
        ];

        /// <summary>
        /// Трофеи монстров
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] Trophy =
        [
            TrophyHide,
            Fangs,
            MonsterGlands
        ];

        /// <summary>
        /// Пауки
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] Arachnid =
        [
            RawSpiderSilk,
            PoisonGlands
        ];

        /// <summary>
        /// Пчеловодство
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] Apiculture =
        [
            Honeycombs,
            BeeMorts,
            Propolis
        ];

        /// <summary>
        /// Хитиновая подземная фауна
        /// </summary>
        public static readonly ResourceRawFaunaDefinition[] Chitinous =
        [
            LargeEggs,
            ChitinShells,
            LivingJelly
        ];
        #endregion
    }
}
