using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Интерфейс сервиса для авторизации пользователя.
    /// </summary>
    public interface ILotusAuthorizeService
    {
        /// <summary>
        /// Аутентификация пользователя.
        /// </summary>
        /// <param name="login">Параметры для аутентификации пользователя.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Пользователь.</returns>
        Task<Response<UserDto>> LoginAsync(LoginRequest login, CancellationToken token);

        /// <summary>
        /// Выход из статуса аутентификации пользователя.
        /// </summary>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Статус успешности.</returns>
        Task<Response> LogoutAsync(CancellationToken token);

        /// <summary>
        /// Регистрация нового пользователя.
        /// </summary>
        /// <param name="register">Параметры для регистрации нового пользователя.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Статус успешности.</returns>
        Task<Response> RegisterAsync(RegisterRequest register, CancellationToken token);
    }
}
