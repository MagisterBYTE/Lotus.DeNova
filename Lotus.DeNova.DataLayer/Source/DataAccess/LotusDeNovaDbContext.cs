using Lotus.DeNova.PlayerContext;
using Lotus.Repository;

using Microsoft.EntityFrameworkCore;

namespace Lotus.DeNova.DataLayer
{
    /// <summary>
    /// Контекст базы данных для хранения данных игровой вселенной DeNova.
    /// </summary>
    public class DeNovaDbContext : ContextDbStorageStructure
    {
        #region Properties
        //
        // ИГРОВОЙ КОНТЕКСТ
        //
        /// <summary>
        /// Пользователи.
        /// </summary>
        public DbSet<User> Users { get; set; } = default!;

        /// <summary>
        /// Персонажи.
        /// </summary>
        public DbSet<Person> Persons { get; set; } = default!;

        /// <summary>
        /// Игры.
        /// </summary>
        public DbSet<Game> Games { get; set; } = default!;

        /// <summary>
        /// Сохранения игр.
        /// </summary>
        public DbSet<GameSave> GameSaves { get; set; } = default!;
        #endregion

        #region Constructors
        /// <summary>
        /// Конструктор по умолчанию инициализирует объект класса предустановленными значениями.
        /// </summary>
        public DeNovaDbContext()
        {
        }

        /// <summary>
        /// Конструктор инициализирует объект класса указанными параметрами.
        /// </summary>
        /// <param name="options">Параметры конфигурации.</param>
        public DeNovaDbContext(DbContextOptions<DeNovaDbContext> options)
            : base(options)
        {
        }
        #endregion

        #region Override methods
        /// <summary>
        /// Конфигурирование моделей.
        /// </summary>
        /// <param name="modelBuilder">Интерфейс для построения моделей.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            XDbConfiguration.ConfigurationDenovaDatabase(modelBuilder);
        }
        #endregion
    }
}