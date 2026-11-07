using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Сервис для работы с пользователями.
    /// </summary>
    public class UserService : ILotusUserService
    {
        #region Fields
        private readonly ILotusDataStorage _dataStorage;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="dataStorage">Хранитель данных игровой вселенной DeNova.</param>
        public UserService(ILotusDataStorage dataStorage)
        {
            _dataStorage = dataStorage;
        }
        #endregion

        #region ILotusUserService methods
        /// <inheritdoc/>
        public async Task<Response<UserDto>> CreateAsync(UserCreateRequest userCreate, CancellationToken token)
        {
            var existing = await _dataStorage.FirstOrDefaultAsync<User>(x => x.Login == userCreate.Login, token);
            if (existing is not null)
            {
                return Response<UserDto>.Failed(XUserErrors.LoginAlreadyUse);
            }

            if (userCreate.Password.Length < 5)
            {
                return Response<UserDto>.Failed(XUserErrors.InsecurePassword);
            }

            var entity = XUserHelpers.CreateUser(userCreate);

            _dataStorage.Add(entity);
            await _dataStorage.SaveChangesAsync(token);

            var result = XUserHelpers.ToUserDto(entity);

            return Response<UserDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<Response<UserDto>> UpdateAsync(UserDto userUpdate, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<User, Guid>(userUpdate.Id, token);
            if (entity == null)
            {
                return Response<UserDto>.Failed(XUserErrors.NotFound);
            }

            XUserHelpers.UpdateUser(entity, userUpdate);

            _dataStorage.Update(entity);
            await _dataStorage.SaveChangesAsync(token);

            var result = XUserHelpers.ToUserDto(entity);

            return Response<UserDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<Response<UserDto>> GetAsync(Guid id, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<User, Guid>(id, token);
            if (entity == null)
            {
                return Response<UserDto>.Failed(XUserErrors.NotFound);
            }

            var result = XUserHelpers.ToUserDto(entity);

            return Response<UserDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<ResponsePage<UserDto>> GetAllAsync(UsersRequest userRequest, CancellationToken token)
        {
            var query = _dataStorage.Query<User>();

            query = query.Filter(userRequest.Filtering);

            var queryOrder = query.Sort(userRequest.Sorting, x => x.Id);

            var result = await _dataStorage.PageAsync<User, UserDto>(queryOrder, userRequest, token);

            return result;
        }

        /// <inheritdoc/>
        public async Task<Response> DeleteAsync(Guid id, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<User, Guid>(id, token);
            if (entity == null)
            {
                return Response.Failed(XUserErrors.NotFound);
            }

            _dataStorage.Remove(entity!);
            await _dataStorage.SaveChangesAsync(token);

            return Response.Succeed();
        }
        #endregion
    }
}
