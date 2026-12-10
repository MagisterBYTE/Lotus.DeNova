namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Древесина
    /// </summary>
    public enum TResourceRawWood
    {
        /// <summary>
        /// Берёза
        /// </summary>
        Birch,

        /// <summary>
        /// Сосна
        /// </summary>
        Pine,

        /// <summary>
        /// Ель
        /// </summary>
        Spruce,

        /// <summary>
        /// Дуб
        /// </summary>
        Oak,

        /// <summary>
        /// Ясень
        /// </summary>
        Ash,

        /// <summary>
        /// Вяз
        /// </summary>
        Elm,

        /// <summary>
        /// Лиственница
        /// </summary>
        Larch,

        /// <summary>
        /// Тис
        /// </summary>
        Yew,

        /// <summary>
        /// Вишня
        /// </summary>
        Cherry,

        /// <summary>
        /// Груша
        /// </summary>
        Pear,

        /// <summary>
        /// Орех
        /// </summary>
        Walnut,

        /// <summary>
        /// Красное дерево (махагони / алый кедр)
        /// </summary>
        Mahogany,

        /// <summary>
        /// Эбен (чёрное дерево)
        /// </summary>
        Ebony,

        /// <summary>
        /// Железное дерево (бакаут)
        /// </summary>
        Ironwood,

        /// <summary>
        /// Светящаяся ива (древо Жизни)
        /// </summary>
        GlowingWillow
    }

    /// <summary>
    /// Определение древесины
    /// </summary>
    public class ResourceRawWoodDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип древесины
        /// </summary>
        public TResourceRawWood Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения всей древесины
    /// </summary>
    public static class ResourceRawWoodDefinitions
    {
        #region Fields
        /// <summary>
        /// Берёза
        /// </summary>
        public static readonly ResourceRawWoodDefinition Birch = new()
        {
            Type = TResourceRawWood.Birch,
            Id = nameof(TResourceRawWood.Birch),
            Name = "Берёза",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Плотная светлая древесина с белой корой (берестой)",
                "Высокая вязкость, но быстро гниёт во влажной земле; лучший древесный уголь"
            ],
            Properties =
            [
                new("Тир", "1"),
                new("Результат переработки", "Древесный уголь, береста, нагели"),
                new("Где встречается", "Светлые рощи"),
                new("Инструмент для добычи", "Топор"),
                new("Применение", "Топорища, нагели, береста для гидроизоляции, уголь для плавки")
            ],
            Skills =
            [
                new("Плотницкое/строительное дело", "1-20")
            ]
        };

        /// <summary>
        /// Сосна
        /// </summary>
        public static readonly ResourceRawWoodDefinition Pine = new()
        {
            Type = TResourceRawWood.Pine,
            Id = nameof(TResourceRawWood.Pine),
            Name = "Сосна",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Прямые хвойные стволы с высоким содержанием смолы",
                "Лёгкость обработки и дешевизна; смола сопротивляется сырости"
            ],
            Properties =
            [
                new("Тир", "1"),
                new("Результат переработки", "Доски, тес, дрова, живица"),
                new("Где встречается", "Обычные леса; повсеместно"),
                new("Инструмент для добычи", "Топор"),
                new("Применение", "Строительные леса, ящики, черновые полы и кровля")
            ],
            Skills =
            [
                new("Плотницкое/строительное дело", "1-20")
            ]
        };

        /// <summary>
        /// Ель
        /// </summary>
        public static readonly ResourceRawWoodDefinition Spruce = new()
        {
            Type = TResourceRawWood.Spruce,
            Id = nameof(TResourceRawWood.Spruce),
            Name = "Ель",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Прямые хвойные стволы, лёгкие в распиле и строгании",
                "Низкая твёрдость, но смола помогает против сырости"
            ],
            Properties =
            [
                new("Тир", "1"),
                new("Результат переработки", "Доски, тес, дрова"),
                new("Где встречается", "Обычные леса; повсеместно"),
                new("Инструмент для добычи", "Топор"),
                new("Применение", "Строительные леса, простые доски, ящики, дрова")
            ],
            Skills =
            [
                new("Плотницкое/строительное дело", "1-20")
            ]
        };

        /// <summary>
        /// Дуб
        /// </summary>
        public static readonly ResourceRawWoodDefinition Oak = new()
        {
            Type = TResourceRawWood.Oak,
            Id = nameof(TResourceRawWood.Oak),
            Name = "Дуб",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Тяжёлая тёмная крупнослойная древесина с высоким содержанием танинов",
                "Высочайшая прочность на сжатие и долговечность"
            ],
            Properties =
            [
                new("Тир", "2"),
                new("Результат переработки", "Дубовая кора, бочки, балки"),
                new("Где встречается", "Дубравы"),
                new("Инструмент для добычи", "Качественный топор; длительная сушка"),
                new("Применение", "Щиты, тараны, ворота, балки, бочки, кора для кожевника")
            ],
            Skills =
            [
                new("Плотницкое/строительное дело", "21-40")
            ]
        };

        /// <summary>
        /// Ясень
        /// </summary>
        public static readonly ResourceRawWoodDefinition Ash = new()
        {
            Type = TResourceRawWood.Ash,
            Id = nameof(TResourceRawWood.Ash),
            Name = "Ясень",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Светлая упругая древесина с длинными эластичными волокнами",
                "Эталонная ударная вязкость: гасит вибрацию и не ломается при изгибе"
            ],
            Properties =
            [
                new("Тир", "2"),
                new("Где встречается", "Смешанные леса"),
                new("Инструмент для добычи", "Качественный топор; длительная сушка"),
                new("Применение", "Древки копий и алебард, рукояти молотов, ободья колёс, охотничьи луки")
            ],
            Skills =
            [
                new("Плотницкое/строительное дело", "21-40")
            ]
        };

        /// <summary>
        /// Вяз
        /// </summary>
        public static readonly ResourceRawWoodDefinition Elm = new()
        {
            Type = TResourceRawWood.Elm,
            Id = nameof(TResourceRawWood.Elm),
            Name = "Вяз",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Светлая упругая древесина с длинными эластичными волокнами",
                "Гашение вибрации и ударная вязкость"
            ],
            Properties =
            [
                new("Тир", "2"),
                new("Где встречается", "Смешанные леса"),
                new("Инструмент для добычи", "Качественный топор; длительная сушка"),
                new("Применение", "Древки копий, рукояти боевых молотов, спицы и ободья колёс, луки")
            ],
            Skills =
            [
                new("Плотницкое/строительное дело", "21-40")
            ]
        };

        /// <summary>
        /// Лиственница
        /// </summary>
        public static readonly ResourceRawWoodDefinition Larch = new()
        {
            Type = TResourceRawWood.Larch,
            Id = nameof(TResourceRawWood.Larch),
            Name = "Лиственница",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Тяжёлая красноватая хвойная порода, пропитанная камедью",
                "Не гниёт в воде и со временем твердеет, как камень"
            ],
            Properties =
            [
                new("Тир", "2"),
                new("Где встречается", "Северные и горные леса"),
                new("Инструмент для добычи", "Качественный топор; длительная сушка"),
                new("Применение", "Сваи мостов, причалы, шлюзы, фундаменты на болотах, обшивка кораблей")
            ],
            Skills =
            [
                new("Плотницкое/строительное дело", "21-40")
            ]
        };

        /// <summary>
        /// Тис
        /// </summary>
        public static readonly ResourceRawWoodDefinition Yew = new()
        {
            Type = TResourceRawWood.Yew,
            Id = nameof(TResourceRawWood.Yew),
            Name = "Тис",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Плотная красно-бурая древесина вековых деревьев (хвоя и ягоды ядовиты)",
                "Уникальное сочетание твёрдости и упругости"
            ],
            Properties =
            [
                new("Тир", "3"),
                new("Где встречается", "Древние чащи"),
                new("Инструмент для добычи", "Аккуратная заготовка и выдержка"),
                new("Применение", "Длинные боевые луки и мощные дуги арбалетов")
            ],
            Skills =
            [
                new("Плотницкое/механическое дело", "41-60")
            ]
        };

        /// <summary>
        /// Вишня
        /// </summary>
        public static readonly ResourceRawWoodDefinition Cherry = new()
        {
            Type = TResourceRawWood.Cherry,
            Id = nameof(TResourceRawWood.Cherry),
            Name = "Вишня",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Мелкослойная гладкая древесина благородных оттенков",
                "Не коробится от влажности и температуры; минимальное трение деталей"
            ],
            Properties =
            [
                new("Тир", "3"),
                new("Где встречается", "Сады агронома, предгорья"),
                new("Инструмент для добычи", "Аккуратная заготовка и выдержка"),
                new("Применение", "Ложа арбалетов, корпуса замков, шестерни, рукояти элитного оружия")
            ],
            Skills =
            [
                new("Плотницкое/механическое дело", "41-60")
            ]
        };

        /// <summary>
        /// Груша
        /// </summary>
        public static readonly ResourceRawWoodDefinition Pear = new()
        {
            Type = TResourceRawWood.Pear,
            Id = nameof(TResourceRawWood.Pear),
            Name = "Груша",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Мелкослойная гладкая древесина благородных оттенков",
                "Не коробится; удобна для тонкой резьбы и точных механизмов"
            ],
            Properties =
            [
                new("Тир", "3"),
                new("Где встречается", "Сады агронома, предгорья"),
                new("Инструмент для добычи", "Аккуратная заготовка и выдержка"),
                new("Применение", "Ложа арбалетов, корпуса замков, шестерни и маятники часов")
            ],
            Skills =
            [
                new("Плотницкое/механическое дело", "41-60")
            ]
        };

        /// <summary>
        /// Орех
        /// </summary>
        public static readonly ResourceRawWoodDefinition Walnut = new()
        {
            Type = TResourceRawWood.Walnut,
            Id = nameof(TResourceRawWood.Walnut),
            Name = "Орех",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Мелкослойная гладкая древесина благородных оттенков",
                "Не коробится; минимальное трение деталей"
            ],
            Properties =
            [
                new("Тир", "3"),
                new("Где встречается", "Сады агронома, предгорья"),
                new("Инструмент для добычи", "Аккуратная заготовка и выдержка"),
                new("Применение", "Ложа точных арбалетов, корпуса замков, рукояти элитного оружия")
            ],
            Skills =
            [
                new("Плотницкое/механическое дело", "41-60")
            ]
        };

        /// <summary>
        /// Красное дерево
        /// </summary>
        public static readonly ResourceRawWoodDefinition Mahogany = new()
        {
            Type = TResourceRawWood.Mahogany,
            Id = nameof(TResourceRawWood.Mahogany),
            Name = "Красное дерево",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Тёплая лёгкая древесина с золотистым отливом и пряным ароматом",
                "Высокая магическая проводимость: легко впитывает чары и руны"
            ],
            Properties =
            [
                new("Порода", "Махагони / Алый кедр"),
                new("Тир", "4"),
                new("Где встречается", "Тропики, теплицы; дальние экспедиции, сады великого агронома"),
                new("Применение", "Посохи и жезлы магов, шкатулки для рунных камней, отделка гильдейских залов")
            ],
            Skills =
            [
                new("Плотницкое дело", "61-80")
            ]
        };

        /// <summary>
        /// Эбен
        /// </summary>
        public static readonly ResourceRawWoodDefinition Ebony = new()
        {
            Type = TResourceRawWood.Ebony,
            Id = nameof(TResourceRawWood.Ebony),
            Name = "Эбен",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Угольно-чёрная невероятно плотная древесина, тонущая в воде",
                "Почти не горит, глушит звуки, сопротивляется тёмной магии"
            ],
            Properties =
            [
                new("Порода", "Чёрное дерево"),
                new("Тир", "4"),
                new("Где встречается", "Южные джунгли, тенистые леса; дальние экспедиции"),
                new("Применение", "Бесшумные арбалеты, элитные сейфы, рукояти клинков против нежити")
            ],
            Skills =
            [
                new("Плотницкое дело", "61-80")
            ]
        };

        /// <summary>
        /// Железное дерево
        /// </summary>
        public static readonly ResourceRawWoodDefinition Ironwood = new()
        {
            Type = TResourceRawWood.Ironwood,
            Id = nameof(TResourceRawWood.Ironwood),
            Name = "Железное дерево",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Тёмно-серая древесина с металлическим звоном при ударе",
                "Прочность закалённой стали при вдвое меньшем весе; иммунитет к обычному огню"
            ],
            Properties =
            [
                new("Порода", "Бакаут"),
                new("Тир", "5"),
                new("Где встречается", "Вулканические склоны, горы; места силы, заповедные рощи"),
                new("Инструмент для добычи", "Топор из мифрила или адамантина"),
                new("Применение", "Непробиваемые щиты, лёгкие деревянные латы, неломающиеся древки копий")
            ],
            Skills =
            [
                new("Плотницкое дело", "81-100")
            ]
        };

        /// <summary>
        /// Светящаяся ива
        /// </summary>
        public static readonly ResourceRawWoodDefinition GlowingWillow = new()
        {
            Type = TResourceRawWood.GlowingWillow,
            Id = nameof(TResourceRawWood.GlowingWillow),
            Name = "Светящаяся ива",
            Domain = TResourceRawDomain.WoodAndFlora,
            Characteristics =
            [
                "Серебристо-белая живая древесина, пульсирующая мягким светом",
                "Самовосстановление изделий и мощная регенерация маны владельца"
            ],
            Properties =
            [
                new("Порода", "Древо Жизни"),
                new("Тир", "5"),
                new("Где встречается", "Места силы, священные рощи; границы стихий"),
                new("Применение", "Артефактные посохи архимагов, «живые» луки, сакральные реликвии")
            ],
            Skills =
            [
                new("Плотницкое дело", "81-100")
            ]
        };

        /// <summary>
        /// Список всей древесины
        /// </summary>
        public static readonly ResourceRawWoodDefinition[] All =
        [
            Birch,
            Pine,
            Spruce,
            Oak,
            Ash,
            Elm,
            Larch,
            Yew,
            Cherry,
            Pear,
            Walnut,
            Mahogany,
            Ebony,
            Ironwood,
            GlowingWillow
        ];
        #endregion
    }
}
