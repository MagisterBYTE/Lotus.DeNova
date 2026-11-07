namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для регистрации нового пользователя.
    /// </summary>
    public class RegisterRequest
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
        /// Пароль пользователя.
        /// </summary>
        public string Password { get; set; } = null!;

        /// <summary>
        /// Идентификатор аватара пользователя.
        /// </summary>
        public string? AvatarId { get; set; }
    }
}
