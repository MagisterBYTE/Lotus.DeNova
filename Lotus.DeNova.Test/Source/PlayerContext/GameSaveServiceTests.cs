using Lotus.DeNova.Gameplay;
using Lotus.DeNova.PlayerContext;

using Microsoft.Extensions.DependencyInjection;

namespace Lotus.DeNova.Test
{
    /// <summary>
    /// Тесты сохранения игры.
    /// </summary>
    public sealed class GameSaveServiceTests
    {
        [Theory(DisplayName = "Сохранение игры")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task SaveGame(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();

            var game = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.NotNull(game.Payload);

            var saveCreate = new GameSaveCreateRequest
            {
                GameId = game.Payload.Id,
                Name = "test-save",
            };

            var saveResponse = await gameService.SaveAsync(saveCreate, CancellationToken.None);

            Assert.True(saveResponse.Result?.Succeeded);
            Assert.NotNull(saveResponse.Payload);
            Assert.NotEqual(Guid.Empty, saveResponse.Payload.Id);
            Assert.Equal(saveCreate.GameId, saveResponse.Payload.GameId);
            Assert.Equal(saveCreate.Name, saveResponse.Payload.Name);
            Assert.NotEqual(default, saveResponse.Payload.Created);
        }

        [Theory(DisplayName = "Список сохранений игры")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task GetAllSaves(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();

            var game = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.NotNull(game.Payload);

            await gameService.SaveAsync(new GameSaveCreateRequest
            {
                GameId = game.Payload.Id,
                Name = "save-1",
            }, CancellationToken.None);

            await gameService.SaveAsync(new GameSaveCreateRequest
            {
                GameId = game.Payload.Id,
                Name = "save-2",
            }, CancellationToken.None);

            var response = await gameService.GetAllSaveAsync(new GameSavesRequest
            {
                GameId = game.Payload.Id,
            }, CancellationToken.None);

            Assert.NotNull(response.Payload);
            Assert.Equal(2, response.Payload.Count);
            Assert.All(response.Payload, x => Assert.Equal(game.Payload.Id, x.GameId));
        }

        [Theory(DisplayName = "Удаление сохранения игры")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task DeleteSave(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();

            var game = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.NotNull(game.Payload);

            var save = await gameService.SaveAsync(new GameSaveCreateRequest
            {
                GameId = game.Payload.Id,
                Name = "to-delete",
            }, CancellationToken.None);

            Assert.NotNull(save.Payload);

            var deleteResponse = await gameService.DeleteSaveAsync(save.Payload.Id, CancellationToken.None);
            Assert.True(deleteResponse.Result?.Succeeded);

            var list = await gameService.GetAllSaveAsync(new GameSavesRequest
            {
                GameId = game.Payload.Id,
            }, CancellationToken.None);

            Assert.NotNull(list.Payload);
            Assert.Empty(list.Payload);
        }

        [Theory(DisplayName = "Загрузка сохранения возвращает успех")]
        [MemberData(nameof(DeNovaDefaultFactory.StorageKinds), MemberType = typeof(DeNovaDefaultFactory))]
        public async Task LoadSave(TStorageKind storageKind)
        {
            using var factory = new DeNovaDefaultFactory(storageKind);
            var gameService = factory.ServiceProvider.GetRequiredService<ILotusGameService>();

            var game = await gameService.CreateAsync(new GameCreateRequest
            {
                UserId = DeNovaDefaultFactory.DefaultUserId,
                ScenarioTypeId = TScenarioType.Sandbox,
            }, CancellationToken.None);

            Assert.NotNull(game.Payload);

            var save = await gameService.SaveAsync(new GameSaveCreateRequest
            {
                GameId = game.Payload.Id,
                Name = "loadable",
            }, CancellationToken.None);

            Assert.NotNull(save.Payload);

            var loadResponse = await gameService.LoadAsync(new GameLoadRequest
            {
                GameId = game.Payload.Id,
                GameSaveId = save.Payload.Id,
            }, CancellationToken.None);

            Assert.True(loadResponse.Result?.Succeeded);
        }
    }
}
