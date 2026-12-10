namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Определение сооружения природного узла ресурса
    /// </summary>
    public class ConstructionNodeDefinition : ConstructionDefinition
    {
        /// <summary>
        /// Тип сооружения природного узла
        /// </summary>
        public TResourceNodeConstructionType Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения сооружений природных узлов
    /// </summary>
    public static class ConstructionNodeDefinitions
    {
        #region Fields
        /// <summary>
        /// Открытая выемка I
        /// </summary>
        public static readonly ConstructionNodeDefinition OpenIncision1 = new()
        {
            Type = TResourceNodeConstructionType.OpenIncision,
            Id = "OpenIncision_1",
            Name = "Открытая выемка",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Простейшая копанка на поверхности для россыпей и пластов"
            ],
            Properties =
            [
                new("Назначение", "Стартовая добыча с поверхности"),
                new("Требования", "Лопаты, минимальный труд")
            ]
        };

        /// <summary>
        /// Открытая выемка II
        /// </summary>
        public static readonly ConstructionNodeDefinition OpenIncision2 = new()
        {
            Type = TResourceNodeConstructionType.OpenIncision,
            Id = "OpenIncision_2",
            Name = "Открытая выемка",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Расширенный открытый разрез с отвалами и подъездными путями"
            ],
            Properties =
            [
                new("Назначение", "Увеличенная добыча россыпей и пластов"),
                new("Требования", "Бревна, канаты, больше рабочих")
            ]
        };

        /// <summary>
        /// Открытая выемка III
        /// </summary>
        public static readonly ConstructionNodeDefinition OpenIncision3 = new()
        {
            Type = TResourceNodeConstructionType.OpenIncision,
            Id = "OpenIncision_3",
            Name = "Открытая выемка",
            Tier = TResourceTier.Node,
            Level = 3,
            Characteristics =
            [
                "Крупный карьерный разрез с организованной выемкой и вывозом породы"
            ],
            Properties =
            [
                new("Назначение", "Максимальная поверхностная добыча"),
                new("Требования", "Крепи, телеги, постоянная смена рудокопов")
            ]
        };

        /// <summary>
        /// Старательский стан
        /// </summary>
        public static readonly ConstructionNodeDefinition PlacerWorks1 = new()
        {
            Type = TResourceNodeConstructionType.PlacerWorks,
            Id = "PlacerWorks_1",
            Name = "Старательский стан",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Лагерь промывальщиков с лотками и простейшими желобами для речных россыпей"
            ],
            Properties =
            [
                new("Назначение", "Ручная промывка самородного песка"),
                new("Требования", "Старательские лотки, навесы")
            ]
        };

        /// <summary>
        /// Гидромонитор
        /// </summary>
        public static readonly ConstructionNodeDefinition PlacerWorks2 = new()
        {
            Type = TResourceNodeConstructionType.PlacerWorks,
            Id = "PlacerWorks_2",
            Name = "Гидромонитор",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Водяные пушки и шлюзы, размывающие наносы и направляющие песок в промывочные желоба"
            ],
            Properties =
            [
                new("Назначение", "Механизированная промывка россыпей"),
                new("Требования", "Водовод, насосы, шлюзы")
            ]
        };

        /// <summary>
        /// Драга
        /// </summary>
        public static readonly ConstructionNodeDefinition PlacerWorks3 = new()
        {
            Type = TResourceNodeConstructionType.PlacerWorks,
            Id = "PlacerWorks_3",
            Name = "Драга",
            Tier = TResourceTier.Node,
            Level = 3,
            Characteristics =
            [
                "Плавучая или береговая драга, черпающая речные отложения и промывающая их на борту"
            ],
            Properties =
            [
                new("Назначение", "Массовая добыча самородного песка"),
                new("Требования", "Корпус драги, черпаковая цепь, промывочный стол")
            ]
        };

        /// <summary>
        /// Болотный рудник I
        /// </summary>
        public static readonly ConstructionNodeDefinition SwampMine1 = new()
        {
            Type = TResourceNodeConstructionType.SwampMine,
            Id = "SwampMine_1",
            Name = "Болотный рудник",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Простейшие гати и копанки на торфяниках для сбора болотной руды"
            ],
            Properties =
            [
                new("Назначение", "Добыча болотной железной руды"),
                new("Требования", "Лопаты, деревянные настилы")
            ]
        };

        /// <summary>
        /// Болотный рудник II
        /// </summary>
        public static readonly ConstructionNodeDefinition SwampMine2 = new()
        {
            Type = TResourceNodeConstructionType.SwampMine,
            Id = "SwampMine_2",
            Name = "Болотный рудник",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Укреплённые мостки и отстойники для промывки ржавых комьев"
            ],
            Properties =
            [
                new("Назначение", "Стабильная добыча на топях"),
                new("Требования", "Бревна, канаты, корзины")
            ]
        };

        /// <summary>
        /// Болотный рудник III
        /// </summary>
        public static readonly ConstructionNodeDefinition SwampMine3 = new()
        {
            Type = TResourceNodeConstructionType.SwampMine,
            Id = "SwampMine_3",
            Name = "Болотный рудник",
            Tier = TResourceTier.Node,
            Level = 3,
            Characteristics =
            [
                "Система дамб и черпаков для непрерывного сбора руды со дна топей"
            ],
            Properties =
            [
                new("Назначение", "Максимальная добыча в болотах"),
                new("Требования", "Дамбы, черпаки, постоянный дозор")
            ]
        };

        /// <summary>
        /// Соляная ломка
        /// </summary>
        public static readonly ConstructionNodeDefinition SaltWorks1 = new()
        {
            Type = TResourceNodeConstructionType.SaltWorks,
            Id = "SaltWorks_1",
            Name = "Соляная ломка",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Открытая выемка соляного пласта или солончака, где соль рубят пластами и вывозят на носилках"
            ],
            Properties =
            [
                new("Назначение", "Добыча сырой каменной соли"),
                new("Требования", "Кирки, клинья, навесы от дождя")
            ]
        };

        /// <summary>
        /// Соляные варницы
        /// </summary>
        public static readonly ConstructionNodeDefinition SaltWorks2 = new()
        {
            Type = TResourceNodeConstructionType.SaltWorks,
            Id = "SaltWorks_2",
            Name = "Соляные варницы",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Череда плоских котлов и каналов, где рассол выпаривают на торфе или дровах до белых кристаллов"
            ],
            Properties =
            [
                new("Назначение", "Выпарка и первичная очистка соли у месторождения"),
                new("Требования", "Котлы, топливо, каналы для рассола")
            ]
        };

        /// <summary>
        /// Каменоломня I
        /// </summary>
        public static readonly ConstructionNodeDefinition Quarry1 = new()
        {
            Type = TResourceNodeConstructionType.Quarry,
            Id = "Quarry_1",
            Name = "Каменоломня",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Глиняный карьер или неглубокая ломка камня у поверхности"
            ],
            Properties =
            [
                new("Назначение", "Добыча камня, глины и поверхностных жил"),
                new("Требования", "Кирки, клинья")
            ]
        };

        /// <summary>
        /// Каменоломня II
        /// </summary>
        public static readonly ConstructionNodeDefinition Quarry2 = new()
        {
            Type = TResourceNodeConstructionType.Quarry,
            Id = "Quarry_2",
            Name = "Каменоломня",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Уступчатая каменоломня с разметкой блоков и отвалом пустой породы"
            ],
            Properties =
            [
                new("Назначение", "Добыча монолитов и строительных пород"),
                new("Требования", "Брусья, рычаги, больше каменотёсов")
            ]
        };

        /// <summary>
        /// Каменоломня III
        /// </summary>
        public static readonly ConstructionNodeDefinition Quarry3 = new()
        {
            Type = TResourceNodeConstructionType.Quarry,
            Id = "Quarry_3",
            Name = "Каменоломня",
            Tier = TResourceTier.Node,
            Level = 3,
            Characteristics =
            [
                "Крупная каменоломня с лебёдками для подъёма тяжёлых блоков"
            ],
            Properties =
            [
                new("Назначение", "Ускоренная добыча гранита, мрамора и кристаллита"),
                new("Требования", "Тросы, блоки, лебёдки")
            ]
        };

        /// <summary>
        /// Неглубокая шахта I
        /// </summary>
        public static readonly ConstructionNodeDefinition ShallowShaft1 = new()
        {
            Type = TResourceNodeConstructionType.ShallowShaft,
            Id = "ShallowShaft_1",
            Name = "Неглубокая шахта",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Короткий шурф с простейшей крепью для выхода на неглубокие жилы"
            ],
            Properties =
            [
                new("Назначение", "Доступ к верхним горизонтам руд"),
                new("Требования", "Кирки, бревенчатая крепь")
            ]
        };

        /// <summary>
        /// Неглубокая шахта II
        /// </summary>
        public static readonly ConstructionNodeDefinition ShallowShaft2 = new()
        {
            Type = TResourceNodeConstructionType.ShallowShaft,
            Id = "ShallowShaft_2",
            Name = "Неглубокая шахта",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Шахтный ствол средней глубины с вентиляцией и тачкой для выноса породы"
            ],
            Properties =
            [
                new("Назначение", "Стабильная добыча на средних горизонтах"),
                new("Требования", "Крепи, канаты, опытные рудокопы")
            ]
        };

        /// <summary>
        /// Неглубокая шахта III
        /// </summary>
        public static readonly ConstructionNodeDefinition ShallowShaft3 = new()
        {
            Type = TResourceNodeConstructionType.ShallowShaft,
            Id = "ShallowShaft_3",
            Name = "Неглубокая шахта",
            Tier = TResourceTier.Node,
            Level = 3,
            Characteristics =
            [
                "Развитая неглубокая шахта с несколькими забоями и подъёмом породы"
            ],
            Properties =
            [
                new("Назначение", "Максимальная отдача верхних жил"),
                new("Требования", "Крепи, канаты, сменные бригады")
            ]
        };

        /// <summary>
        /// Укреплённая шахта I
        /// </summary>
        public static readonly ConstructionNodeDefinition FortifiedMine1 = new()
        {
            Type = TResourceNodeConstructionType.FortifiedMine,
            Id = "FortifiedMine_1",
            Name = "Укреплённая шахта",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Шахта с бревенчатыми крепями и канатами для доступа к глубоким жилам"
            ],
            Properties =
            [
                new("Назначение", "Открытие глубоких жил железа, флюорита и самоцветов"),
                new("Требования", "Бревна, крепи, канаты")
            ]
        };

        /// <summary>
        /// Укреплённая шахта II
        /// </summary>
        public static readonly ConstructionNodeDefinition FortifiedMine2 = new()
        {
            Type = TResourceNodeConstructionType.FortifiedMine,
            Id = "FortifiedMine_2",
            Name = "Укреплённая шахта",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Многоуровневая шахта с усиленной крепью и дополнительными слотами рудокопов"
            ],
            Properties =
            [
                new("Назначение", "Расширенная добыча на глубоких горизонтах"),
                new("Требования", "Брус, канаты, опытные бригады")
            ]
        };

        /// <summary>
        /// Укреплённая шахта III
        /// </summary>
        public static readonly ConstructionNodeDefinition FortifiedMine3 = new()
        {
            Type = TResourceNodeConstructionType.FortifiedMine,
            Id = "FortifiedMine_3",
            Name = "Укреплённая шахта",
            Tier = TResourceTier.Node,
            Level = 3,
            Characteristics =
            [
                "Крупная укреплённая шахта с полной крепью, подъёмом и большим числом рабочих мест"
            ],
            Properties =
            [
                new("Назначение", "Максимальная глубокая добыча руд и минералов"),
                new("Требования", "Массивные крепи, канаты, постоянная охрана")
            ]
        };

        /// <summary>
        /// Глубокий забой I
        /// </summary>
        public static readonly ConstructionNodeDefinition DeepBorehole1 = new()
        {
            Type = TResourceNodeConstructionType.DeepBorehole,
            Id = "DeepBorehole_1",
            Name = "Глубокий забой",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Глубокий забой с ручными лебёдками для подъёма тяжёлых монолитов"
            ],
            Properties =
            [
                new("Назначение", "Добыча тяжёлых блоков камня и кристаллита"),
                new("Требования", "Тросы, блоки, лебёдки")
            ]
        };

        /// <summary>
        /// Глубокий забой II
        /// </summary>
        public static readonly ConstructionNodeDefinition DeepBorehole2 = new()
        {
            Type = TResourceNodeConstructionType.DeepBorehole,
            Id = "DeepBorehole_2",
            Name = "Глубокий забой",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Усиленный забой с системой блоков для ускоренного подъёма монолитов"
            ],
            Properties =
            [
                new("Назначение", "Ускоренная добыча гранита, мрамора и кристаллита"),
                new("Требования", "Тросы, блоки, усиленные лебёдки")
            ]
        };

        /// <summary>
        /// Глубокий забой III
        /// </summary>
        public static readonly ConstructionNodeDefinition DeepBorehole3 = new()
        {
            Type = TResourceNodeConstructionType.DeepBorehole,
            Id = "DeepBorehole_3",
            Name = "Глубокий забой",
            Tier = TResourceTier.Node,
            Level = 3,
            Characteristics =
            [
                "Полностью оснащённый глубокий забой с лебёдками и направляющими для тяжёлых монолитов"
            ],
            Properties =
            [
                new("Назначение", "Максимальная скорость добычи тяжёлых пород"),
                new("Требования", "Тросы, блоки, лебёдки, опытные бригады")
            ]
        };

        /// <summary>
        /// Обсерватория
        /// </summary>
        public static readonly ConstructionNodeDefinition SkyfallWorks1 = new()
        {
            Type = TResourceNodeConstructionType.SkyfallWorks,
            Id = "SkyfallWorks_1",
            Name = "Обсерватория",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Каменный круг на краю кратера Голгарда, где следят за пульсацией Шрама Эфира и отмечают выходы небесной руды"
            ],
            Properties =
            [
                new("Назначение", "Поиск и привязка глыб небесного железа"),
                new("Требования", "Рунные зеркала, мифрило-адамантиновые кирки")
            ]
        };

        /// <summary>
        /// Горнило Шрама
        /// </summary>
        public static readonly ConstructionNodeDefinition SkyfallWorks2 = new()
        {
            Type = TResourceNodeConstructionType.SkyfallWorks,
            Id = "SkyfallWorks_2",
            Name = "Горнило Шрама",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Укреплённый кратерный чертог, где рунный резонатор вытягивает оплавленные глыбы из пород Шрама Эфира"
            ],
            Properties =
            [
                new("Назначение", "Извлечение небесного железа из аномалии Голгарда"),
                new("Требования", "Рунный резонатор, крепь из базальта и свинца")
            ]
        };

        /// <summary>
        /// Астральный экстрактор
        /// </summary>
        public static readonly ConstructionNodeDefinition VeilWorks1 = new()
        {
            Type = TResourceNodeConstructionType.VeilWorks,
            Id = "VeilWorks_1",
            Name = "Астральный экстрактор",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Рунный остов с эфирным сифоном, вытягивающий радужные друзы там, где истончается Завеса миров"
            ],
            Properties =
            [
                new("Назначение", "Сбор эфирного кристаллита на границах миров"),
                new("Требования", "Эфирный сифон, мифриловая кирка с рунами привязки")
            ]
        };

        /// <summary>
        /// Чертог трёх миров
        /// </summary>
        public static readonly ConstructionNodeDefinition VeilWorks2 = new()
        {
            Type = TResourceNodeConstructionType.VeilWorks,
            Id = "VeilWorks_2",
            Name = "Чертог трёх миров",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Купольный святилищный зал, удерживающий тонкую щель между Астральным, Физическим и Ментальным мирами для устойчивого сбора сфер"
            ],
            Properties =
            [
                new("Назначение", "Устойчивая добыча астральной руды и осколков сфер"),
                new("Требования", "Рунные якоря Завесы, хрустальные сосуды, охрана святилища")
            ]
        };

        /// <summary>
        /// Лесопильный лагерь I
        /// </summary>
        public static readonly ConstructionNodeDefinition LoggingCamp1 = new()
        {
            Type = TResourceNodeConstructionType.LoggingCamp,
            Id = "LoggingCamp_1",
            Name = "Лесопильный лагерь",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Простой стан лесорубов: сбор валежника, рубка тонкомера и штабелирование брёвен"
            ],
            Properties =
            [
                new("Назначение", "Стартовая заготовка древесины"),
                new("Режим", "Лесоповал"),
                new("Требования", "Топоры, навесы, волокуши")
            ]
        };

        /// <summary>
        /// Лесопильный лагерь II
        /// </summary>
        public static readonly ConstructionNodeDefinition LoggingCamp2 = new()
        {
            Type = TResourceNodeConstructionType.LoggingCamp,
            Id = "LoggingCamp_2",
            Name = "Лесопильный лагерь",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Укреплённый лагерь с пилорамой на конной или водяной тяге и вывозом деловой древесины"
            ],
            Properties =
            [
                new("Назначение", "Массовая рубка и первичная распиловка"),
                new("Режим", "Лесоповал"),
                new("Требования", "Пилы, упряжь, штабеля сушки")
            ]
        };

        /// <summary>
        /// Лесничество
        /// </summary>
        public static readonly ConstructionNodeDefinition ForestryWorks1 = new()
        {
            Type = TResourceNodeConstructionType.ForestryWorks,
            Id = "ForestryWorks_1",
            Name = "Лесничество",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Усадьба лесничего: учёт пород, охрана чащи и сбор побочных даров без истощения леса"
            ],
            Properties =
            [
                new("Назначение", "Промысел коры, живицы, мёда и трав"),
                new("Режим", "Промысел / Сбор"),
                new("Требования", "Обходные тропы, борти, скребки для коры")
            ]
        };

        /// <summary>
        /// Смолокурня
        /// </summary>
        public static readonly ConstructionNodeDefinition ForestryWorks2 = new()
        {
            Type = TResourceNodeConstructionType.ForestryWorks,
            Id = "ForestryWorks_2",
            Name = "Смолокурня",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Печи и котлы у кромки леса для перегонки живицы в дёготь и скипидар при бережном промысле"
            ],
            Properties =
            [
                new("Назначение", "Перегонка смолы и устойчивый побочный промысел"),
                new("Режим", "Промысел / Сбор"),
                new("Требования", "Котлы, топливо, бочки под дёготь")
            ]
        };

        /// <summary>
        /// Луга
        /// </summary>
        public static readonly ConstructionNodeDefinition FieldWorks1 = new()
        {
            Type = TResourceNodeConstructionType.FieldWorks,
            Id = "FieldWorks_1",
            Name = "Луга",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Открытые луга и покосы: сено, выпас и лёгкий сбор дикорастущих трав"
            ],
            Properties =
            [
                new("Назначение", "Фураж, покос и травяной сбор"),
                new("Требования", "Косы, изгородь, стога")
            ]
        };

        /// <summary>
        /// Пашня
        /// </summary>
        public static readonly ConstructionNodeDefinition FieldWorks2 = new()
        {
            Type = TResourceNodeConstructionType.FieldWorks,
            Id = "FieldWorks_2",
            Name = "Пашня",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Распаханное поле с орошением и амбаром: зерно, технические культуры и запас семян"
            ],
            Properties =
            [
                new("Назначение", "Устойчивое земледелие и подготовка волокна"),
                new("Требования", "Соха, каналы орошения, амбар, трепальня")
            ]
        };

        /// <summary>
        /// Грибной грот
        /// </summary>
        public static readonly ConstructionNodeDefinition MushroomCave1 = new()
        {
            Type = TResourceNodeConstructionType.MushroomCave,
            Id = "MushroomCave_1",
            Name = "Грибной грот",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Сырой грот с компостом и торфом для разведения съедобных и светящихся грибов"
            ],
            Properties =
            [
                new("Назначение", "Подземное грибоводство"),
                new("Требования", "Торф, компост, влажность")
            ]
        };

        /// <summary>
        /// Подземная ферма
        /// </summary>
        public static readonly ConstructionNodeDefinition MushroomCave2 = new()
        {
            Type = TResourceNodeConstructionType.MushroomCave,
            Id = "MushroomCave_2",
            Name = "Подземная ферма",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Расширенная подземная ферма грибов и загон квамов на стабильном корме"
            ],
            Properties =
            [
                new("Назначение", "Автономный корм для квамов и запас без дыма"),
                new("Требования", "Компост, освещение без факелов, охрана грота")
            ]
        };

        /// <summary>
        /// Охотничий стан
        /// </summary>
        public static readonly ConstructionNodeDefinition HuntWorks1 = new()
        {
            Type = TResourceNodeConstructionType.HuntWorks,
            Id = "HuntWorks_1",
            Name = "Охотничий стан",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Простой стан на звериных тропах: следопыты, капканы и разделка дичи"
            ],
            Properties =
            [
                new("Назначение", "Охота и пушной промысел"),
                new("Требования", "Охотники, капканы, соль для первичной консервации")
            ]
        };

        /// <summary>
        /// Звероловный лагерь
        /// </summary>
        public static readonly ConstructionNodeDefinition HuntWorks2 = new()
        {
            Type = TResourceNodeConstructionType.HuntWorks,
            Id = "HuntWorks_2",
            Name = "Звероловный лагерь",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Укреплённый лагерь с лабазом: устойчивый промысел шкур, рогов и сухожилий"
            ],
            Properties =
            [
                new("Назначение", "Стабильный охотничий и пушной промысел"),
                new("Требования", "Лабаз, опытные следопыты, контроль популяции зверя")
            ]
        };

        /// <summary>
        /// Загон
        /// </summary>
        public static readonly ConstructionNodeDefinition PastureWorks1 = new()
        {
            Type = TResourceNodeConstructionType.PastureWorks,
            Id = "PastureWorks_1",
            Name = "Загон",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Огороженный загон на лугу: молоко, шерсть и навоз при наличии фуража"
            ],
            Properties =
            [
                new("Назначение", "Начальное скотоводство"),
                new("Требования", "Изгородь, фураж, пастухи")
            ]
        };

        /// <summary>
        /// Пастбище
        /// </summary>
        public static readonly ConstructionNodeDefinition PastureWorks2 = new()
        {
            Type = TResourceNodeConstructionType.PastureWorks,
            Id = "PastureWorks_2",
            Name = "Пастбище",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Расширенное пастбище: устойчивый поток молока, шерсти и тяглового скота"
            ],
            Properties =
            [
                new("Назначение", "Скотоводство и разведение волов / лошадей"),
                new("Требования", "Большой выгон, сено/овёс, водопой")
            ]
        };

        /// <summary>
        /// Застава охотников
        /// </summary>
        public static readonly ConstructionNodeDefinition MonsterHunt1 = new()
        {
            Type = TResourceNodeConstructionType.MonsterHunt,
            Id = "MonsterHunt_1",
            Name = "Застава охотников",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Укреплённая застава у логова: вылазки за трофейными шкурами и железами"
            ],
            Properties =
            [
                new("Назначение", "Охота на альфа-хищников"),
                new("Требования", "Охотники на чудовищ, оружие, зелья")
            ]
        };

        /// <summary>
        /// Лагерь охотников на чудовищ
        /// </summary>
        public static readonly ConstructionNodeDefinition MonsterHunt2 = new()
        {
            Type = TResourceNodeConstructionType.MonsterHunt,
            Id = "MonsterHunt_2",
            Name = "Лагерь охотников на чудовищ",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Постоянный лагерь у опасной клетки: регулярный сбор трофеев и алхимического сырья"
            ],
            Properties =
            [
                new("Назначение", "Стабильный трофейный промысел"),
                new("Требования", "Герои/охотники, укрепления, алхимический стол")
            ]
        };

        /// <summary>
        /// Коконный двор
        /// </summary>
        public static readonly ConstructionNodeDefinition SpiderWorks1 = new()
        {
            Type = TResourceNodeConstructionType.SpiderWorks,
            Id = "SpiderWorks_1",
            Name = "Коконный двор",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Огороженный участок у коконов после зачистки матки: сбор паутины под охраной"
            ],
            Properties =
            [
                new("Назначение", "Сбор паутины-сырца"),
                new("Требования", "Зачистка логова, охотники или маги на охране")
            ]
        };

        /// <summary>
        /// Паутинный двор
        /// </summary>
        public static readonly ConstructionNodeDefinition SpiderWorks2 = new()
        {
            Type = TResourceNodeConstructionType.SpiderWorks,
            Id = "SpiderWorks_2",
            Name = "Паутинный двор",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Управляемое логово: регулярный съём паутины и желёз без полного истребления роя"
            ],
            Properties =
            [
                new("Назначение", "Стабильный сбор паутины и яда"),
                new("Требования", "Постоянная охрана, клетки для коконов, противоядия")
            ]
        };

        /// <summary>
        /// Борть
        /// </summary>
        public static readonly ConstructionNodeDefinition Apiary1 = new()
        {
            Type = TResourceNodeConstructionType.Apiary,
            Id = "Apiary_1",
            Name = "Борть",
            Tier = TResourceTier.Node,
            Level = 1,
            Characteristics =
            [
                "Дикая или поставленная борть у цветов и опушки: соты и прополис"
            ],
            Properties =
            [
                new("Назначение", "Начальное пчеловодство"),
                new("Требования", "Бортник, соседство с цветами или лесом")
            ]
        };

        /// <summary>
        /// Пасека
        /// </summary>
        public static readonly ConstructionNodeDefinition Apiary2 = new()
        {
            Type = TResourceNodeConstructionType.Apiary,
            Id = "Apiary_2",
            Name = "Пасека",
            Tier = TResourceTier.Node,
            Level = 2,
            Characteristics =
            [
                "Ульи на лугу: больше мёда и бонус опыления соседним полям и садам"
            ],
            Properties =
            [
                new("Назначение", "Пчеловодство и опыление соседних клеток"),
                new("Требования", "Ульи, бортник, соседство с пашней или лесом")
            ]
        };

        /// <summary>
        /// Список всех сооружений природных узлов
        /// </summary>
        public static readonly ConstructionNodeDefinition[] All =
        [
            OpenIncision1,
            OpenIncision2,
            OpenIncision3,
            PlacerWorks1,
            PlacerWorks2,
            PlacerWorks3,
            SwampMine1,
            SwampMine2,
            SwampMine3,
            SaltWorks1,
            SaltWorks2,
            Quarry1,
            Quarry2,
            Quarry3,
            ShallowShaft1,
            ShallowShaft2,
            ShallowShaft3,
            FortifiedMine1,
            FortifiedMine2,
            FortifiedMine3,
            DeepBorehole1,
            DeepBorehole2,
            DeepBorehole3,
            SkyfallWorks1,
            SkyfallWorks2,
            VeilWorks1,
            VeilWorks2,
            LoggingCamp1,
            LoggingCamp2,
            ForestryWorks1,
            ForestryWorks2,
            FieldWorks1,
            FieldWorks2,
            MushroomCave1,
            MushroomCave2,
            HuntWorks1,
            HuntWorks2,
            PastureWorks1,
            PastureWorks2,
            MonsterHunt1,
            MonsterHunt2,
            SpiderWorks1,
            SpiderWorks2,
            Apiary1,
            Apiary2
        ];
        #endregion
    }
}
