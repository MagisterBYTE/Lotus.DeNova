using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova
{
    /** \addtogroup DeNovaAstrologyType
	*@{*/
    /// <summary>
    /// Класс для определения данных по астрологии персонажа.
    /// </summary>
    public class AstrologyTypedef : TypedefObject<TAstrologicalSign>, IComparable<AstrologyTypedef>
    {
        #region Properties
        /// <summary>
        /// Идентификатор сеттинга игры.
        /// </summary>
        public TGameSettingType? GameSettingTypeId { get; set; }

        /// <summary>
        /// Cеттинг игры.
        /// </summary>
        public GameSettingTypedef? GameSettingType
        {
            get { return XGameSettingTypedefs.FindOrDefault(GameSettingTypeId); }
        }

        /// <summary>
        /// Знак зодиака.
        /// </summary>
        [MaxLength(20)]
        public string? ZodiacSign { get; set; }

        /// <summary>
        /// Камень по знаку зодиака.
        /// </summary>
        [MaxLength(20)]
        public string? StoneZodiac { get; set; }

        /// <summary>
        /// Дерево по знаку зодиака.
        /// </summary>
        [MaxLength(20)]
        public string? TreeZodiac { get; set; }
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение объектов для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый объект.</param>
        /// <returns>Статус сравнения объектов.</returns>
        public int CompareTo(AstrologyTypedef? other)
        {
            if (other == null) return 0;

            if (ZodiacSign is not null)
            {
                return (ZodiacSign.CompareTo(other.ZodiacSign));
            }

            return 0;
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя объекта.</returns>
        public override string ToString()
        {
            return (ZodiacSign ?? string.Empty);
        }
        #endregion
    }
    /**@}*/
}