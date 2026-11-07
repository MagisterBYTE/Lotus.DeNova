using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для определения сохранения текущей игры.
    /// </summary>
    public class GameSave : EntityDb<Guid>, IComparable<GameSave>
    {
        #region Const
        /// <summary>
        /// Имя таблицы.
        /// </summary>
        public const string TABLE_NAME = "GameSave";
        #endregion

        #region Properties
        /// <summary>
        /// Идентификатор игры.
        /// </summary>
        public Guid GameId { get; set; }

        /// <summary>
        /// Название сохранения.
        /// </summary>
        [MaxLength(20)]
        public string Name { get; set; } = null!;
        #endregion

        #region System methods
        /// <summary>
        /// Сравнение объектов для упорядочивания.
        /// </summary>
        /// <param name="other">Сравниваемый объект.</param>
        /// <returns>Статус сравнения объектов.</returns>
        public int CompareTo(GameSave? other)
        {
            if (other == null) return 0;

            return Created.CompareTo(other.Created);
        }

        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя объекта.</returns>
        public override string ToString()
        {
            return (Name);
        }
        #endregion
    }
    /**@}*/
}