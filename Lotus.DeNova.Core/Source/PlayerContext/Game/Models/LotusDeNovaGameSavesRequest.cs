using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для получения списка сохранений игры с учетом фильтрации и сортировки.
    /// </summary>
    public class GameSavesRequest : Request
    {
        /// <summary>
        /// Идентификатор игры.
        /// </summary>
        public Guid GameId { get; set; }
    }
}