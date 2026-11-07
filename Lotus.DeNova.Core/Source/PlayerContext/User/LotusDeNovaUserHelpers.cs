using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Статический класс для вспомогательных операций.
    /// </summary>
    public static class XUserHelpers
    {
        /// <summary>
        /// Создание сущности пользователя из запроса создания.
        /// </summary>
        /// <param name="userCreate">Данные для создания пользователя.</param>
        /// <returns>Сущность пользователя.</returns>
        public static User CreateUser(UserCreateRequest userCreate)
        {
            return new User
            {
                DisplayName = userCreate.DisplayName,
                Login = userCreate.Login,
                Email = userCreate.Email,
                EmailConfirmed = false,
                PasswordHash = XHashHelper.GetHash(userCreate.Password),
                AvatarId = userCreate.AvatarId,
            };
        }

        /// <summary>
        /// Создание сущности пользователя из запроса регистрации.
        /// </summary>
        /// <param name="register">Данные для регистрации пользователя.</param>
        /// <returns>Сущность пользователя.</returns>
        public static User CreateUser(RegisterRequest register)
        {
            return new User
            {
                DisplayName = register.DisplayName,
                Login = register.Login,
                Email = register.Email,
                EmailConfirmed = false,
                PasswordHash = XHashHelper.GetHash(register.Password),
                AvatarId = register.AvatarId,
            };
        }

        /// <summary>
        /// Преобразование сущности пользователя в DTO.
        /// </summary>
        /// <param name="user">Сущность пользователя.</param>
        /// <returns>DTO пользователя.</returns>
        public static UserDto ToUserDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Login = user.Login,
                Email = user.Email,
                EmailConfirmed = user.EmailConfirmed,
                AvatarId = user.AvatarId,
            };
        }

        /// <summary>
        /// Обновление сущности пользователя из DTO.
        /// </summary>
        /// <remarks>
        /// Поле <see cref="User.PasswordHash"/> не изменяется.
        /// </remarks>
        /// <param name="user">Сущность пользователя.</param>
        /// <param name="userDto">DTO пользователя.</param>
        public static void UpdateUser(User user, UserDto userDto)
        {
            user.DisplayName = userDto.DisplayName;
            user.Login = userDto.Login;
            user.Email = userDto.Email;
            user.EmailConfirmed = userDto.EmailConfirmed;
            user.AvatarId = userDto.AvatarId;
        }
    }
}
