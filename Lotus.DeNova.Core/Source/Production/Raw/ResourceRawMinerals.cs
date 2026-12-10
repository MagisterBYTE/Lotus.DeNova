namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Минералы
    /// </summary>
    public enum TResourceRawMinerals
    {
        /// <summary>
        /// Торф
        /// </summary>
        Peat,

        /// <summary>
        /// Каменный уголь
        /// </summary>
        Coal,

        /// <summary>
        /// Каменная соль
        /// </summary>
        RockSalt,

        /// <summary>
        /// Кварцевый песок
        /// </summary>
        QuartzSand,

        /// <summary>
        /// Кристаллический кварц
        /// </summary>
        CrystalQuartz,

        /// <summary>
        /// Обсидиан (вулканическое стекло)
        /// </summary>
        Obsidian,

        /// <summary>
        /// Серный колчедан (пирит)
        /// </summary>
        Pyrite,

        /// <summary>
        /// Киноварь
        /// </summary>
        Cinnabar,

        /// <summary>
        /// Лазурит
        /// </summary>
        LapisLazuli,

        /// <summary>
        /// Малахит
        /// </summary>
        Malachite,

        /// <summary>
        /// Охра
        /// </summary>
        Ochre,

        /// <summary>
        /// Плавиковый шпат (флюорит)
        /// </summary>
        Fluorite
    }

    /// <summary>
    /// Определение минерала
    /// </summary>
    public class ResourceRawMineralDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип минерала
        /// </summary>
        public TResourceRawMinerals Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения всех минералов
    /// </summary>
    public static class ResourceRawMineralDefinitions
    {
        #region Fields
        /// <summary>
        /// Торф
        /// </summary>
        public static readonly ResourceRawMineralDefinition Peat = new()
        {
            Type = TResourceRawMinerals.Peat,
            Id = nameof(TResourceRawMinerals.Peat),
            Name = "Торф",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Плотные, спрессованные и высушенные пласты перегнивших болотных растений",
                "Тяжёлый и влажный в сыром виде"
            ],
            Properties =
            [
                new("Результат переработки", "Сушёный торф / Брикет"),
                new("Где встречается", "Торфяники и болотные клетки"),
                new("Инструмент для добычи", "Лопата"),
                new("Применение", "Дешёвое топливо, удобрение для ферм")
            ],
            Skills = []
        };

        /// <summary>
        /// Каменный уголь
        /// </summary>
        public static readonly ResourceRawMineralDefinition Coal = new()
        {
            Type = TResourceRawMinerals.Coal,
            Id = nameof(TResourceRawMinerals.Coal),
            Name = "Каменный уголь",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Тяжёлые блестящие чёрные камни, добываемые в глубоких подземных пластах"
            ],
            Properties =
            [
                new("Результат переработки", "Кокс"),
                new("Где встречается", "Угольные пласты и выходы породы"),
                new("Применение", "Мощное топливо для стали, компонент пороха и взрывчатки")
            ],
            Skills = []
        };

        /// <summary>
        /// Каменная соль
        /// </summary>
        public static readonly ResourceRawMineralDefinition RockSalt = new()
        {
            Type = TResourceRawMinerals.RockSalt,
            Id = nameof(TResourceRawMinerals.RockSalt),
            Name = "Каменная соль",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Грязная сырая соль с соляных пластов и солончаков"
            ],
            Properties =
            [
                new("Результат переработки", "Очищенная соль"),
                new("Где встречается", "Соляные пласты, солончаки, соляные шахты"),
                new("Месторождение", "Соляная шахта / Соляная ломка"),
                new("Применение", "Солонина и консервы, выделка шкур")
            ],
            Skills = []
        };

        /// <summary>
        /// Кварцевый песок
        /// </summary>
        public static readonly ResourceRawMineralDefinition QuartzSand = new()
        {
            Type = TResourceRawMinerals.QuartzSand,
            Id = nameof(TResourceRawMinerals.QuartzSand),
            Name = "Кварцевый песок",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Светлый сыпучий песок из разрушенных кварцевых пород"
            ],
            Properties =
            [
                new("Результат переработки", "Стекло"),
                new("Где встречается", "Кварцевые жилы, наносы и открытые выемки"),
                new("Инструмент для добычи", "Лопата"),
                new("Применение", "Стекло, алхимическая посуда, связка с флюоритом для оптики")
            ],
            Skills = []
        };

        /// <summary>
        /// Кристаллический кварц
        /// </summary>
        public static readonly ResourceRawMineralDefinition CrystalQuartz = new()
        {
            Type = TResourceRawMinerals.CrystalQuartz,
            Id = nameof(TResourceRawMinerals.CrystalQuartz),
            Name = "Кристаллический кварц",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Прозрачные или молочные кристаллы кварца в горных жилах"
            ],
            Properties =
            [
                new("Результат переработки", "Ограненный кристалл / Стекло"),
                new("Где встречается", "Кварцевые жилы в горах"),
                new("Инструмент для добычи", "Ювелирное зубило"),
                new("Применение", "Линзы, магические фокусировщики, алхимическая посуда")
            ],
            Skills = []
        };

        /// <summary>
        /// Обсидиан
        /// </summary>
        public static readonly ResourceRawMineralDefinition Obsidian = new()
        {
            Type = TResourceRawMinerals.Obsidian,
            Id = nameof(TResourceRawMinerals.Obsidian),
            Name = "Обсидиан",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Вулканическое стекло: тёмные глыбы, которые не плавят, а колют"
            ],
            Properties =
            [
                new("Минерал", "Вулканическое стекло"),
                new("Результат переработки", "Обсидиановые пластины / Лезвия"),
                new("Где встречается", "Вулканические и редкие клетки, обсидиановые разломы"),
                new("Месторождение", "Обсидиановый разлом"),
                new("Инструмент для добычи", "Костяной / Деревянный отжимник, Медное зубило или Ювелирная кирка"),
                new("Применение", "Сверх-острое хрупкое оружие, ритуальные ножи и артефакты")
            ],
            Skills = []
        };

        /// <summary>
        /// Серный колчедан
        /// </summary>
        public static readonly ResourceRawMineralDefinition Pyrite = new()
        {
            Type = TResourceRawMinerals.Pyrite,
            Id = nameof(TResourceRawMinerals.Pyrite),
            Name = "Серный колчедан",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Золотистые кубические камни (пирит), пахнущие серным дымом при ударе",
                "Часто побочный дроп при добыче железной руды или угля"
            ],
            Properties =
            [
                new("Минерал", "Пирит"),
                new("Результат переработки", "Сера / Купорос"),
                new("Инструмент для добычи", "Кирка(3)"),
                new("Применение", "Огниво, зажигательные смеси, алхимия, порох")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "2")
            ]
        };

        /// <summary>
        /// Киноварь
        /// </summary>
        public static readonly ResourceRawMineralDefinition Cinnabar = new()
        {
            Type = TResourceRawMinerals.Cinnabar,
            Id = nameof(TResourceRawMinerals.Cinnabar),
            Name = "Киноварь",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Ядовито-красные кристаллы киновари"
            ],
            Properties =
            [
                new("Результат переработки", "Алый пигмент / Ртуть"),
                new("Где встречается", "Утёсы Сокора и мыс Ашур (Вестерман), вулканические трещины Эстахара и клифы Фергарии"),
                new("Инструмент для добычи", "Кирка(2)"),
                new("Применение", "Алые знамена и элитная одежда; алхимические зелья и яды из ртути; сакральная тушь")
            ],
            Skills =
            [
                new("Кузнечное/металлургическое дело", "2")
            ]
        };

        /// <summary>
        /// Лазурит
        /// </summary>
        public static readonly ResourceRawMineralDefinition LapisLazuli = new()
        {
            Type = TResourceRawMinerals.LapisLazuli,
            Id = nameof(TResourceRawMinerals.LapisLazuli),
            Name = "Лазурит",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Куски глубокого синего лазурита из высокогорных жил"
            ],
            Properties =
            [
                new("Результат переработки", "Ультрамарин"),
                new("Где встречается", "Лазуритовые жилы в высокогорье"),
                new("Инструмент для добычи", "Кирка(2)"),
                new("Применение", "Магические чернила и свитки; королевские плащи для репутации у ярла")
            ],
            Skills = []
        };

        /// <summary>
        /// Малахит
        /// </summary>
        public static readonly ResourceRawMineralDefinition Malachite = new()
        {
            Type = TResourceRawMinerals.Malachite,
            Id = nameof(TResourceRawMinerals.Malachite),
            Name = "Малахит",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Ярко-зелёный узорчатый камень, почти всегда соседствующий с медными рудами"
            ],
            Properties =
            [
                new("Результат переработки", "Изумрудный пигмент / Полированный малахит"),
                new("Где встречается", "Малахитовые жилы и медные месторождения"),
                new("Инструмент для добычи", "Кирка(2)"),
                new("Применение", "Зелёная краска и ткани для маскировки; ювелирные вставки и амулеты")
            ],
            Skills = []
        };

        /// <summary>
        /// Охра
        /// </summary>
        public static readonly ResourceRawMineralDefinition Ochre = new()
        {
            Type = TResourceRawMinerals.Ochre,
            Id = nameof(TResourceRawMinerals.Ochre),
            Name = "Охра",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Землистая охра — дешёвый желто-рыжий краситель с поверхности"
            ],
            Properties =
            [
                new("Результат переработки", "Жёлтый / Красный охристый порошок"),
                new("Где встречается", "Залежи охры на глинистых и песчаных клетках"),
                new("Инструмент для добычи", "Лопата"),
                new("Применение", "Массовая краска для щитов и тканей; пропитка дерева от гниения")
            ],
            Skills = []
        };

        /// <summary>
        /// Плавиковый шпат
        /// </summary>
        public static readonly ResourceRawMineralDefinition Fluorite = new()
        {
            Type = TResourceRawMinerals.Fluorite,
            Id = nameof(TResourceRawMinerals.Fluorite),
            Name = "Плавиковый шпат",
            Domain = TResourceRawDomain.Minerals,
            Characteristics =
            [
                "Разноцветные полупрозрачные кристаллы флюорита",
                "Светится при нагревании и в темноте"
            ],
            Properties =
            [
                new("Минерал", "Флюорит"),
                new("Результат переработки", "Металлургический флюс / Оптическое и травлёное стекло"),
                new("Где встречается", "Флюоритовые жилы, часто рядом с рудами металлов и кварцем"),
                new("Применение", "Флюс для стали и метеоритного железа, линзы, светящиеся руны и фонари")
            ],
            Skills = []
        };

        /// <summary>
        /// Список всех минералов
        /// </summary>
        public static readonly ResourceRawMineralDefinition[] All =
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
