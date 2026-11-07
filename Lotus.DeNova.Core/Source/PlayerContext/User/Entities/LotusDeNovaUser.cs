using System.ComponentModel.DataAnnotations;

using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для определения пользователя.
    /// </summary>
    public class User : EntityDb<Guid>
    {
        #region Const
        /// <summary>
        /// Имя таблицы.
        /// </summary>
        public const string TABLE_NAME = "User";
        #endregion

        #region Properties
        /// <summary>
        /// Отображаемое имя пользователя.
        /// </summary>
        [MaxLength(50)]
        public string DisplayName { get; set; } = null!;

        /// <summary>
        /// Логин пользователя.
        /// </summary>
        [MaxLength(20)]
        public string Login { get; set; } = null!;

        /// <summary>
        /// Почта пользователя.
        /// </summary>
        [MaxLength(50)]
        public string Email { get; set; } = null!;

        /// <summary>
        /// Статус подтверждения почты.
        /// </summary>
        public bool EmailConfirmed { get; set; }

        /// <summary>
        /// Хешированное представление пароля.
        /// </summary>
        [MaxLength(256)]
        public string PasswordHash { get; set; } = null!;

        /// <summary>
        /// Идентификатор аватара пользователя.
        /// </summary>
        public string? AvatarId { get; set; }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя объекта.</returns>
        public override string ToString()
        {
            return DisplayName;
        }
        #endregion
    }
}
