using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova
{
    /** \addtogroup DeNovaGameSettingType
	*@{*/
    /// <summary>
    /// Класс для определения сеттинга игры.
    /// </summary>
    public class GameSettingTypedef : TypedefObject<TGameSettingType>, IComparable<GameSettingTypedef>
    {
        #region Properties
        /// <summary>
        /// Название сеттинга.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Название сеттинга для отображения.
        /// </summary>
        [MaxLength(40)]
        public string? DisplayName { get; set; }
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение объектов для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый объект.</param>
        /// <returns>Статус сравнения объектов.</returns>
        public int CompareTo(GameSettingTypedef? other)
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