namespace Lotus.DeNova.Biome
{
    /// <summary>
    /// Статический класс для определения всех типов почвы.
    /// </summary>
    public static class XSoilTypedefs
    {
        #region Fields
        /// <summary>
        /// Чернозём.
        /// </summary>
        public static readonly SoilTypedef Chernozem = new()
        {
            Type = TSoilType.Chernozem,
            Name = TSoilType.Chernozem.ToString(),
            DisplayName = "Чернозём",
            FertilityCoefficient = 1.2f,
            Density = TSoilDensity.Medium,
            PlowCost = 1.0f,
            MoistureBias = 0f,
            SoilClass = TSoilClass.Excellent,
            AdditionalInfo = "Дает +20% к урожаю даже без полива. Не требует удобрений первые 50 игровых циклов."
        };

        /// <summary>
        /// Пойменные почвы.
        /// </summary>
        public static readonly SoilTypedef Alluvial = new()
        {
            Type = TSoilType.Alluvial,
            Name = TSoilType.Alluvial.ToString(),
            DisplayName = "Пойменные",
            FertilityCoefficient = 1.25f,
            AlternateFertility = 0.0f,
            Density = TSoilDensity.Medium,
            PlowCost = 0.9f,
            MoistureBias = 15f,
            SoilClass = TSoilClass.Excellent,
            AdditionalInfo = "Речной ил каждый паводок обновляет землю. Овощи и зерно без удобрений, но в большой воде пашня тонет."
        };

        /// <summary>
        /// Вулканические почвы.
        /// </summary>
        public static readonly SoilTypedef Volcanic = new()
        {
            Type = TSoilType.Volcanic,
            Name = TSoilType.Volcanic.ToString(),
            DisplayName = "Вулканические",
            FertilityCoefficient = 1.2f,
            Density = TSoilDensity.Light,
            PlowCost = 0.9f,
            MoistureBias = -5f,
            SoilClass = TSoilClass.Excellent,
            AdditionalInfo = "Пепел даёт минералы: кофе, чай, виноград, огороды. Лёгкая и рыхлая, на склонах легко смывается."
        };

        /// <summary>
        /// Серые лесные почвы.
        /// </summary>
        public static readonly SoilTypedef GrayForest = new()
        {
            Type = TSoilType.GrayForest,
            Name = TSoilType.GrayForest.ToString(),
            DisplayName = "Серые лесные",
            FertilityCoefficient = 1.0f,
            Density = TSoilDensity.Medium,
            PlowCost = 1.2f,
            MoistureBias = 0f,
            SoilClass = TSoilClass.Good,
            AdditionalInfo = "Идеальна для благородных деревьев (Дуб). Сбалансированная земля для агрокультур."
        };

        /// <summary>
        /// Бурые почвы.
        /// </summary>
        public static readonly SoilTypedef Brown = new()
        {
            Type = TSoilType.Brown,
            Name = TSoilType.Brown.ToString(),
            DisplayName = "Бурые",
            FertilityCoefficient = 0.9f,
            Density = TSoilDensity.Medium,
            PlowCost = 1.3f,
            MoistureBias = 5f,
            SoilClass = TSoilClass.Good,
            AdditionalInfo = "Лесная почва для бука и садов. Чуть кислее и тяжелее серых лесных, на склонах быстро смывается."
        };

        /// <summary>
        /// Дерново-подзолистые почвы.
        /// </summary>
        public static readonly SoilTypedef SodPodzolic = new()
        {
            Type = TSoilType.SodPodzolic,
            Name = TSoilType.SodPodzolic.ToString(),
            DisplayName = "Дерново-подзолистые",
            FertilityCoefficient = 0.7f,
            Density = TSoilDensity.Medium,
            PlowCost = 1.2f,
            MoistureBias = 0f,
            SoilClass = TSoilClass.Normal,
            AdditionalInfo = "Требует постоянного известкования. Базовая почва тайги для Кедра, Березы и неприхотливых злаков."
        };

        /// <summary>
        /// Глинистые почвы.
        /// </summary>
        public static readonly SoilTypedef Clay = new()
        {
            Type = TSoilType.Clay,
            Name = TSoilType.Clay.ToString(),
            DisplayName = "Глинистые",
            FertilityCoefficient = 0.8f,
            Density = TSoilDensity.Heavy,
            PlowCost = 2.0f,
            MoistureBias = 20f,
            SoilClass = TSoilClass.Normal,
            AdditionalInfo = "Богата питательными веществами, но тяжёлая: штраф х2 к скорости вспашки. Задерживает воду, идеальна для риса."
        };

        /// <summary>
        /// Песчаные почвы.
        /// </summary>
        public static readonly SoilTypedef Sandy = new()
        {
            Type = TSoilType.Sandy,
            Name = TSoilType.Sandy.ToString(),
            DisplayName = "Песчаные",
            FertilityCoefficient = 0.4f,
            Density = TSoilDensity.Light,
            PlowCost = 0.8f,
            MoistureBias = -25f,
            SoilClass = TSoilClass.Bad,
            AdditionalInfo = "Вода утекает. Штраф к росту злаков, но бонус для корнеплодов (Картофель) и Сосны/Баобаба."
        };

        /// <summary>
        /// Краснозёмы.
        /// </summary>
        public static readonly SoilTypedef Krasnozem = new()
        {
            Type = TSoilType.Krasnozem,
            Name = TSoilType.Krasnozem.ToString(),
            DisplayName = "Краснозёмы",
            FertilityCoefficient = 0.6f,
            Density = TSoilDensity.Medium,
            PlowCost = 1.2f,
            MoistureBias = 0f,
            SoilClass = TSoilClass.Normal,
            AdditionalInfo = "Кислая и бедная сама по себе: буйство бамбука и красного дерева даёт климат, а не гумус. Быстро истощается без удобрений и «отдыха»."
        };

