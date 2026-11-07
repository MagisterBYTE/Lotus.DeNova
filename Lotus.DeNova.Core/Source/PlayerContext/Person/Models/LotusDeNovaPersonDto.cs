using Lotus.Core;
using Lotus.DeNova.Sentra;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс персонажа.
    /// </summary>
    public class PersonDto : IdentifierDtoId<Guid>
    {
        /// <summary>
        /// Идентификатор игрока.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Идентификатор типа расы.
        /// </summary>
        public TRaceType RaceTypeId { get; set; }

        /// <summary>
        /// Идентификатор аватара персонажа.
        /// </summary>
        public string? AvatarId { get; set; }
    }
}
