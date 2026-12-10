namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Камень и строительные породы
    /// </summary>
    public enum TResourceRawStone
    {
        /// <summary>
        /// Булыжник / Дикий камень
        /// </summary>
        Cobble,

        /// <summary>
        /// Каменные блоки (монолит гранита / базальта)
        /// </summary>
        StoneMonolith,

        /// <summary>
        /// Известняк / Мел
        /// </summary>
        Limestone,

        /// <summary>
        /// Сырая глина
        /// </summary>
        RawClay,

        /// <summary>
        /// Речной песок / Гравий
        /// </summary>
        RiverSand,

        /// <summary>
        /// Мрамор
        /// </summary>
        Marble,

        /// <summary>
        /// Гипс / Алебастр
        /// </summary>
        Gypsum,

        /// <summary>
        /// Големья глина (рунный ил / каолин)
        /// </summary>
        GolemClay,

        /// <summary>
        /// Необработанный кристаллит
        /// </summary>
        Crystallite
    }

    /// <summary>
    /// Определение камня и строительной породы
    /// </summary>
    public class ResourceRawStoneDefinition : ResourceRawDefinition
    {
        /// <summary>
        /// Тип породы
        /// </summary>
        public TResourceRawStone Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения камня и строительных пород
    /// </summary>
    public static class ResourceRawStoneDefinitions
    {
        #region Fields
        /// <summary>
        /// Булыжник
        /// </summary>
        public static readonly ResourceRawStoneDefinition Cobble = new()
        {
            Type = TResourceRawStone.Cobble,
            Id = nameof(TResourceRawStone.Cobble),
            Name = "Булыжник",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Тяжёлый грубый дикий камень с поверхностных осыпей и скал"
            ],
            Properties =
            [
                new("Порода", "Дикий камень"),
                new("Результат переработки", "Щебень / Колотый камень"),
                new("Где встречается", "Каменная осыпь / Скала"),
                new("Инструмент для добычи", "Кирка, ломы"),
                new("Применение", "Мощёные дороги, фундаменты, грубые стены аванпостов")
            ]
        };

        /// <summary>
        /// Каменный монолит
        /// </summary>
        public static readonly ResourceRawStoneDefinition StoneMonolith = new()
        {
            Type = TResourceRawStone.StoneMonolith,
            Id = nameof(TResourceRawStone.StoneMonolith),
            Name = "Каменный монолит",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Очень тяжёлые блоки гранита или базальта; для подъёма нужны клинья и лебёдки"
            ],
            Properties =
            [
                new("Порода", "Гранит / Базальт"),
                new("Результат переработки", "Тесаный камень / Плиты"),
                new("Где встречается", "Гранитный / Базальтовый массив"),
                new("Инструмент для добычи", "Клинья, кирки, лебёдки"),
                new("Применение", "Капитальные здания, крепостные башни, мосты, жернова и точильные круги")
            ]
        };

        /// <summary>
        /// Известняк
        /// </summary>
        public static readonly ResourceRawStoneDefinition Limestone = new()
        {
            Type = TResourceRawStone.Limestone,
            Id = nameof(TResourceRawStone.Limestone),
            Name = "Известняк",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Известняк и мел с уступов и меловых гор — основа раствора и флюса"
            ],
            Properties =
            [
                new("Порода", "Известняк / Мел"),
                new("Результат переработки", "Негашёная известь / Строительный раствор"),
                new("Где встречается", "Известняковый уступ / Меловая гора"),
                new("Применение", "Кладка высшего уровня, флюс для плавки, побелка и удобрение почв")
            ]
        };

        /// <summary>
        /// Сырая глина
        /// </summary>
        public static readonly ResourceRawStoneDefinition RawClay = new()
        {
            Type = TResourceRawStone.RawClay,
            Id = nameof(TResourceRawStone.RawClay),
            Name = "Сырая глина",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Пластичная глина с берегов рек и низин — узкое горлышко для печей и стекла"
            ],
            Properties =
            [
                new("Результат переработки", "Обожжённый кирпич / Черепица / Керамика"),
                new("Где встречается", "Глиняный карьер (берега рек, низины)"),
                new("Инструмент для добычи", "Лопата"),
                new("Применение", "Доменные печи и стеклодувные мастерские, амфоры и тара")
            ]
        };

        /// <summary>
        /// Речной песок
        /// </summary>
        public static readonly ResourceRawStoneDefinition RiverSand = new()
        {
            Type = TResourceRawStone.RiverSand,
            Id = nameof(TResourceRawStone.RiverSand),
            Name = "Речной песок",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Песок и гравий с речных отмелей и песчаных карьеров"
            ],
            Properties =
            [
                new("Порода", "Речной песок / Гравий"),
                new("Результат переработки", "Строительная смесь / Формовочный песок"),
                new("Где встречается", "Речная отмель / Песчаный карьер"),
                new("Инструмент для добычи", "Лопата, лоток"),
                new("Применение", "Литейные формы, мостовые тракты, стекло в связке с кварцем")
            ]
        };

        /// <summary>
        /// Мрамор
        /// </summary>
        public static readonly ResourceRawStoneDefinition Marble = new()
        {
            Type = TResourceRawStone.Marble,
            Id = nameof(TResourceRawStone.Marble),
            Name = "Мрамор",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Редкие мраморные глыбы для полировки и монументов"
            ],
            Properties =
            [
                new("Результат переработки", "Полированный мрамор"),
                new("Где встречается", "Мраморная жила (редкие клетки)"),
                new("Инструмент для добычи", "Клинья, кирки, лебёдки"),
                new("Применение", "Статуи, монументы, отделка залов; престиж и лимит аренды у ярла")
            ]
        };

        /// <summary>
        /// Гипс
        /// </summary>
        public static readonly ResourceRawStoneDefinition Gypsum = new()
        {
            Type = TResourceRawStone.Gypsum,
            Id = nameof(TResourceRawStone.Gypsum),
            Name = "Гипс",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Алебастровый / гипсовый пласт рядом с мраморными жилами"
            ],
            Properties =
            [
                new("Порода", "Гипс / Алебастр"),
                new("Результат переработки", "Алебастр"),
                new("Где встречается", "Алебастровый пласт (редкие клетки)"),
                new("Применение", "Отделка залов, лепнина, подарки ярлу")
            ]
        };

        /// <summary>
        /// Големья глина
        /// </summary>
        public static readonly ResourceRawStoneDefinition GolemClay = new()
        {
            Type = TResourceRawStone.GolemClay,
            Id = nameof(TResourceRawStone.GolemClay),
            Name = "Големья глина",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Пластичный рунный ил, светящийся при контакте с маной",
                "Не трескается при вливании маны и держит форму без обжига до застывания"
            ],
            Properties =
            [
                new("Порода", "Рунный ил / Каолин"),
                new("Результат переработки", "Терракотовый каркас / Болванка голема"),
                new("Где встречается", "Залежи рунного ила / Магическое болото"),
                new("Инструмент для добычи", "Лопата, герметичные сосуды"),
                new("Применение", "Голем-рабочий и боевой голем")
            ]
        };

        /// <summary>
        /// Кристаллит
        /// </summary>
        public static readonly ResourceRawStoneDefinition Crystallite = new()
        {
            Type = TResourceRawStone.Crystallite,
            Id = nameof(TResourceRawStone.Crystallite),
            Name = "Кристаллит",
            Domain = TResourceRawDomain.StoneAndMagic,
            Characteristics =
            [
                "Вибрирующий необработанный монолит с резонирующей скалы",
                "Настраивается камертоном в состояния «Дерево», «Камень» или «Металл»"
            ],
            Properties =
            [
                new("Порода", "Необработанный кристаллит"),
                new("Результат переработки", "Настроенный кристаллит"),
                new("Где встречается", "Кристаллитовый выход / Резонирующая скала"),
                new("Инструмент для добычи", "Рунный резонатор / Камертон"),
                new("Применение", "Универсальный заменитель редкой древесины, гранита/мрамора или стали")
            ]
        };

        /// <summary>
        /// Список всех каменных и строительных пород
        /// </summary>
        public static readonly ResourceRawStoneDefinition[] All =
        [
            Cobble,
            StoneMonolith,
            Limestone,
            RawClay,
            RiverSand,
            Marble,
            Gypsum,
            GolemClay,
            Crystallite
        ];
        #endregion
    }
}
