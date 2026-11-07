using System.ComponentModel.DataAnnotations.Schema;

using Lotus.Core;
using Lotus.DeNova.Gameplay;

namespace Lotus.DeNova.PlayerContext
{
    /// <summary>
    /// Класс для определения игры.
    /// </summary>
    public class Game : EntityDb<Guid>
    {
        #region Const
        /// <summary>
        /// Имя таблицы.
        /// </summary>
        public const string TABLE_NAME = "Game";
        #endregion

        #region Properties
        /// <summary>
        /// Идентификатор игрока.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// Идентификатор типа сценария.
        /// </summary>
        public TScenarioType ScenarioTypeId { get; set; }

        /// <summary>
        /// Типа сценария.
        /// </summary>
        [NotMapped]
        public ScenarioTypedef ScenarioType
        {
            get { return XScenarioTypedefs.All.First(x => x.Type == ScenarioTypeId); }
        }

        /// <summary>
        /// Статус текущей(актуальной) игры.
        /// </summary>
        /// <remarks>
        /// Для каждого игрока может быть только одна актуальная игра.
        /// </remarks>
        public bool IsCurrent { get; set; }
        #endregion

        #region System methods
        /// <summary>
        /// Преобразование к текстовому представлению.
        /// </summary>
        /// <returns>Имя объекта.</returns>
        public override string ToString()
        {
            return ("Game");
        }
        #endregion
    }
}