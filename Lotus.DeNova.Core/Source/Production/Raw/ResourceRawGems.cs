namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Драгоценные камни
    /// </summary>
    public enum TResourceRawGems
    {
        /// <summary>
        /// Янтарь (солнечная смола)
        /// </summary>
        Amber,

        /// <summary>
        /// Речной жемчуг
        /// </summary>
        RiverPearl,

        /// <summary>
        /// Агат
        /// </summary>
        Agate,

        /// <summary>
        /// Горный хрусталь (чистый кварц)
        /// </summary>
        RockCrystal,

        /// <summary>
        /// Гранат (пироп)
        /// </summary>
        Garnet,

        /// <summary>
        /// Аметист
        /// </summary>
        Amethyst,

        /// <summary>
        /// Рубин (красный корунд)
        /// </summary>
        Ruby,

        /// <summary>
        /// Сапфир (синий корунд)
        /// </summary>
        Sapphire,

        /// <summary>
        /// Изумруд (зелёный берилл)
        /// </summary>
        Emerald,

        /// <summary>
        /// Алмаз
        /// </summary>
        Diamond,

        /// <summary>
        /// Чёрный опал
        /// </summary>
        BlackOpal,

        /// <summary>
        /// Лунный камень (адуляр)
        /// </summary>
        Moonstone,

        /// <summary>
        /// Солнечный камень
        /// </summary>
        Sunstone,

        /// <summary>
        /// Слеза Дракона (огненное сердце)
        /// </summary>
        DragonsTear,

        /// <summary>
        /// Звёздный сапфир (осколок Пустоты)
        /// </summary>
        StarSapphire,

        /// <summary>
        /// Философский кристалл (квинтэссенция)
        /// </summary>
        PhilosophersCrystal
    }

    /// <summary>
    /// Определение драгоценного камня
    /// </summary>
    public class ResourceRawGemDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип драгоценного камня
        /// </summary>
        public TResourceRawGems Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения всех драгоценных камней
    /// </summary>
    public static class ResourceRawGemDefinitions
    {
        #region Fields
        /// <summary>
        /// Янтарь
        /// </summary>
        public static readonly ResourceRawGemDefinition Amber = new()
        {
            Type = TResourceRawGems.Amber,
            Id = nameof(TResourceRawGems.Amber),
            Name = "Янтарь",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Окаменевшая золотисто-медовая смола древних хвойных деревьев",
                "Очень мягкий и лёгкий; накапливает статический заряд и отпугивает мелких насекомых и хворь"
            ],
            Properties =
            [
                new("Минерал", "Солнечная смола"),
                new("Тир", "1"),
                new("Стихия", "Жизнь / Земля"),
                new("Твердость", "Мягкий (шлифовка)"),
                new("Эффект вставки", "Сопротивление ядам и болезням"),
                new("Где встречается", "Берега рек и морей, овраги, промывка песка"),
                new("Инструмент для добычи", "Кожаный круг"),
                new("Применение", "Обереги от болезней и ядов, амулеты удачи, благовония для алхимика")
            ],
            Skills =
            [
                new("Ювелирное дело", "1-20")
            ]
        };

        /// <summary>
        /// Речной жемчуг
        /// </summary>
        public static readonly ResourceRawGemDefinition RiverPearl = new()
        {
            Type = TResourceRawGems.RiverPearl,
            Id = nameof(TResourceRawGems.RiverPearl),
            Name = "Речной жемчуг",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Перламутровые шарики из раковин пресноводных моллюсков",
                "Не требует огранки; связан со стихией Воды и лунным циклом"
            ],
            Properties =
            [
                new("Минерал", "Речной жемчуг"),
                new("Тир", "1"),
                new("Стихия", "Вода"),
                new("Твердость", "Мягкий (без огранки)"),
                new("Эффект вставки", "Защита от холода, бонус к харизме"),
                new("Где встречается", "Дно чистых рек, раковины пресноводных моллюсков; берега и овраги"),
                new("Инструмент для добычи", "Кожаный круг"),
                new("Применение", "Кольца защиты от утопления и холода, инкрустация одежды, эликсиры красоты и харизмы")
            ],
            Skills =
            [
                new("Ювелирное дело", "1-20")
            ]
        };

        /// <summary>
        /// Агат
        /// </summary>
        public static readonly ResourceRawGemDefinition Agate = new()
        {
            Type = TResourceRawGems.Agate,
            Id = nameof(TResourceRawGems.Agate),
            Name = "Агат",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Полосатый полупрозрачный халцедон",
                "Устойчив к сколам; подходит для гладкой огранки (кабошона)"
            ],
            Properties =
            [
                new("Минерал", "Агат"),
                new("Тир", "1"),
                new("Стихия", "Земля"),
                new("Твердость", "Средняя (кабошон)"),
                new("Эффект вставки", "Прочность щита и брони"),
                new("Где встречается", "Берега рек, овраги, промывка песка; сопутствует медным рудам"),
                new("Инструмент для добычи", "Кожаный круг"),
                new("Применение", "Перстни-печатки, рукояти кинжалов, базовые вставки в щиты")
            ],
            Skills =
            [
                new("Ювелирное дело", "1-20")
            ]
        };

        /// <summary>
        /// Горный хрусталь
        /// </summary>
        public static readonly ResourceRawGemDefinition RockCrystal = new()
        {
            Type = TResourceRawGems.RockCrystal,
            Id = nameof(TResourceRawGems.RockCrystal),
            Name = "Горный хрусталь",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Прозрачные шестигранные кристаллы, похожие на нетающий лёд",
                "Универсальный накопитель: сам не даёт стихии, но легко принимает любую базовую руну"
            ],
            Properties =
            [
                new("Минерал", "Чистый кварц"),
                new("Тир", "2"),
                new("Стихия", "Нейтральная"),
                new("Твердость", "Средняя (простая грань)"),
                new("Эффект вставки", "Ёмкость для базовых рун и линз"),
                new("Где встречается", "Кварцевые жилы и скальные пустоты (жеоды)"),
                new("Инструмент для добычи", "Абразивный песок (распиловка и шлифовка)"),
                new("Применение", "Рунные камни, линзы подзорных труб, фокусирующие кристаллы посохов")
            ],
            Skills =
            [
                new("Ювелирное дело", "21-40")
            ]
        };

        /// <summary>
        /// Гранат
        /// </summary>
        public static readonly ResourceRawGemDefinition Garnet = new()
        {
            Type = TResourceRawGems.Garnet,
            Id = nameof(TResourceRawGems.Garnet),
            Name = "Гранат",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Тёмно-красные кристаллы, напоминающие зёрна спелого граната",
                "Ускоряет свёртывание крови и разжигает боевой пыл"
            ],
            Properties =
            [
                new("Минерал", "Пироп"),
                new("Тир", "2"),
                new("Стихия", "Огонь / Кровь"),
                new("Твердость", "Средняя (огранка «Роза»)"),
                new("Эффект вставки", "Шанс кровотечения у оружия"),
                new("Где встречается", "Слюдяные сланцы; кварцевые жилы и скальные пустоты (жеоды)"),
                new("Инструмент для добычи", "Абразивный песок (распиловка и шлифовка)"),
                new("Применение", "Вставки в мечи и топоры, амулеты сопротивления ранам")
            ],
            Skills =
            [
                new("Ювелирное дело", "21-40")
            ]
        };

        /// <summary>
        /// Аметист
        /// </summary>
        public static readonly ResourceRawGemDefinition Amethyst = new()
        {
            Type = TResourceRawGems.Amethyst,
            Id = nameof(TResourceRawGems.Amethyst),
            Name = "Аметист",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Фиолетовые кристаллы, растущие щётками внутри каменных пустот",
                "Проясняет сознание, защищает от дурмана, опьянения и ментальных атак"
            ],
            Properties =
            [
                new("Минерал", "Аметист"),
                new("Тир", "2"),
                new("Стихия", "Воздух / Разум"),
                new("Твердость", "Средняя (огранка «Роза»)"),
                new("Эффект вставки", "Запас маны, защита от ментального контроля"),
                new("Где встречается", "Каменные пустоты (щётки кристаллов); кварцевые жилы и жеоды"),
                new("Инструмент для добычи", "Абразивный песок (распиловка и шлифовка)"),
                new("Применение", "Кольца концентрации маны, амулеты защиты от страха и гипноза")
            ],
            Skills =
            [
                new("Ювелирное дело", "21-40")
            ]
        };

        /// <summary>
        /// Рубин
        /// </summary>
        public static readonly ResourceRawGemDefinition Ruby = new()
        {
            Type = TResourceRawGems.Ruby,
            Id = nameof(TResourceRawGems.Ruby),
            Name = "Рубин",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Насыщенно-алый прозрачный кристалл, сияющий как раскалённый уголь"
            ],
            Properties =
            [
                new("Минерал", "Красный корунд"),
                new("Тир", "3"),
                new("Стихия", "Огонь / Ярость"),
                new("Твердость", "Высокая (фацетная)"),
                new("Эффект вставки", "Огненный урон, защита от мороза"),
                new("Где встречается", "Глубокие жилы корунда"),
                new("Инструмент для добычи", "Гранильный круг с корундовым или алмазным порошком"),
                new("Применение", "Вставки в боевое оружие, королевские перстни, фокусирующие камни магов огня")
            ],
            Skills =
            [
                new("Ювелирное дело", "41-60")
            ]
        };

        /// <summary>
        /// Сапфир
        /// </summary>
        public static readonly ResourceRawGemDefinition Sapphire = new()
        {
            Type = TResourceRawGems.Sapphire,
            Id = nameof(TResourceRawGems.Sapphire),
            Name = "Сапфир",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Глубокий васильково-синий кристалл, холодный на ощупь"
            ],
            Properties =
            [
                new("Минерал", "Синий корунд"),
                new("Тир", "3"),
                new("Стихия", "Вода / Лёд / Мудрость"),
                new("Твердость", "Высокая (фацетная)"),
                new("Эффект вставки", "Регенерация маны, ледяной урон"),
                new("Где встречается", "Глубокие жилы корунда"),
                new("Инструмент для добычи", "Гранильный круг с корундовым или алмазным порошком"),
                new("Применение", "Вставки в посохи и мантии магов, амулеты ледяной защиты")
            ],
            Skills =
            [
                new("Ювелирное дело", "41-60")
            ]
        };

        /// <summary>
        /// Изумруд
        /// </summary>
        public static readonly ResourceRawGemDefinition Emerald = new()
        {
            Type = TResourceRawGems.Emerald,
            Id = nameof(TResourceRawGems.Emerald),
            Name = "Изумруд",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Сочно-зелёный камень с бархатистым блеском, крайне хрупкий при неправильном ударе"
            ],
            Properties =
            [
                new("Минерал", "Зелёный берилл"),
                new("Тир", "3"),
                new("Стихия", "Земля / Природа"),
                new("Твердость", "Высокая, хрупкий"),
                new("Эффект вставки", "Урон ядом, регенерация здоровья"),
                new("Где встречается", "Глубокие жилы берилла"),
                new("Инструмент для добычи", "Гранильный круг с корундовым или алмазным порошком"),
                new("Применение", "Оружие убийц и охотников, амулеты друидов и следопытов")
            ],
            Skills =
            [
                new("Ювелирное дело", "41-60")
            ]
        };

        /// <summary>
        /// Алмаз
        /// </summary>
        public static readonly ResourceRawGemDefinition Diamond = new()
        {
            Type = TResourceRawGems.Diamond,
            Id = nameof(TResourceRawGems.Diamond),
            Name = "Алмаз",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Самый твёрдый минерал; в сыром виде тусклый октаэдр, после огранки вспыхивает ослепительным огнём"
            ],
            Properties =
            [
                new("Минерал", "Алмаз"),
                new("Тир", "4"),
                new("Стихия", "Свет / Несокрушимость"),
                new("Твердость", "Сверхтвёрдый (64 грани)"),
                new("Эффект вставки", "Пробитие брони, урон по нежити; абразив"),
                new("Результат переработки", "Алмазный порошок"),
                new("Где встречается", "Глубокие шахты, подземелья и древние руины"),
                new("Инструмент для добычи", "Ювелирное мастерство высшего уровня; золотые или мифриловые оправы"),
                new("Применение", "Вставки в элитные латы и двуручные мечи; сырьё для алмазного порошка")
            ],
            Skills =
            [
                new("Ювелирное дело", "61-80")
            ]
        };

        /// <summary>
        /// Чёрный опал
        /// </summary>
        public static readonly ResourceRawGemDefinition BlackOpal = new()
        {
            Type = TResourceRawGems.BlackOpal,
            Id = nameof(TResourceRawGems.BlackOpal),
            Name = "Чёрный опал",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Тёмный камень с радужными всполохами при повороте; капризный в обработке"
            ],
            Properties =
            [
                new("Минерал", "Чёрный опал"),
                new("Тир", "4"),
                new("Стихия", "Тень / Хаос"),
                new("Твердость", "Высокая, капризный"),
                new("Эффект вставки", "Скрытность, критический урон из засады"),
                new("Где встречается", "Глубокие шахты, подземелья и древние руины"),
                new("Инструмент для добычи", "Ювелирное мастерство высшего уровня; золотые или мифриловые оправы"),
                new("Применение", "Перстни гильдии теней, вставки в кинжалы и бесшумные арбалеты")
            ],
            Skills =
            [
                new("Ювелирное дело", "61-80")
            ]
        };

        /// <summary>
        /// Лунный камень
        /// </summary>
        public static readonly ResourceRawGemDefinition Moonstone = new()
        {
            Type = TResourceRawGems.Moonstone,
            Id = nameof(TResourceRawGems.Moonstone),
            Name = "Лунный камень",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Минерал с серебристо-голубым сиянием; парный к Солнечному камню"
            ],
            Properties =
            [
                new("Минерал", "Адуляр"),
                new("Тир", "4"),
                new("Стихия", "Ночь"),
                new("Твердость", "Высокая"),
                new("Эффект вставки", "Бонус ко всем статам в ночное время"),
                new("Где встречается", "Глубокие шахты, подземелья и древние руины"),
                new("Инструмент для добычи", "Ювелирное мастерство высшего уровня; золотые или мифриловые оправы"),
                new("Применение", "Парные кольца и амулеты для стражей, разведчиков и оборотней")
            ],
            Skills =
            [
                new("Ювелирное дело", "61-80")
            ]
        };

        /// <summary>
        /// Солнечный камень
        /// </summary>
        public static readonly ResourceRawGemDefinition Sunstone = new()
        {
            Type = TResourceRawGems.Sunstone,
            Id = nameof(TResourceRawGems.Sunstone),
            Name = "Солнечный камень",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Минерал с золотисто-оранжевым сиянием; парный к Лунному камню"
            ],
            Properties =
            [
                new("Минерал", "Солнечный камень"),
                new("Тир", "4"),
                new("Стихия", "День"),
                new("Твердость", "Высокая"),
                new("Эффект вставки", "Бонус ко всем статам в дневное время"),
                new("Где встречается", "Глубокие шахты, подземелья и древние руины"),
                new("Инструмент для добычи", "Ювелирное мастерство высшего уровня; золотые или мифриловые оправы"),
                new("Применение", "Парные кольца и амулеты для стражей, разведчиков и оборотней")
            ],
            Skills =
            [
                new("Ювелирное дело", "61-80")
            ]
        };

        /// <summary>
        /// Слеза Дракона
        /// </summary>
        public static readonly ResourceRawGemDefinition DragonsTear = new()
        {
            Type = TResourceRawGems.DragonsTear,
            Id = nameof(TResourceRawGems.DragonsTear),
            Name = "Слеза Дракона",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Кристаллизованная капля древней драконьей крови, пульсирующая внутренним пламенем"
            ],
            Properties =
            [
                new("Минерал", "Огненное сердце"),
                new("Тир", "5"),
                new("Стихия", "Древний Огонь"),
                new("Твердость", "Экстремальная"),
                new("Эффект вставки", "Иммунитет к огню и драконьему страху; огненная волна при ударе"),
                new("Где встречается", "Гнёзда древних драконов, разломы реальности, глубины земли"),
                new("Применение", "Королевские регалии, инкрустация легендарных клинков")
            ],
            Skills =
            [
                new("Ювелирное дело", "81-100")
            ]
        };

        /// <summary>
        /// Звёздный сапфир
        /// </summary>
        public static readonly ResourceRawGemDefinition StarSapphire = new()
        {
            Type = TResourceRawGems.StarSapphire,
            Id = nameof(TResourceRawGems.StarSapphire),
            Name = "Звёздный сапфир",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Редчайший тёмно-фиолетовый камень; при свете вспыхивает шестилучевая звезда"
            ],
            Properties =
            [
                new("Минерал", "Осколок Пустоты"),
                new("Тир", "5"),
                new("Стихия", "Астрал / Пространство"),
                new("Твердость", "Экстремальная"),
                new("Эффект вставки", "Поглощение заклинаний; снижение затрат маны на 25%"),
                new("Результат переработки", "Сердце Голема"),
                new("Где встречается", "Разломы реальности, гнёзда древних драконов, глубины земли"),
                new("Применение", "Венцы архимагов, артефактные посохи, ядро для оживления големов")
            ],
            Skills =
            [
                new("Ювелирное дело", "81-100")
            ]
        };

        /// <summary>
        /// Философский кристалл
        /// </summary>
        public static readonly ResourceRawGemDefinition PhilosophersCrystal = new()
        {
            Type = TResourceRawGems.PhilosophersCrystal,
            Id = nameof(TResourceRawGems.PhilosophersCrystal),
            Name = "Философский кристалл",
            Domain = TResourceRawDomain.Gems,
            Characteristics =
            [
                "Идеально прозрачный многогранник, выращенный Великим Алхимиком и Великим Ювелиром",
                "Объединяет свойства всех стихий и усиливает соседние руны"
            ],
            Properties =
            [
                new("Минерал", "Квинтэссенция"),
                new("Тир", "5"),
                new("Стихия", "Все стихии"),
                new("Твердость", "Синтетический"),
                new("Эффект вставки", "Усиливает все руны и чары предмета на 50%"),
                new("Где встречается", "Синтетический; выращен совместно Великим Алхимиком и Великим Ювелиром"),
                new("Применение", "Финальный компонент реликвий бессмертия и оружия богов")
            ],
            Skills =
            [
                new("Ювелирное дело", "81-100")
            ]
        };

        /// <summary>
        /// Список всех драгоценных камней
        /// </summary>
        public static readonly ResourceRawGemDefinition[] All =
        [
            Amber,
            RiverPearl,
            Agate,
            RockCrystal,
            Garnet,
            Amethyst,
            Ruby,
            Sapphire,
            Emerald,
            Diamond,
            BlackOpal,
            Moonstone,
            Sunstone,
            DragonsTear,
            StarSapphire,
            PhilosophersCrystal
        ];
        #endregion
    }
}
