namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для аутентификации пользователя.
    /// </summary>
    public class LoginRequest
    {
        /// <summary>
        /// Логин или email пользователя.
        /// </summary>
        public string Login { get; set; } = null!;

        /// <summary>
        /// Пароль пользователя.
        /// </summary>
        public string Password { get; set; } = null!;
    }
}
