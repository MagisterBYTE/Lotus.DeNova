using Lotus.DeNova.Sentra;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для создания нового персонажа.
    /// </summary>
    public class PersonCreateRequest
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
