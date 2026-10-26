using System.Diagnostics;

namespace Lotus.DeNova
{
    /** \addtogroup DeNovaScenarioType
	*@{*/
    /// <summary>
    /// Статический класс для определения всех типов сценариев.
    /// </summary>
    public static class XScenarioTypedefs
    {
        #region Fields
        /// <summary>
        /// Песочница.
        /// </summary>
        public static readonly ScenarioTypedef Sandbox = new()
        {
            Type = TScenarioType.Sandbox,
            Name = TScenarioType.Sandbox.ToString(),
            DisplayName = "Песочница",
            GameSettingTypeId = TGameSettingType.Sentra
        };

        /// <summary>
        /// Список всех типов сценариев.
        /// </summary>
        public static readonly ScenarioTypedef[] All = new ScenarioTypedef[]
        {
            Sandbox,
        };
        #endregion
    }
    /**@}*/
}