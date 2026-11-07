using System.Linq.Expressions;

using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Cервис для работы с контекстами игры.
    /// </summary>
    public class GameService : ILotusGameService
    {
        #region Fields
        private readonly ILotusDataStorage _dataStorage;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="dataStorage">Хранитель данных игровой вселенной DeNova.</param>
        public GameService(ILotusDataStorage dataStorage)
        {
            _dataStorage = dataStorage;
        }
        #endregion

        #region ILotusGameService methods
        /// <inheritdoc/>
        public async Task<Response<GameDto>> CreateAsync(GameCreateRequest gameCreate, CancellationToken token)
        {
            var entity = XGameHelpers.CreateGame(gameCreate);

            // Деактивируем существующие контекст
            var gameContext = await _dataStorage
                .SingleOrDefaultAsync<Game>(x => x.UserId == gameCreate.UserId && x.IsCurrent, cancellationToken: token);

            if (gameContext is not null)
            {
                gameContext.IsCurrent = false;
                _dataStorage.Update(gameContext);
            }

            // Делаем активной
            entity.IsCurrent = true;
            _dataStorage.Add(entity);

            await _dataStorage.SaveChangesAsync(token);

            var result = XGameHelpers.ToGameDto(entity);

            return Response<GameDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<Response<GameSaveDto>> SaveAsync(GameSaveCreateRequest saveCreate, CancellationToken token)
        {
            GameSave? entity = null;

            if (saveCreate.GameSaveId.HasValue)
            {
                entity = await _dataStorage.FirstOrDefaultAsync<GameSave>(x => x.Id == saveCreate.GameSaveId.Value, token);
                if (entity == null)
                {
                    return Response<GameSaveDto>.Failed(XGameErrors.SaveNotFound);
                }
            }
            if (entity is null)
            {
                entity = XGameHelpers.CreateGameSave(saveCreate);

                _dataStorage.Add(entity);
                await _dataStorage.SaveChangesAsync(token);
            }

            //
            // Сохранение данных
            //
            // await _dataStorage.SaveGameEntity<AddressState>(entity.GameId, entity.Id, token);
            // await _dataStorage.SaveGameEntity<AvatarState>(entity.GameId, entity.Id, token);
            // await _dataStorage.SaveGameEntity<IdentityState>(entity.GameId, entity.Id, token);
            // await _dataStorage.SaveGameEntity<PlacementState>(entity.GameId, entity.Id, token);

            var result = XGameHelpers.ToGameSaveDto(entity);

            return Response<GameSaveDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<Response> LoadAsync(GameLoadRequest loadRequest, CancellationToken token)
        {
            //
            // Загрузка данных
            //
            // await _dataStorage.LoadGameEntity<AddressState>(loadRequest.GameId, loadRequest.GameSaveId, token);
            // await _dataStorage.LoadGameEntity<AvatarState>(loadRequest.GameId, loadRequest.GameSaveId, token);
            // await _dataStorage.LoadGameEntity<IdentityState>(loadRequest.GameId, loadRequest.GameSaveId, token);
            // await _dataStorage.LoadGameEntity<PlacementState>(loadRequest.GameId, loadRequest.GameSaveId, token);
            return Response.Succeed();
        }

        /// <inheritdoc/>
        public async Task<Response<GameDto>> GetAsync(Guid id, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<Game, Guid>(id, token);
            if (entity == null)
            {
                return Response<GameDto>.Failed(XGameErrors.NotFound);
            }

            var result = XGameHelpers.ToGameDto(entity);

            return Response<GameDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<Response<GameDto>> GetCurrentAsync(Guid playerId, CancellationToken token)
        {
            var entity = await _dataStorage
                .SingleOrDefaultAsync<Game>(x => x.UserId == playerId && x.IsCurrent, cancellationToken: token);

            if (entity == null)
            {
                return Response<GameDto>.Failed(XGameErrors.NotFound);
            }

            var result = XGameHelpers.ToGameDto(entity);

            return Response<GameDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<ResponsePage<GameDto>> GetAllAsync(GamesRequest gameRequest, CancellationToken token)
        {
            var query = _dataStorage.Query<Game>();

            if (gameRequest.UserId.HasValue)
            {
                query = query.Where(x => x.UserId == gameRequest.UserId.Value);
            }

            query = query.Filter(gameRequest.Filtering);

            var queryOrder = query.Sort(gameRequest.Sorting, x => x.Id);

            var result = await _dataStorage.PageAsync<Game, GameDto>(queryOrder, gameRequest, token);

            return result;
        }

        /// <inheritdoc/>
        public async Task<ResponsePage<GameSaveDto>> GetAllSaveAsync(GameSavesRequest saveRequest, CancellationToken token)
        {
            var query = _dataStorage.Query<GameSave>();

            query = query.Where(x => x.GameId == saveRequest.GameId);

            query = query.Filter(saveRequest.Filtering);

            var queryOrder = query.Sort(saveRequest.Sorting, x => x.Created);

            var result = await _dataStorage.PageAsync<GameSave, GameSaveDto>(queryOrder, saveRequest, token);

            return result;
        }

        /// <inheritdoc/>
        public async Task<Response> DeleteAsync(Guid id, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<Game, Guid>(id, token);
            if (entity == null)
            {
                return Response.Failed(XGameErrors.NotFound);
            }

            _dataStorage.Remove(entity!);
            await _dataStorage.SaveChangesAsync(token);

            return Response.Succeed();
        }

        /// <inheritdoc/>
        public async Task<Response> DeleteSaveAsync(Guid id, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<GameSave, Guid>(id, token);
            if (entity == null)
            {
                return Response.Failed(XGameErrors.SaveNotFound);
            }

            _dataStorage.Remove(entity!);
            await _dataStorage.SaveChangesAsync(token);

            return Response.Succeed();
        }
        #endregion
    }
    /**@}*/
}