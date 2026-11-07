using System.ComponentModel.DataAnnotations.Schema;

using Lotus.Core;
using Lotus.DeNova.Sentra;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для определения персонажа.
    /// </summary>
    public class Person : EntityDb<Guid>
    {
        #region Const
        /// <summary>
        /// Имя таблицы.
        /// </summary>
        public const string TABLE_NAME = "Person";
        #endregion

        #region Properties
        /// <summary>
        /// Идентификатор игрока.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Идентификатор типа расы.
        /// </summary>
        public TRaceType RaceTypeId { get; set; }

        /// <summary>
        /// Тип расы.
        /// </summary>
        [NotMapped]
        public RaceTypedef RaceType
        {
            get { return XRaceTypedefs.All.First(x => x.Type == RaceTypeId); }
        }

        /// <summary>
        /// Идентификатор аватара персонажа.
        /// </summary>
        public string? AvatarId { get; set; }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя объекта.</returns>
        public override string ToString()
        {
            return ("Person");
        }
        #endregion
    }
}
