using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova.Biome
{
    /// <summary>
    /// Класс для определения породы дерева.
    /// </summary>
    [Serializable]
    public class TreeTypedef : TypedefObject<TTreeType>, IComparable<TreeTypedef>
    {
        #region Consts
        /// <summary>
        /// Доля плодородия почвы в коэффициенте роста.
        /// </summary>
        private const float FertilityWeight = 0.3f;
        #endregion

        #region Properties
        /// <summary>
        /// Название породы.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Название породы для отображения.
        /// </summary>
        [MaxLength(40)]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Базовая скорость роста.
        /// </summary>
        public float GrowthRate { get; set; }

        /// <summary>
        /// Оптимальный водополив от 0 до 100.
        /// </summary>
        public float OptimalWater { get; set; }

        /// <summary>
        /// Допуск по воде: на этой дистанции от оптимума рост падает до нуля.
        /// </summary>
        public float WaterTolerance { get; set; }

        /// <summary>
        /// Чувствительность к экологии от 0 (сорняк) до 1 (реликт).
        /// </summary>
        public float EcologySensitivity { get; set; }

        /// <summary>
        /// Плотность древесины.
        /// </summary>
        public float WoodDensity { get; set; }

        /// <summary>
        /// Класс (тир) сырья.
        /// </summary>
        public TTreeClass TreeClass { get; set; }

        /// <summary>
        /// Пригодность почв, на которых порода растёт иначе, чем по умолчанию.
        /// </summary>
        public Dictionary<TSoilType, float> SoilAffinities { get; init; } = new();

        /// <summary>
        /// Пригодность почвы, если она не задана явно.
        /// </summary>
        public float DefaultSoilAffinity { get; set; } = 0.2f;

        /// <summary>
        /// Особые свойства и механики.
        /// </summary>
        [MaxLength(256)]
        public string? AdditionalInfo { get; set; }
        #endregion

        #region Main methods
        /// <summary>
        /// Скорость роста породы на участке.
        /// </summary>
        /// <param name="soilType">Тип почвы.</param>
        /// <param name="watering">Водополив от 0 (сухо) до 100 (сплошная вода).</param>
        /// <param name="ecology">Экология от 0 (химзавод) до 100 (альпийские луга).</param>
        /// <returns>Скорость роста за цикл. Ноль, если дерево не растёт.</returns>
        /// <remarks>
        /// Примеры для сосны:
        /// почва песок, водополив 50, экология 100 → рост ~0.82;
        /// почва дерново-подзолистые, водополив 50, экология 100 → рост ~0.45;
        /// почва серые лесные, водополив 50, экология 100 → рост ~0.44;
        /// почва песок, водополив 50, экология 0 → рост ~0.41.
        /// </remarks>
        public float GetGrowth(TSoilType soilType, float watering, float ecology)
        {
            var soil = XSoilTypedefs.FindOrDefault(soilType);
            if (soil == null)
            {
                return 0f;
            }

            return GetGrowth(soil, watering, ecology);
        }

        /// <summary>
        /// Скорость роста породы на участке.
        /// </summary>
        /// <param name="soil">Почва участка.</param>
        /// <param name="watering">Водополив от 0 (сухо) до 100 (сплошная вода).</param>
        /// <param name="ecology">Экология от 0 (химзавод) до 100 (альпийские луга).</param>
        /// <returns>Скорость роста за цикл. Ноль, если дерево не растёт.</returns>
        /// <remarks>
        /// Примеры для сосны:
        /// почва песок, водополив 50, экология 100 → рост ~0.82;
        /// почва дерново-подзолистые, водополив 50, экология 100 → рост ~0.45;
        /// почва серые лесные, водополив 50, экология 100 → рост ~0.44;
        /// почва песок, водополив 50, экология 0 → рост ~0.41.
        /// </remarks>
        public float GetGrowth(SoilTypedef soil, float watering, float ecology)
        {
            if (soil == null)
            {
                return 0f;
            }

            float soilAffinity = GetSoilAffinity(soil.Type);
            if (soilAffinity <= 0f)
            {
                return 0f;
            }

            watering = Math.Clamp(watering, 0f, 100f);
            ecology = Math.Clamp(ecology, 0f, 100f);

            float effectiveWater = Math.Clamp(watering + soil.MoistureBias, 0f, 100f);
            float soilFactor = soilAffinity * (1f - FertilityWeight + FertilityWeight * soil.FertilityCoefficient);
            float waterFactor = GetWaterFactor(effectiveWater);
            float ecologyFactor = GetEcologyFactor(ecology);

            return Math.Max(0f, GrowthRate * soilFactor * waterFactor * ecologyFactor);
        }

        /// <summary>
        /// Пригодность указанной почвы для породы.
        /// </summary>
        /// <param name="soilType">Тип почвы.</param>
        /// <returns>Коэффициент от 0 (не растёт) и выше.</returns>
        public float GetSoilAffinity(TSoilType soilType)
        {
            return SoilAffinities.TryGetValue(soilType, out float affinity) ? affinity : DefaultSoilAffinity;
        }
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение объектов для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый объект.</param>
        /// <returns>Статус сравнения объектов.</returns>
        public int CompareTo(TreeTypedef? other)
        {
            if (other == null) return 0;
            return Name.CompareTo(other.Name);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя объекта.</returns>
        public override string ToString()
        {
            return (DisplayName ?? Name);
        }
        #endregion

        #region Service methods
        /// <summary>
        /// Коэффициент влаги: 1 в оптимуме, 0 за пределами допуска.
        /// </summary>
        /// <param name="water">Эффективная влага участка.</param>
        /// <returns>Коэффициент от 0 до 1.</returns>
        private float GetWaterFactor(float water)
        {
            float tolerance = Math.Max(WaterTolerance, 1f);
            float delta = MathF.Abs(water - OptimalWater);
            if (delta >= tolerance)
            {
                return 0f;
            }

            return 1f - delta / tolerance;
        }

        /// <summary>
        /// Коэффициент экологии: у чувствительных пород грязь режет рост сильнее.
        /// </summary>
        /// <param name="ecology">Экология участка от 0 до 100.</param>
        /// <returns>Коэффициент от 0 до 1.</returns>
        private float GetEcologyFactor(float ecology)
        {
            float sensitivity = Math.Clamp(EcologySensitivity, 0f, 1f);
            return 1f - sensitivity + sensitivity * (ecology / 100f);
        }
        #endregion
    }
}
