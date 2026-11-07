using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova.Biome
{
    /// <summary>
    /// Класс для определения типа климата.
    /// </summary>
    [Serializable]
    public class ClimateTypedef : TypedefObject<TClimateType>, IComparable<ClimateTypedef>
    {
        #region Properties
        /// <summary>
        /// Название климата.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Название климата для отображения.
        /// </summary>
        [MaxLength(40)]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Класс климата.
        /// </summary>
        public TClimateClass ClimateClass { get; set; }

        /// <summary>
        /// Зима: влажность %, осадки мм за полугодие, температура °C.
        /// </summary>
        public SeasonClimate Winter { get; set; } = new();

        /// <summary>
        /// Лето: влажность %, осадки мм за полугодие, температура °C.
        /// </summary>
        public SeasonClimate Summer { get; set; } = new();

        /// <summary>
        /// Среднегодовое количество осадков, мм.
        /// </summary>
        public float AnnualPrecipitation
        {
            get { return Winter.Precipitation.Average + Summer.Precipitation.Average; }
        }

        /// <summary>
        /// Особые свойства и механики.
        /// </summary>
        [MaxLength(256)]
        public string? AdditionalInfo { get; set; }
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение объектов для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый объект.</param>
        /// <returns>Статус сравнения объектов.</returns>
        public int CompareTo(ClimateTypedef? other)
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
    }
}
