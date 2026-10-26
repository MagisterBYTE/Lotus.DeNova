namespace Lotus.DeNova
{
    /** \addtogroup DeNovaCreatureParameter
	*@{*/
    /// <summary>
    /// Статический класс для определения всех аспектов параметров существ.
    /// </summary>
    public static class XCreatureParameterAspectTypedefs
    {
        #region Fields
        /// <summary>
        /// Сильные руки.
        /// </summary>
        public static readonly CreatureParameterAspectTypedef StrongArms = new()
        {
            Type = TCreatureParameterAspectType.StrongArms,
            Name = TCreatureParameterAspectType.StrongArms.ToString(),
            DisplayName = "Сильные руки",
            CreatureParameterTypeId = TCreatureParameterType.PhysicalStrength,
            GameSettingTypeId = TGameSettingType.Sentra,
        };

        /// <summary>
        /// Список всех аспектов параметров существ.
        /// </summary>
        public static readonly CreatureParameterAspectTypedef[] All = new CreatureParameterAspectTypedef[]
        {
            StrongArms,
        };
        #endregion
    }
    /**@}*/
}