namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Статический класс для вспомогательных операций.
    /// </summary>
    public static class XPersonHelpers
    {
        /// <summary>
        /// Создание сущности персонажа из запроса.
        /// </summary>
        /// <param name="personCreate">Данные для создания персонажа.</param>
        /// <returns>Сущность персонажа.</returns>
        public static Person CreatePerson(PersonCreateRequest personCreate)
        {
            return new Person
            {
                UserId = personCreate.UserId,
                RaceTypeId = personCreate.RaceTypeId,
                AvatarId = personCreate.AvatarId,
            };
        }

        /// <summary>
        /// Преобразование сущности персонажа в DTO.
        /// </summary>
        /// <param name="person">Сущность персонажа.</param>
        /// <returns>DTO персонажа.</returns>
        public static PersonDto ToPersonDto(Person person)
        {
            return new PersonDto
            {
                Id = person.Id,
                UserId = person.UserId,
                RaceTypeId = person.RaceTypeId,
                AvatarId = person.AvatarId,
            };
        }

        /// <summary>
        /// Обновление сущности персонажа из DTO.
        /// </summary>
        /// <param name="person">Сущность персонажа.</param>
        /// <param name="personDto">DTO персонажа.</param>
        public static void UpdatePerson(Person person, PersonDto personDto)
        {
            person.UserId = personDto.UserId;
            person.RaceTypeId = personDto.RaceTypeId;
            person.AvatarId = personDto.AvatarId;
        }
    }
}
