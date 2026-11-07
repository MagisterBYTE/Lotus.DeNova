namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Статический класс для вспомогательных операций.
    /// </summary>
    public static class XGameHelpers
    {
        /// <summary>
        /// Создание сущности игры из запроса.
        /// </summary>
        /// <param name="gameCreate">Данные для создания игры.</param>
        /// <returns>Сущность игры.</returns>
        public static Game CreateGame(GameCreateRequest gameCreate)
        {
            return new Game
            {
                UserId = gameCreate.UserId,
                ScenarioTypeId = gameCreate.ScenarioTypeId,
            };
        }

        /// <summary>
        /// Преобразование сущности игры в DTO.
        /// </summary>
        /// <param name="game">Сущность игры.</param>
        /// <returns>DTO игры.</returns>
        public static GameDto ToGameDto(Game game)
        {
            return new GameDto
            {
                Id = game.Id,
                UserId = game.UserId,
                ScenarioTypeId = game.ScenarioTypeId,
                IsCurrent = game.IsCurrent,
            };
        }

        /// <summary>
        /// Создание сущности сохранения из запроса.
        /// </summary>
        /// <param name="saveCreate">Данные для создания сохранения.</param>
        /// <returns>Сущность сохранения.</returns>
        public static GameSave CreateGameSave(GameSaveCreateRequest saveCreate)
        {
            return new GameSave
            {
                GameId = saveCreate.GameId,
                Name = saveCreate.Name ?? string.Empty,
            };
        }

        /// <summary>
        /// Преобразование сущности сохранения в DTO.
        /// </summary>
        /// <param name="gameSave">Сущность сохранения.</param>
        /// <returns>DTO сохранения.</returns>
        public static GameSaveDto ToGameSaveDto(GameSave gameSave)
        {
            return new GameSaveDto
            {
                Id = gameSave.Id,
                GameId = gameSave.GameId,
                Name = gameSave.Name,
                Created = gameSave.Created,
            };
        }
    }
}
