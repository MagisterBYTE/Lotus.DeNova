namespace Lotus.DeNova
{
    /** \addtogroup DeNovaRaceType
    *@{*/
    /// <summary>
    /// Статический класс для определения всех рас.
    /// </summary>
    public static class XRaceTypedefs
    {
        #region Fields
        /// <summary>
        /// Эриец.
        /// </summary>
        public static readonly RaceTypedef Erian = new()
        {
            Type = TRaceType.Erian,
            Name = TRaceType.Erian.ToString(),
            DisplayName = "Эриец",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Завротеанен.
        /// </summary>
        public static readonly RaceTypedef Zavroteanen = new()
        {
            Type = TRaceType.Zavroteanen,
            Name = TRaceType.Zavroteanen.ToString(),
            DisplayName = "Завротеанен",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Леохарт.
        /// </summary>
        public static readonly RaceTypedef Leohart = new()
        {
            Type = TRaceType.Leohart,
            Name = TRaceType.Leohart.ToString(),
            DisplayName = "Леохарт",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Триб.
        /// </summary>
        public static readonly RaceTypedef Tribe = new()
        {
            Type = TRaceType.Tribe,
            Name = TRaceType.Tribe.ToString(),
            DisplayName = "Триб",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Гвелл.
        /// </summary>
        public static readonly RaceTypedef Gwell = new()
        {
            Type = TRaceType.Gwell,
            Name = TRaceType.Gwell.ToString(),
            DisplayName = "Гвелл",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Эль`гоу.
        /// </summary>
        public static readonly RaceTypedef Elgou = new()
        {
            Type = TRaceType.Elgou,
            Name = TRaceType.Elgou.ToString(),
            DisplayName = "Эль`гоу",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Фергариец.
        /// </summary>
        public static readonly RaceTypedef Fergarian = new()
        {
            Type = TRaceType.Fergarian,
            Name = TRaceType.Fergarian.ToString(),
            DisplayName = "Фергариец",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Список всех рас.
        /// </summary>
        public static readonly RaceTypedef[] All = new RaceTypedef[]
        {
            Erian,
            Zavroteanen,
            Leohart,
            Tribe,
            Gwell,
            Elgou,
            Fergarian,
        };
        #endregion
    }
    /**@}*/
}