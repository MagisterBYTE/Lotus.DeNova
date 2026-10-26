using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova
{
    /** \addtogroup DeNovaCreatureParameter
    *@{*/
    /// <summary>
    /// Класс для определения аспекта параметра существа.
    /// </summary>
    [Serializable]
    public class CreatureParameterAspectTypedef : TypedefObject<TCreatureParameterAspectType>, 
        IComparable<CreatureParameterAspectTypedef>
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
        /// Идентификатор типа параметра существа.
        /// </summary>
        public TCreatureParameterType CreatureParameterTypeId { get; set; }

        /// <summary>
        /// Тип параметра существа.
        /// </summary>
        public CreatureParameterTypedef CreatureParameterType
        {
            get { return XCreatureParameterTypedefs.All.First(x => x.Type == CreatureParameterTypeId); }
        }

        /// <summary>
        /// Название аспекта параметра.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Название аспекта параметра для отображения.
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
        public int CompareTo(CreatureParameterAspectTypedef? other)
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