namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для загрузки сохранения игры.
    /// </summary>
    public class GameLoadRequest
    {
        /// <summary>
        /// Идентификатор игры.
        /// </summary>
        public Guid GameId { get; set; }

        /// <summary>
        /// Идентификатор сохранения.
        /// </summary>
        public Guid GameSaveId { get; set; }
    }
}