        /// <summary>
        /// Желтозёмы.
        /// </summary>
        public static readonly SoilTypedef Zheltozem = new()
        {
            Type = TSoilType.Zheltozem,
            Name = TSoilType.Zheltozem.ToString(),
            DisplayName = "Желтозёмы",
            FertilityCoefficient = 0.6f,
            Density = TSoilDensity.Heavy,
            PlowCost = 1.5f,
            MoistureBias = 10f,
            SoilClass = TSoilClass.Normal,
            AdditionalInfo = "Влажные субтропики: чай, цитрусовые, бамбук. Тяжелее и липче краснозёмов, сильнее закисает и тоже быстро выпахивается."
        };

        /// <summary>
        /// Серозёмы.
        /// </summary>
        public static readonly SoilTypedef Serozem = new()
        {
            Type = TSoilType.Serozem,
            Name = TSoilType.Serozem.ToString(),
            DisplayName = "Серозёмы",
            FertilityCoefficient = 0.9f,
            AlternateFertility = 0.1f,
            Density = TSoilDensity.Medium,
            PlowCost = 1.5f,
            MoistureBias = -20f,
            SoilClass = TSoilClass.Bad,
            AdditionalInfo = "Полупустыня: без каналов почти бесплодна. При поливе даёт оазис для хлопка, дынь и эвкалипта."
        };

        /// <summary>
        /// Каштановые почвы.
        /// </summary>
        public static readonly SoilTypedef Chestnut = new()
        {
            Type = TSoilType.Chestnut,
            Name = TSoilType.Chestnut.ToString(),
            DisplayName = "Каштановые",
            FertilityCoefficient = 0.75f,
            AlternateFertility = 0.35f,
            Density = TSoilDensity.Medium,
            PlowCost = 1.3f,
            MoistureBias = -10f,
            SoilClass = TSoilClass.Normal,
            AdditionalInfo = "Сухая степь между чернозёмом и пустыней. Без полива держит пшеницу, просо и подсолнечник; в засуху урожай резко падает."
        };

        /// <summary>
        /// Торфяные / болотные почвы.
        /// </summary>
        public static readonly SoilTypedef Peat = new()
        {
            Type = TSoilType.Peat,
            Name = TSoilType.Peat.ToString(),
            DisplayName = "Торфяные / Болотные",
            FertilityCoefficient = 0.8f,
            AlternateFertility = 0.0f,
            Density = TSoilDensity.Viscous,
            PlowCost = 2.5f,
            MoistureBias = 30f,
            SoilClass = TSoilClass.Bad,
            AdditionalInfo = "Требует мелиорации. До осушения дает 100% бонус только к сбору диких ягод (Клюква, Ольха)."
        };

        /// <summary>
        /// Тундрово-глеевые почвы.
        /// </summary>
        public static readonly SoilTypedef TundraGley = new()
        {
            Type = TSoilType.TundraGley,
            Name = TSoilType.TundraGley.ToString(),
            DisplayName = "Тундрово-глеевые",
            FertilityCoefficient = 0.05f,
            AlternateFertility = 1.0f,
            Density = TSoilDensity.Frozen,
            PlowCost = 5.0f,
            MoistureBias = 10f,
            SoilClass = TSoilClass.Bad,
            AdditionalInfo = "Пахота заблокирована. Единственный источник Ягеля для оленеводства и ценных северных дикоросов."
        };

        /// <summary>
        /// Список всех типов почвы.
        /// </summary>
        public static readonly SoilTypedef[] All = new SoilTypedef[]
        {
            Chernozem,
            Alluvial,
            Volcanic,
            GrayForest,
            Brown,
            SodPodzolic,
            Clay,
            Sandy,
            Krasnozem,
            Zheltozem,
            Serozem,
            Chestnut,
            Peat,
            TundraGley,
        };

        /// <summary>
        /// Отличные почвы.
        /// </summary>
        public static readonly SoilTypedef[] ClassExcellent = new SoilTypedef[]
        {
            Chernozem,
            Alluvial,
            Volcanic,
        };

        /// <summary>
        /// Хорошие почвы.
        /// </summary>
        public static readonly SoilTypedef[] ClassGood = new SoilTypedef[]
        {
            GrayForest,
            Brown,
        };

        /// <summary>
        /// Средние почвы.
        /// </summary>
        public static readonly SoilTypedef[] ClassNormal = new SoilTypedef[]
        {
            SodPodzolic,
            Clay,
            Krasnozem,
            Zheltozem,
            Chestnut,
        };

        /// <summary>
        /// Плохие почвы.
        /// </summary>
        public static readonly SoilTypedef[] ClassBad = new SoilTypedef[]
        {
            Sandy,
            Serozem,
            Peat,
            TundraGley,
        };
        #endregion

        #region Main methods
        /// <summary>
        /// Найти указанный тип почвы.
        /// </summary>
        /// <param name="soilType">Тип почвы.</param>
        /// <returns>Определение типа почвы или null.</returns>
        public static SoilTypedef? FindOrDefault(TSoilType? soilType)
        {
            if (soilType == null)
            {
                return null;
            }

            return Array.Find(All, x => x.Type == soilType.Value);
        }
        #endregion
    }
}
