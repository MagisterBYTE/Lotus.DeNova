namespace Lotus.DeNova.Biome
{
    /// <summary>
    /// Диапазон климатического параметра: минимум, среднее и максимум.
    /// </summary>
    [Serializable]
    public class ClimateRange
    {
        /// <summary>
        /// Минимальное значение.
        /// </summary>
        public float Min { get; set; }

        /// <summary>
        /// Среднее значение.
        /// </summary>
        public float Average { get; set; }

        /// <summary>
        /// Максимальное значение.
        /// </summary>
        public float Max { get; set; }

        /// <summary>
        /// Создать диапазон.
        /// </summary>
        /// <param name="min">Минимум.</param>
        /// <param name="average">Среднее.</param>
        /// <param name="max">Максимум.</param>
        /// <returns>Диапазон.</returns>
        public static ClimateRange Of(float min, float average, float max)
        {
            return new ClimateRange
            {
                Min = min,
                Average = average,
                Max = max
            };
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Минимум / среднее / максимум.</returns>
        public override string ToString()
        {
            return $"{Min}/{Average}/{Max}";
        }
    }

    /// <summary>
    /// Климат одного полугодия.
    /// </summary>
    [Serializable]
    public class SeasonClimate
    {
        /// <summary>
        /// Относительная влажность воздуха, %.
        /// </summary>
        public ClimateRange Humidity { get; set; } = new();

        /// <summary>
        /// Осадки за полугодие, мм.
        /// </summary>
        public ClimateRange Precipitation { get; set; } = new();

        /// <summary>
        /// Температура воздуха, °C.
        /// </summary>
        public ClimateRange Temperature { get; set; } = new();
    }
}
