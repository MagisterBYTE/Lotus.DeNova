namespace Lotus.DeNova.Biome
{
    /// <summary>
    /// Статический класс для определения всех типов климата.
    /// </summary>
    public static class XClimateTypedefs
    {
        #region Fields
        /// <summary>
        /// Экваториальный.
        /// </summary>
        public static readonly ClimateTypedef Equatorial = new()
        {
            Type = TClimateType.Equatorial,
            Name = TClimateType.Equatorial.ToString(),
            DisplayName = "Экваториальный",
            ClimateClass = TClimateClass.Tropical,
            Winter = Season(humidity: R(75, 85, 98), precipitation: R(900, 1200, 1800), temperature: R(22, 25, 31)),
            Summer = Season(humidity: R(70, 85, 98), precipitation: R(1000, 1400, 2000), temperature: R(23, 27, 33)),
            AdditionalInfo = "Жара и ливни круглый год. Бамбук, красное дерево, влажные тропические леса."
        };

        /// <summary>
        /// Муссонный.
        /// </summary>
        public static readonly ClimateTypedef Monsoon = new()
        {
            Type = TClimateType.Monsoon,
            Name = TClimateType.Monsoon.ToString(),
            DisplayName = "Муссонный",
            ClimateClass = TClimateClass.Tropical,
            Winter = Season(humidity: R(35, 50, 70), precipitation: R(20, 80, 200), temperature: R(14, 22, 30)),
            Summer = Season(humidity: R(70, 85, 98), precipitation: R(700, 1400, 2500), temperature: R(24, 29, 36)),
            AdditionalInfo = "Сухая зима и затопление летом. Рис, бамбук, краснозёмы."
        };

        /// <summary>
        /// Саванна.
        /// </summary>
        public static readonly ClimateTypedef Savanna = new()
        {
            Type = TClimateType.Savanna,
            Name = TClimateType.Savanna.ToString(),
            DisplayName = "Саванна",
            ClimateClass = TClimateClass.Tropical,
            Winter = Season(humidity: R(20, 35, 50), precipitation: R(10, 40, 100), temperature: R(16, 23, 32)),
            Summer = Season(humidity: R(55, 70, 88), precipitation: R(300, 600, 1000), temperature: R(21, 27, 35)),
            AdditionalInfo = "Короткий дождливый сезон. Баобаб, акация, чёрное дерево, эвкалипт."
        };

        /// <summary>
        /// Жаркая пустыня.
        /// </summary>
        public static readonly ClimateTypedef HotDesert = new()
        {
            Type = TClimateType.HotDesert,
            Name = TClimateType.HotDesert.ToString(),
            DisplayName = "Жаркая пустыня",
            ClimateClass = TClimateClass.Arid,
            Winter = Season(humidity: R(20, 40, 60), precipitation: R(0, 15, 40), temperature: R(2, 14, 24)),
            Summer = Season(humidity: R(8, 18, 30), precipitation: R(0, 5, 25), temperature: R(26, 36, 48)),
            AdditionalInfo = "Почти без дождя. Пашня только при каналах, днём печёт, ночью зима относительно мягкая."
        };

        /// <summary>
        /// Полупустыня.
        /// </summary>
        public static readonly ClimateTypedef SemiDesert = new()
        {
            Type = TClimateType.SemiDesert,
            Name = TClimateType.SemiDesert.ToString(),
            DisplayName = "Полупустыня",
            ClimateClass = TClimateClass.Arid,
            Winter = Season(humidity: R(45, 60, 75), precipitation: R(30, 70, 140), temperature: R(-8, 2, 10)),
            Summer = Season(humidity: R(15, 25, 40), precipitation: R(5, 25, 60), temperature: R(22, 30, 42)),
            AdditionalInfo = "Серозёмы. Без полива почти пусто, с каналами — хлопок и дыни."
        };

        /// <summary>
        /// Средиземноморский.
        /// </summary>
        public static readonly ClimateTypedef Mediterranean = new()
        {
            Type = TClimateType.Mediterranean,
            Name = TClimateType.Mediterranean.ToString(),
            DisplayName = "Средиземноморский",
            ClimateClass = TClimateClass.Temperate,
            Winter = Season(humidity: R(65, 78, 92), precipitation: R(250, 450, 700), temperature: R(4, 11, 17)),
            Summer = Season(humidity: R(30, 45, 60), precipitation: R(10, 40, 90), temperature: R(18, 26, 36)),
            AdditionalInfo = "Мокрая зима и сухое лето. Оливки, виноград, пробка, каменный дуб."
        };

        /// <summary>
        /// Степной.
        /// </summary>
        public static readonly ClimateTypedef Steppe = new()
        {
            Type = TClimateType.Steppe,
            Name = TClimateType.Steppe.ToString(),
            DisplayName = "Степной",
            ClimateClass = TClimateClass.Continental,
            Winter = Season(humidity: R(70, 82, 92), precipitation: R(60, 120, 200), temperature: R(-18, -6, 4)),
            Summer = Season(humidity: R(35, 50, 70), precipitation: R(120, 220, 380), temperature: R(15, 22, 32)),
            AdditionalInfo = "Чернозём и ковыль. Зерно без леса, зима морозная, лето тёплое."
        };

        /// <summary>
        /// Сухая степь.
        /// </summary>
        public static readonly ClimateTypedef DrySteppe = new()
        {
            Type = TClimateType.DrySteppe,
            Name = TClimateType.DrySteppe.ToString(),
            DisplayName = "Сухая степь",
            ClimateClass = TClimateClass.Arid,
            Winter = Season(humidity: R(55, 70, 85), precipitation: R(40, 80, 150), temperature: R(-12, -2, 8)),
            Summer = Season(humidity: R(25, 40, 55), precipitation: R(40, 90, 180), temperature: R(18, 26, 36)),
            AdditionalInfo = "Каштановые почвы. Пшеница и просо без каналов, в засуху урожай падает."
        };

        /// <summary>
        /// Умеренно-континентальный.
        /// </summary>
        public static readonly ClimateTypedef Continental = new()
        {
            Type = TClimateType.Continental,
            Name = TClimateType.Continental.ToString(),
            DisplayName = "Умеренно-континентальный",
            ClimateClass = TClimateClass.Continental,
            Winter = Season(humidity: R(75, 85, 95), precipitation: R(70, 130, 220), temperature: R(-22, -9, 2)),
            Summer = Season(humidity: R(50, 65, 82), precipitation: R(180, 280, 450), temperature: R(12, 19, 28)),
            AdditionalInfo = "Серые лесные почвы, дуб и липа. Чёткая зима и тёплое лето."
        };

        /// <summary>
        /// Океанический.
        /// </summary>
        public static readonly ClimateTypedef Oceanic = new()
        {
            Type = TClimateType.Oceanic,
            Name = TClimateType.Oceanic.ToString(),
            DisplayName = "Океанический",
            ClimateClass = TClimateClass.Temperate,
            Winter = Season(humidity: R(75, 85, 95), precipitation: R(250, 400, 650), temperature: R(1, 7, 12)),
            Summer = Season(humidity: R(65, 75, 88), precipitation: R(150, 250, 400), temperature: R(12, 16, 23)),
            AdditionalInfo = "Мягкая зима, прохладное лето, дожди часто. Бук, пастбища, торф на равнинах."
        };

        /// <summary>
        /// Влажный субтропический.
        /// </summary>
        public static readonly ClimateTypedef Subtropical = new()
        {
            Type = TClimateType.Subtropical,
            Name = TClimateType.Subtropical.ToString(),
            DisplayName = "Субтропический",
            ClimateClass = TClimateClass.Temperate,
            Winter = Season(humidity: R(60, 75, 90), precipitation: R(150, 280, 450), temperature: R(0, 8, 16)),
            Summer = Season(humidity: R(70, 82, 95), precipitation: R(350, 550, 900), temperature: R(20, 26, 34)),
            AdditionalInfo = "Желтозёмы и краснозёмы. Чай, цитрусовые, бамбук, влажное жаркое лето."
        };

        /// <summary>
        /// Таёжный.
        /// </summary>
        public static readonly ClimateTypedef Taiga = new()
        {
            Type = TClimateType.Taiga,
            Name = TClimateType.Taiga.ToString(),
            DisplayName = "Таёжный",
            ClimateClass = TClimateClass.Continental,
            Winter = Season(humidity: R(70, 82, 92), precipitation: R(50, 110, 200), temperature: R(-38, -18, -6)),
            Summer = Season(humidity: R(55, 70, 85), precipitation: R(150, 280, 420), temperature: R(6, 15, 26)),
            AdditionalInfo = "Дерново-подзолистые почвы. Ель, кедр, лиственница, короткая вегетация."
        };

        /// <summary>
        /// Тундровый.
        /// </summary>
        public static readonly ClimateTypedef Tundra = new()
        {
            Type = TClimateType.Tundra,
            Name = TClimateType.Tundra.ToString(),
            DisplayName = "Тундровый",
            ClimateClass = TClimateClass.Polar,
            Winter = Season(humidity: R(70, 80, 90), precipitation: R(15, 40, 80), temperature: R(-42, -26, -12)),
            Summer = Season(humidity: R(70, 82, 95), precipitation: R(50, 100, 180), temperature: R(-1, 7, 14)),
            AdditionalInfo = "Мерзлота. Пахота почти невозможна, ягель и северные дикоросы."
        };

        /// <summary>
        /// Альпийский.
        /// </summary>
        public static readonly ClimateTypedef Alpine = new()
        {
            Type = TClimateType.Alpine,
            Name = TClimateType.Alpine.ToString(),
            DisplayName = "Альпийский",
            ClimateClass = TClimateClass.Highland,
            Winter = Season(humidity: R(50, 70, 90), precipitation: R(100, 250, 450), temperature: R(-28, -12, -2)),
            Summer = Season(humidity: R(45, 65, 85), precipitation: R(120, 220, 400), temperature: R(0, 9, 18)),
            AdditionalInfo = "Короткое прохладное лето, снег долго лежит. Пастбища, кедр на склонах, экология высокая."
        };

        /// <summary>
        /// Список всех типов климата.
        /// </summary>
        public static readonly ClimateTypedef[] All = new ClimateTypedef[]
        {
            Equatorial,
            Monsoon,
            Savanna,
            HotDesert,
            SemiDesert,
            Mediterranean,
            Steppe,
            DrySteppe,
            Continental,
            Oceanic,
            Subtropical,
            Taiga,
            Tundra,
            Alpine,
        };

        /// <summary>
        /// Тропические климаты.
        /// </summary>
        public static readonly ClimateTypedef[] ClassTropical = new ClimateTypedef[]
        {
            Equatorial,
            Monsoon,
            Savanna,
        };

        /// <summary>
        /// Засушливые климаты.
        /// </summary>
        public static readonly ClimateTypedef[] ClassArid = new ClimateTypedef[]
        {
            HotDesert,
            SemiDesert,
            DrySteppe,
        };

        /// <summary>
        /// Умеренные климаты.
        /// </summary>
        public static readonly ClimateTypedef[] ClassTemperate = new ClimateTypedef[]
        {
            Mediterranean,
            Oceanic,
            Subtropical,
        };

        /// <summary>
        /// Континентальные климаты.
        /// </summary>
        public static readonly ClimateTypedef[] ClassContinental = new ClimateTypedef[]
        {
            Steppe,
            Continental,
            Taiga,
        };

        /// <summary>
        /// Полярные климаты.
        /// </summary>
        public static readonly ClimateTypedef[] ClassPolar = new ClimateTypedef[]
        {
            Tundra,
        };

        /// <summary>
        /// Горные климаты.
        /// </summary>
        public static readonly ClimateTypedef[] ClassHighland = new ClimateTypedef[]
        {
            Alpine,
        };
        #endregion

        #region Main methods
        /// <summary>
        /// Найти указанный тип климата.
        /// </summary>
        /// <param name="climateType">Тип климата.</param>
        /// <returns>Определение климата или null.</returns>
        public static ClimateTypedef? FindOrDefault(TClimateType? climateType)
        {
            if (climateType == null)
            {
                return null;
            }

            return Array.Find(All, x => x.Type == climateType.Value);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Диапазон климатического параметра.
        /// </summary>
        private static ClimateRange R(float min, float average, float max)
        {
            return ClimateRange.Of(min, average, max);
        }

        /// <summary>
        /// Климат полугодия.
        /// </summary>
        private static SeasonClimate Season(ClimateRange humidity, ClimateRange precipitation, ClimateRange temperature)
        {
            return new SeasonClimate
            {
                Humidity = humidity,
                Precipitation = precipitation,
                Temperature = temperature
            };
        }
        #endregion
    }
}
