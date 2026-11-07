using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для получения списка игр с учетом фильтрации и сортировки.
    /// </summary>
    public class GamesRequest : Request
    {
        /// <summary>
        /// Идентификатор игрока.
        /// </summary>
        public Guid? UserId { get; set; }
    }
}