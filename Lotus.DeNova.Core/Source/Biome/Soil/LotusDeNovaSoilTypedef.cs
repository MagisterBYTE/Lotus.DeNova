using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova.Biome
{
    /// <summary>
    /// Класс для определения типа почвы.
    /// </summary>
    [Serializable]
    public class SoilTypedef : TypedefObject<TSoilType>, IComparable<SoilTypedef>
    {
        #region Properties
        /// <summary>
        /// Название типа почвы.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Название типа почвы для отображения.
        /// </summary>
        [MaxLength(40)]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Коэффициент плодородия.
        /// </summary>
        public float FertilityCoefficient { get; set; }

        /// <summary>
        /// Альтернативное плодородие (засуха, затопление или дикоросы).
        /// </summary>
        public float? AlternateFertility { get; set; }

        /// <summary>
        /// Плотность земли.
        /// </summary>
        public TSoilDensity Density { get; set; }

        /// <summary>
        /// Затраты на вспашку.
        /// </summary>
        public float PlowCost { get; set; }

        /// <summary>
        /// Смещение влаги почвы: песок сушит участок, глина и торф его мочат.
        /// Складывается с водополивом в диапазоне 0..100.
        /// </summary>
        public float MoistureBias { get; set; }

        /// <summary>
        /// Класс (тир) почвы.
        /// </summary>
        public TSoilClass SoilClass { get; set; }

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
        public int CompareTo(SoilTypedef? other)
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
