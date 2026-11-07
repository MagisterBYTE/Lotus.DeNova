using Lotus.DeNova.Gameplay;
using Lotus.DeNova.PlayerContext;

using Microsoft.Extensions.DependencyInjection;

namespace Lotus.DeNova.Test
{
    /// <summary>
    /// Тесты сервиса игр.
    /// </summary>
    public sealed class GameServiceTests
    {
        [Theory(DisplayName = "Создание новой игры делает её текущей")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task CreateGame_IsCurrent(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();

            var response = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.True(response.Result?.Succeeded);
            Assert.NotNull(response.Payload);
            Assert.NotEqual(Guid.Empty, response.Payload.Id);
            Assert.True(response.Payload.IsCurrent);
            Assert.Equal(TScenarioType.Sandbox, response.Payload.ScenarioTypeId);
        }

        [Theory(DisplayName = "Новая игра становится текущей, предыдущая деактивируется")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task CreateGame_DeactivatesPreviousCurrent(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();

            var first = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.NotNull(first.Payload);
            Assert.True(first.Payload.IsCurrent);

            var second = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.NotNull(second.Payload);
            Assert.True(second.Payload.IsCurrent);

            var previous = await gameService.GetAsync(first.Payload.Id, CancellationToken.None);
            Assert.NotNull(previous.Payload);
            Assert.False(previous.Payload.IsCurrent);

            var current = await gameService.GetCurrentAsync(DeNovaDefaultFactory.DefaultUserId, CancellationToken.None);
            Assert.NotNull(current.Payload);
            Assert.Equal(second.Payload.Id, current.Payload.Id);
        }

        [Theory(DisplayName = "Список игр с фильтром по пользователю")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task GetAllGamesByUser(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();
            var otherUserId = Guid.NewGuid();

            await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = otherUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            var response = await gameService.GetAllAsync(new GamesRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
            }, CancellationToken.None);

            Assert.NotNull(response.Payload);
            Assert.Single(response.Payload);
            Assert.Equal(DeNovaDefaultFactory.DefaultUserId, response.Payload.First().UserId);
        }

        [Theory(DisplayName = "Удаление игры")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task DeleteGame(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();

            var created = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.NotNull(created.Payload);

            var deleteResponse = await gameService.DeleteAsync(created.Payload.Id, CancellationToken.None);
            Assert.True(deleteResponse.Result?.Succeeded);

            var getResponse = await gameService.GetAsync(created.Payload.Id, CancellationToken.None);
            Assert.False(getResponse.Result?.Succeeded);
        }
    }
}
