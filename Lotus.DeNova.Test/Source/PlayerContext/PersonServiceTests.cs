using Lotus.DeNova.PlayerContext;
using Lotus.DeNova.Sentra;

using Microsoft.Extensions.DependencyInjection;

namespace Lotus.DeNova.Test
{
    /// <summary>
    /// Тесты сервиса персонажей.
    /// </summary>
    public sealed class PersonServiceTests
    {
        [Theory(DisplayName = "Создание персонажа")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task CreatePerson(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var personService = factory.ServiceProvider.GetRequiredService<ILotusPersonService>();

            var personCreate = new PersonCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                RaceTypeId = TRaceType.Erian,
                AvatarId = "avatar-1",
            };

            var response = await personService.CreateAsync(personCreate, CancellationToken.None);

            Assert.True(response.Result?.Succeeded);
            Assert.NotNull(response.Payload);
            Assert.NotEqual(Guid.Empty, response.Payload.Id);
            Assert.Equal(personCreate.UserId, response.Payload.UserId);
            Assert.Equal(personCreate.RaceTypeId, response.Payload.RaceTypeId);
            Assert.Equal(personCreate.AvatarId, response.Payload.AvatarId);
        }

        [Theory(DisplayName = "Получение персонажа")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task GetPerson(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var personService = factory.ServiceProvider.GetRequiredService<ILotusPersonService>();

            var created = await personService.CreateAsync(new PersonCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                RaceTypeId = TRaceType.Tribe,
            }, CancellationToken.None);

            Assert.NotNull(created.Payload);

            var response = await personService.GetAsync(created.Payload.Id, CancellationToken.None);

            Assert.True(response.Result?.Succeeded);
            Assert.NotNull(response.Payload);
            Assert.Equal(created.Payload.Id, response.Payload.Id);
            Assert.Equal(TRaceType.Tribe, response.Payload.RaceTypeId);
        }

        [Theory(DisplayName = "Обновление персонажа")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task UpdatePerson(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var personService = factory.ServiceProvider.GetRequiredService<ILotusPersonService>();

            var created = await personService.CreateAsync(new PersonCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                RaceTypeId = TRaceType.Erian,
                AvatarId = "old",
            }, CancellationToken.None);

            Assert.NotNull(created.Payload);

            var update = new PersonDto
            {
                Id = created.Payload.Id,
                UserId = created.Payload.UserId,
                RaceTypeId = TRaceType.Leohart,
                AvatarId = "new",
            };

            var response = await personService.UpdateAsync(update, CancellationToken.None);

            Assert.True(response.Result?.Succeeded);
            Assert.NotNull(response.Payload);
            Assert.Equal(TRaceType.Leohart, response.Payload.RaceTypeId);
            Assert.Equal("new", response.Payload.AvatarId);
        }

        [Theory(DisplayName = "Список персонажей с фильтром по пользователю")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task GetAllPersonsByUser(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var personService = factory.ServiceProvider.GetRequiredService<ILotusPersonService>();
            var otherUserId = Guid.NewGuid();

            await personService.CreateAsync(new PersonCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                RaceTypeId = TRaceType.Erian,
            }, CancellationToken.None);

            await personService.CreateAsync(new PersonCreateRequest
            {
                UserId = otherUserId,
                RaceTypeId = TRaceType.Gwell,
            }, CancellationToken.None);

            var response = await personService.GetAllAsync(new PersonsRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
            }, CancellationToken.None);

            Assert.NotNull(response.Payload);
            Assert.Single(response.Payload);
            Assert.Equal(DeNovaDefaultFactory.DefaultUserId, response.Payload.First().UserId);
        }

        [Theory(DisplayName = "Удаление персонажа")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task DeletePerson(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var personService = factory.ServiceProvider.GetRequiredService<ILotusPersonService>();

            var created = await personService.CreateAsync(new PersonCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                RaceTypeId = TRaceType.Elgou,
            }, CancellationToken.None);

            Assert.NotNull(created.Payload);

            var deleteResponse = await personService.DeleteAsync(created.Payload.Id, CancellationToken.None);
            Assert.True(deleteResponse.Result?.Succeeded);

            var getResponse = await personService.GetAsync(created.Payload.Id, CancellationToken.None);
            Assert.False(getResponse.Result?.Succeeded);
        }
    }
}
