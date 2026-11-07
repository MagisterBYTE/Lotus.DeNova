namespace Lotus.DeNova.Test
{
    /// <summary>
    /// Тип хранилища для прогона тестов.
    /// </summary>
    public enum TStorageKind
    {
        /// <summary>
        /// In-memory хранилище.
        /// </summary>
        InMemory,

        /// <summary>
        /// PostgreSQL.
        /// </summary>
        Postgres,
    }
}
