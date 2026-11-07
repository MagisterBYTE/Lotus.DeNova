using Lotus.DeNova.Gameplay;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для создания новой игры.
    /// </summary>
    public class GameCreateRequest
    {
        /// <summary>
        /// Идентификатор игрока.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Идентификатор типа сценария.
        /// </summary>
        public TScenarioType ScenarioTypeId { get; set; }
    }
    /**@}*/
}