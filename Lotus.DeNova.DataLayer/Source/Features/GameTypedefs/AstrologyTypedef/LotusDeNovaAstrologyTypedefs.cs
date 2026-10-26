namespace Lotus.DeNova
{
    /** \addtogroup DeNovaAstrologyType
	*@{*/
    /// <summary>
    /// Статический класс для определения всех типов данных астрологии.
    /// </summary>
    public static class XAstrologyTypedefs
    {
        #region Fields
        /// <summary>
        /// Змееносец.
        /// </summary>
        public static readonly AstrologyTypedef Ophiuchus = new()
        {
            Type = TAstrologicalSign.Ophiuchus,
            ZodiacSign = "Змееносец",
            StoneZodiac = "Алмаз",
            TreeZodiac = "Лиана",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Кецалькоатль.
        /// </summary>
        public static readonly AstrologyTypedef Quetzalcoatl = new()
        {
            Type = TAstrologicalSign.Quetzalcoatl,
            ZodiacSign = "Кецалькоатль",
            StoneZodiac = "Изумруд",
            TreeZodiac = "Ива",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Телец.
        /// </summary>
        public static readonly AstrologyTypedef Taurus = new()
        {
            Type= TAstrologicalSign.Taurus,
            ZodiacSign = "Телец",
            StoneZodiac = "Топаз",
            TreeZodiac = "Дуб",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Список всех типов данных астрологии.
        /// </summary>
        public static readonly AstrologyTypedef[] All = new AstrologyTypedef[]
        {
            Ophiuchus,
            Quetzalcoatl,
            Taurus
        };
        #endregion

        #region Main methods
        /// <summary>
        /// Найти указанные данные астрологии. 
        /// </summary>
        /// <param name="astrologicalSign">Знак зодиака.</param>
        /// <returns>Данные по астрологии или null.</returns>
        public static AstrologyTypedef? FindOrDefault(TAstrologicalSign? astrologicalSign)
        {
            if (astrologicalSign == null)
            {
                return null;
            }

            return Array.Find(All, x => x.Type == astrologicalSign.Value);
        }
        #endregion
    }
    /**@}*/
}