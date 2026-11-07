using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Сервис для авторизации пользователя.
    /// </summary>
    public class AuthorizeService : ILotusAuthorizeService
    {
        #region Fields
        private readonly ILotusDataStorage _dataStorage;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="dataStorage">Хранитель данных игровой вселенной DeNova.</param>
        public AuthorizeService(ILotusDataStorage dataStorage)
        {
            _dataStorage = dataStorage;
        }
        #endregion

        #region ILotusAuthorizeService methods
        /// <inheritdoc/>
        public async Task<Response<UserDto>> LoginAsync(LoginRequest login, CancellationToken token)
        {
            var user = await _dataStorage.FirstOrDefaultAsync<User>(
                x => x.Login == login.Login || x.Email == login.Login,
                token);

            if (user == null)
            {
                return Response<UserDto>.Failed(XUserErrors.NotFound);
            }

            if (!XHashHelper.VerifyHash(login.Password, user.PasswordHash))
            {
                return Response<UserDto>.Failed(XUserErrors.WrongPassword);
            }

            var result = XUserHelpers.ToUserDto(user);

            return Response<UserDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public Task<Response> LogoutAsync(CancellationToken token)
        {
            return Task.FromResult(Response.Succeed());
        }

        /// <inheritdoc/>
        public async Task<Response> RegisterAsync(RegisterRequest register, CancellationToken token)
        {
            var existing = await _dataStorage.FirstOrDefaultAsync<User>(x => x.Login == register.Login, token);
            if (existing is not null)
            {
                return Response.Failed(XUserErrors.LoginAlreadyUse);
            }

            if (register.Password.Length < 5)
            {
                return Response.Failed(XUserErrors.InsecurePassword);
            }

            var entity = XUserHelpers.CreateUser(register);

            _dataStorage.Add(entity);
            await _dataStorage.SaveChangesAsync(token);

            return Response.Succeed();
        }
        #endregion
    }
}
