namespace Lotus.DeNova.Production
{
    /// <summary>
    /// Определение сооружения первичной переработки (Tier 1 → Tier 2)
    /// </summary>
    public class ConstructionMaterialDefinition : ConstructionDefinition
    {
        /// <summary>
        /// Тип сооружения переработки
        /// </summary>
        public TResourceMaterialConstructionType Type { get; set; }
    }

    /// <summary>
    /// Статический класс для определения сооружений первичной переработки
    /// </summary>
    public static class ConstructionMaterialDefinitions
    {
        #region Fields
        /// <summary>
        /// Сыродутная печь
        /// </summary>
        public static readonly ConstructionMaterialDefinition SmeltingFurnace1 = new()
        {
            Type = TResourceMaterialConstructionType.SmeltingFurnace,
            Id = "SmeltingFurnace_1",
            Name = "Сыродутная печь",
            Tier = TResourceTier.Material,
            Level = 1,
            Characteristics =
            [
                "Низкая глиняная печь с ручными мехами: плавка меди, олова, болотного железа и простых сплавов"
            ],
            Properties =
            [
                new("Процесс", "Выплавка и очистка"),
                new("Вход", "Руда + топливо + простой флюс"),
                new("Выход", "Слитки базовых металлов, кричное железо, шлак"),
                new("Где строить", "У шахты или в поселении"),
                new("Требования", "Глина, меха, дрова или торф")
            ]
        };

        /// <summary>
        /// Доменная печь
        /// </summary>
        public static readonly ConstructionMaterialDefinition SmeltingFurnace2 = new()
        {
            Type = TResourceMaterialConstructionType.SmeltingFurnace,
            Id = "SmeltingFurnace_2",
            Name = "Доменная печь",
            Tier = TResourceTier.Material,
            Level = 2,
            Characteristics =
            [
                "Высокая кирпичная печь на каменном угле: сталь, благородные металлы и тугоплавкие руды с флюоритом"
            ],
            Properties =
            [
                new("Процесс", "Выплавка и очистка"),
                new("Вход", "Руда + каменный уголь / кокс + флюс (известняк / флюорит)"),
                new("Выход", "Слитки стали и высших металлов, шлак"),
                new("Где строить", "У шахты или в поселении"),
                new("Требования", "Обожжённый кирпич, уголь, меха или водяное колесо")
            ]
        };

        /// <summary>
        /// Список всех сооружений первичной переработки
        /// </summary>
        public static readonly ConstructionMaterialDefinition[] All =
        [
            SmeltingFurnace1,
            SmeltingFurnace2
        ];
        #endregion
    }
}
