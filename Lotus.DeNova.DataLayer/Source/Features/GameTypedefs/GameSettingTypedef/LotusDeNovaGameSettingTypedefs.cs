namespace Lotus.DeNova
{
    /** \addtogroup DeNovaGameSettingType
	*@{*/
    /// <summary>
    /// Статический класс для определения всех сеттингов игры.
    /// </summary>
    public static class XGameSettingTypedefs
    {
        #region Fields
        /// <summary>
        /// Игровой мир Сентра.
        /// </summary>
        public static readonly GameSettingTypedef Sentra = new()
        {
            Type = TGameSettingType.Sentra,
            Name = TGameSettingType.Sentra.ToString(),
            DisplayName = "Сентра",
        };

        /// <summary>
        /// Список всех сеттингов игры.
        /// </summary>
        public static readonly GameSettingTypedef[] All = new GameSettingTypedef[]
        {
            Sentra,
        };
        #endregion

        #region Main methods
        /// <summary>
        /// Найти указанный сеттинг игры. 
        /// </summary>
        /// <param name="gameSettingType">Тип сеттинга игры.</param>
        /// <returns>Сеттинг игры или null.</returns>
        public static GameSettingTypedef? FindOrDefault(TGameSettingType? gameSettingType)
        {
            if (gameSettingType == null)
            {
                return null;
            }

            return Array.Find(All, x => x.Type == gameSettingType.Value);
        }
        #endregion
    }
    /**@}*/
}