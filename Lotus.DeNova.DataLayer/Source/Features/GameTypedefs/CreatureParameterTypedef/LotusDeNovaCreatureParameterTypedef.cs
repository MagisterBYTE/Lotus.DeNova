using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova
{
    /** \addtogroup DeNovaCreatureParameter
    *@{*/
    /// <summary>
    /// Класс для определения параметра существа.
    /// </summary>
    public class CreatureParameterTypedef : TypedefObject<TCreatureParameterType>, IComparable<CreatureParameterTypedef>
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
        /// Название параметра.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Название параметра для отображения.
        /// </summary>
        [MaxLength(40)]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Категория параметра существа
        /// </summary>
        public TCreatureParameterCategory Category { get; init; }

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
        public int CompareTo(CreatureParameterTypedef? other)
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