using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova
{
    /** \addtogroup DeNovaRaceType
    *@{*/
    /// <summary>
    /// Класс для определения расы персонажа.
    /// </summary>
    [Serializable]
    public class RaceTypedef : TypedefObject<TRaceType>, IComparable<RaceTypedef>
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
        /// Название расы.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Название расы для отображения.
        /// </summary>
        [MaxLength(40)]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Дополнительная информация.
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
        public int CompareTo(RaceTypedef? other)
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
    /**@}*/
}