using Lotus.Core;

namespace Lotus.DeNova.DataLayer
{
    /// <summary>
    /// Интерфейс репозитория для взаимодействия с контекстом базы данных игровой вселенной DeNova.
    /// </summary>
    public interface ILotusDataStorageDeNova : ILotusDataStorage
    {
        #region Main methods
        /// <summary>
        /// Сохранение всех сущностей указанного типа поддерживающих сохранение.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="gameContextId">Идентификатор игры.</param>
        /// <param name="gameSaveId">Идентификатор сохранения.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        Task SaveGameEntity<TEntity>(Guid gameContextId, Guid gameSaveId, CancellationToken token)
            where TEntity : class, ILotusGameEntitySaveable, ILotusDuplicate<TEntity>;

        /// <summary>
        /// Загрузка всех сущностей указанного типа поддерживающих сохранение.
        /// </summary>
        /// <typeparam name="TEntity">Тип сущности.</typeparam>
        /// <param name="gameContextId">Идентификатор игры.</param>
        /// <param name="gameSaveId">Идентификатор сохранения.</param>
        /// <param name="token">Токен отмены.</param>
        /// <returns>Задача.</returns>
        Task LoadGameEntity<TEntity>(Guid gameContextId, Guid gameSaveId, CancellationToken token)
           where TEntity : class, ILotusGameEntitySaveable, ILotusDuplicate<TEntity>;
        #endregion
    }
}