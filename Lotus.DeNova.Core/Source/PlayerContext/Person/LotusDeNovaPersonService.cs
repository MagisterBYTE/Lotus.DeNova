using Lotus.Core;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Сервис для работы с персонажами.
    /// </summary>
    public class PersonService : ILotusPersonService
    {
        #region Fields
        private readonly ILotusDataStorage _dataStorage;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="dataStorage">Хранитель данных игровой вселенной DeNova.</param>
        public PersonService(ILotusDataStorage dataStorage)
        {
            _dataStorage = dataStorage;
        }
        #endregion

        #region ILotusPersonService methods
        /// <inheritdoc/>
        public async Task<Response<PersonDto>> CreateAsync(PersonCreateRequest personCreate, CancellationToken token)
        {
            var entity = XPersonHelpers.CreatePerson(personCreate);

            _dataStorage.Add(entity);
            await _dataStorage.SaveChangesAsync(token);

            var result = XPersonHelpers.ToPersonDto(entity);

            return Response<PersonDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<Response<PersonDto>> UpdateAsync(PersonDto personUpdate, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<Person, Guid>(personUpdate.Id, token);
            if (entity == null)
            {
                return Response<PersonDto>.Failed(XPersonErrors.NotFound);
            }

            XPersonHelpers.UpdatePerson(entity, personUpdate);

            _dataStorage.Update(entity);
            await _dataStorage.SaveChangesAsync(token);

            var result = XPersonHelpers.ToPersonDto(entity);

            return Response<PersonDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<Response<PersonDto>> GetAsync(Guid id, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<Person, Guid>(id, token);
            if (entity == null)
            {
                return Response<PersonDto>.Failed(XPersonErrors.NotFound);
            }

            var result = XPersonHelpers.ToPersonDto(entity);

            return Response<PersonDto>.Succeed(result);
        }

        /// <inheritdoc/>
        public async Task<ResponsePage<PersonDto>> GetAllAsync(PersonsRequest personRequest, CancellationToken token)
        {
            var query = _dataStorage.Query<Person>();

            if (personRequest.UserId.HasValue)
            {
                query = query.Where(x => x.UserId == personRequest.UserId.Value);
            }

            query = query.Filter(personRequest.Filtering);

            var queryOrder = query.Sort(personRequest.Sorting, x => x.Id);

            var result = await _dataStorage.PageAsync<Person, PersonDto>(queryOrder, personRequest, token);

            return result;
        }

        /// <inheritdoc/>
        public async Task<Response> DeleteAsync(Guid id, CancellationToken token)
        {
            var entity = await _dataStorage.GetByIdAsync<Person, Guid>(id, token);
            if (entity == null)
            {
                return Response.Failed(XPersonErrors.NotFound);
            }

            _dataStorage.Remove(entity!);
            await _dataStorage.SaveChangesAsync(token);

            return Response.Succeed();
        }
        #endregion
    }
}
