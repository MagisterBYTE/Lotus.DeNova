using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс пользователя.
    /// </summary>
    public class UserDto : IdentifierDtoId<Guid>
    {
        /// <summary>
        /// Отображаемое имя пользователя.
        /// </summary>
        public string DisplayName { get; set; } = null!;

        /// <summary>
        /// Логин пользователя.
        /// </summary>
        public string Login { get; set; } = null!;

        /// <summary>
        /// Почта пользователя.
        /// </summary>
        public string Email { get; set; } = null!;

        /// <summary>
        /// Статус подтверждения почты.
        /// </summary>
        public bool EmailConfirmed { get; set; }

        /// <summary>
        /// Идентификатор аватара пользователя.
        /// </summary>
        public string? AvatarId { get; set; }
    }
}
