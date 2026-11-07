using Lotus.Core;
using Lotus.DeNova.PlayerContext;

namespace Lotus.DeNova.Test
{
    /// <summary>
    /// In-memory хранилище для тестов DeNova.
    /// Назначает идентификаторы/даты при добавлении — в отличие от EF/Postgres, где это делает слой БД.
    /// </summary>
    public sealed class DeNovaTestDataStorage : DataStorageInMemory
    {
        /// <inheritdoc/>
        public override TEntity Add<TEntity>(TEntity entity)
        {
            EnsureIdentity(entity);
            return base.Add(entity);
        }

        /// <inheritdoc/>
        public override void AddRange<TEntity>(IEnumerable<TEntity> entities)
        {
            foreach (var entity in entities)
            {
                EnsureIdentity(entity);
            }

            base.AddRange(entities);
        }

        /// <inheritdoc/>
        protected override TResponse MapToResponse<TEntity, TResponse>(TEntity entity)
        {
            return entity switch
            {
                Person person when typeof(TResponse) == typeof(PersonDto)
                    => (TResponse)(object)XPersonHelpers.ToPersonDto(person),
                Game game when typeof(TResponse) == typeof(GameDto)
                    => (TResponse)(object)XGameHelpers.ToGameDto(game),
                GameSave gameSave when typeof(TResponse) == typeof(GameSaveDto)
                    => (TResponse)(object)XGameHelpers.ToGameSaveDto(gameSave),
                _ => base.MapToResponse<TEntity, TResponse>(entity),
            };
        }

        private static void EnsureIdentity<TEntity>(TEntity entity)
            where TEntity : class
        {
            if (entity is ILotusIdentifierId<Guid> identifiable && identifiable.Id == Guid.Empty)
            {
                identifiable.Id = Guid.CreateVersion7();
            }

            if (entity is ILotusEntityDb<Guid> dated)
            {
                var now = DateTime.UtcNow;
                if (dated.Created == default)
                {
                    dated.Created = now;
                }

                if (dated.Modified == default)
                {
                    dated.Modified = now;
                }
            }
        }
    }
}
