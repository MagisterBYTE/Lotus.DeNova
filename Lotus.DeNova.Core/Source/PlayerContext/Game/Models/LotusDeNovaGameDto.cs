using Lotus.Core;
using Lotus.DeNova.Gameplay;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс игры.
    /// </summary>
    public class GameDto : IdentifierDtoId<Guid>
    {
        /// <summary>
        /// Идентификатор игрока.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Идентификатор типа сценария.
        /// </summary>
        public TScenarioType ScenarioTypeId { get; set; }

        /// <summary>
        /// Статус текущей(актуальной) игры.
        /// </summary>
        /// <remarks>
        /// Для каждого игрока может быть только одна актуальная игра.
        /// </remarks>
        public bool IsCurrent { get; set; }
    }
}