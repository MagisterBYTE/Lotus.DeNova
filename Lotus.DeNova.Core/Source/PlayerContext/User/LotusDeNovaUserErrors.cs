using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Статический класс для определения ошибок подсистемы работы с пользователем.
    /// </summary>
    public static class XUserErrors
    {
        #region Fields
        /// <summary>
        /// Пользователь не найден.
        /// </summary>
        public static readonly Result NotFound = new()
        {
            Code = 1000,
            Message = "Пользователь не найден",
            Succeeded = false,
        };

        /// <summary>
        /// Неверный пароль.
        /// </summary>
        public static readonly Result WrongPassword = new()
        {
            Code = 1004,
            Message = "Неверный пароль",
            Succeeded = false,
        };

        /// <summary>
        /// Данный логин уже используется.
        /// </summary>
        public static readonly Result LoginAlreadyUse = new()
        {
            Code = 1008,
            Message = "Данный логин уже используется",
            Succeeded = false,
        };

        /// <summary>
        /// Небезопасный пароль.
        /// </summary>
        public static readonly Result InsecurePassword = new()
        {
            Code = 1009,
            Message = "Небезопасный пароль",
            Succeeded = false,
        };
        #endregion
    }
}
