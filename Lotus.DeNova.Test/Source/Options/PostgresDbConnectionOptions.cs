namespace Lotus.DeNova.Test
{
    /// <summary>
    /// Параметры подключения к БД Postgres.
    /// </summary>
    public class PostgresDbConnectionOptions
    {
        /// <summary>
        /// Пароль.
        /// </summary>
        public string Password { get; set; } = null!;

        /// <summary>
        /// Порт.
        /// </summary>
        public string Port { get; set; } = null!;

        /// <summary>
        /// Сервер.
        /// </summary>
        public string Server { get; set; } = null!;

        /// <summary>
        /// Пользователь.
        /// </summary>
        public string UserId { get; set; } = null!;
    }
}
