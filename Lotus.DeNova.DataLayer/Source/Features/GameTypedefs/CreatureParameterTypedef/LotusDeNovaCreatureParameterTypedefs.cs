namespace Lotus.DeNova
{
    /** \addtogroup DeNovaCreatureParameter
	*@{*/
    /// <summary>
    /// Статический класс для определения всех параметров существ.
    /// </summary>
    public static class XCreatureParameterTypedefs
    {
        //
        // ФИЗИЧЕСКИЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Физическая сила.
        /// </summary>
        public static readonly CreatureParameterTypedef PhysicalStrength = new()
        {
            Type = TCreatureParameterType.PhysicalStrength,
            Name = TCreatureParameterType.PhysicalStrength.ToString(),
            DisplayName = "Физическая сила",
            Category = TCreatureParameterCategory.PhysicalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Ловкость.
        /// </summary>
        public static readonly CreatureParameterTypedef Dexterity = new()
        {
            Type = TCreatureParameterType.Dexterity,
            Name = TCreatureParameterType.Dexterity.ToString(),
            DisplayName = "Ловкость",
            Category = TCreatureParameterCategory.PhysicalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Выносливость.
        /// </summary>
        public static readonly CreatureParameterTypedef Endurance = new()
        {
            Type = TCreatureParameterType.Endurance,
            Name = TCreatureParameterType.Endurance.ToString(),
            DisplayName = "Выносливость",
            Category = TCreatureParameterCategory.PhysicalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Телосложение.
        /// </summary>
        public static readonly CreatureParameterTypedef Physique = new()
        {
            Type = TCreatureParameterType.Physique,
            Name = TCreatureParameterType.Physique.ToString(),
            DisplayName = "Телосложение",
            Category = TCreatureParameterCategory.PhysicalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        //
        // МЕНТАЛЬНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Восприятие.
        /// </summary>
        public static readonly CreatureParameterTypedef Perception = new()
        {
            Type = TCreatureParameterType.Perception,
            Name = TCreatureParameterType.Perception.ToString(),
            DisplayName = "Восприятие",
            Category = TCreatureParameterCategory.MentalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Разум.
        /// </summary>
        public static readonly CreatureParameterTypedef Mind = new()
        {
            Type = TCreatureParameterType.Mind,
            Name = TCreatureParameterType.Mind.ToString(),
            DisplayName = "Разум",
            Category = TCreatureParameterCategory.MentalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Сила воли.
        /// </summary>
        public static readonly CreatureParameterTypedef Willpower = new()
        {
            Type = TCreatureParameterType.Willpower,
            Name = TCreatureParameterType.Willpower.ToString(),
            DisplayName = "Сила воли",
            Category = TCreatureParameterCategory.MentalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Духовность.
        /// </summary>
        public static readonly CreatureParameterTypedef Spirituality = new()
        {
            Type = TCreatureParameterType.Spirituality,
            Name = TCreatureParameterType.Spirituality.ToString(),
            DisplayName = "Духовность",
            Category = TCreatureParameterCategory.MentalParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        //
        // СОЦИАЛЬНЫЕ ПАРАМЕТРЫ
        //
        /// <summary>
        /// Внешность.
        /// </summary>
        public static readonly CreatureParameterTypedef Appearance = new()
        {
            Type = TCreatureParameterType.Appearance,
            Name = TCreatureParameterType.Appearance.ToString(),
            DisplayName = "Внешность",
            Category = TCreatureParameterCategory.SocialParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Харизма.
        /// </summary>
        public static readonly CreatureParameterTypedef Charisma = new()
        {
            Type = TCreatureParameterType.Charisma,
            Name = TCreatureParameterType.Charisma.ToString(),
            DisplayName = "Харизма",
            Category = TCreatureParameterCategory.SocialParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Влияние.
        /// </summary>
        public static readonly CreatureParameterTypedef Influence = new()
        {
            Type = TCreatureParameterType.Influence,
            Name = TCreatureParameterType.Influence.ToString(),
            DisplayName = "Влияние",
            Category = TCreatureParameterCategory.SocialParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Статус.
        /// </summary>
        public static readonly CreatureParameterTypedef Status = new()
        {
            Type = TCreatureParameterType.Status,
            Name = TCreatureParameterType.Status.ToString(),
            DisplayName = "Статус",
            Category = TCreatureParameterCategory.SocialParameters,
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Список всех параметров существ.
        /// </summary>
        public static readonly CreatureParameterTypedef[] All = new CreatureParameterTypedef[]
        {
            PhysicalStrength,
            Dexterity,
            Endurance,
            Physique,
            Perception,
            Mind,
            Willpower,
            Spirituality,
            Appearance,
            Charisma,
            Influence,
            Status
        };
    }
    /**@}*/
}