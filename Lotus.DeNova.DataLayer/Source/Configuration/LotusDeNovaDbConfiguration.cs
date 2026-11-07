using Lotus.DeNova.PlayerContext;
using Lotus.Repository;

using Microsoft.EntityFrameworkCore;

namespace Lotus.DeNova.DataLayer
{
    /// <summary>
    /// Статический класс для конфигурации и инициализации базы данных.
    /// </summary>
    public static class XDbConfiguration
    {
        /// <summary>
        /// Конфигурация и первоначальная инициализация базы данных.
        /// </summary>
        /// <remarks>
        /// Вызывается в <see cref="DeNovaDbContext.OnModelCreating(ModelBuilder)"/>.
        /// </remarks>
        /// <param name="modelBuilder">Интерфейс для построения моделей.</param>
        public static void ConfigurationDenovaDatabase(ModelBuilder modelBuilder)
        {
            //
            // ИГРОВОЙ КОНТЕКСТ
            //
            ModelBuilderUser(modelBuilder);
            ModelBuilderPerson(modelBuilder);
            ModelBuilderGame(modelBuilder);
            ModelBuilderGameSave(modelBuilder);


            // Первоначальная инициализация через миграцию
            XDbSeed.Create(modelBuilder);
        }

        /// <summary>
        /// Конфигурирование модели для типа <see cref="User"/>.
        /// </summary>
        /// <param name="modelBuilder">Интерфейс для построения моделей.</param>
        public static void ModelBuilderUser(ModelBuilder modelBuilder)
        {
            // Определение для таблицы
            var model = modelBuilder.Entity<User>();
            model.ToTable(User.TABLE_NAME, XDbConstants.SchemeName);
            model.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
            model.SetDatesPolicy();
        }

        /// <summary>
        /// Конфигурирование модели для типа <see cref="Person"/>.
        /// </summary>
        /// <param name="modelBuilder">Интерфейс для построения моделей.</param>
        public static void ModelBuilderPerson(ModelBuilder modelBuilder)
        {
            // Определение для таблицы
            var model = modelBuilder.Entity<Person>();
            model.ToTable(Person.TABLE_NAME, XDbConstants.SchemeName);
            model.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
            model.SetDatesPolicy();
        }

        /// <summary>
        /// Конфигурирование модели для типа <see cref="Game"/>.
        /// </summary>
        /// <param name="modelBuilder">Интерфейс для построения моделей.</param>
        public static void ModelBuilderGame(ModelBuilder modelBuilder)
        {
            // Определение для таблицы
            var model = modelBuilder.Entity<Game>();
            model.ToTable(Game.TABLE_NAME, XDbConstants.SchemeName);
            model.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
            model.SetDatesPolicy();
        }

        /// <summary>
        /// Конфигурирование модели для типа <see cref="GameSave"/>.
        /// </summary>
        /// <param name="modelBuilder">Интерфейс для построения моделей.</param>
        public static void ModelBuilderGameSave(ModelBuilder modelBuilder)
        {
            // Определение для таблицы
            var model = modelBuilder.Entity<GameSave>();
            model.ToTable(GameSave.TABLE_NAME, XDbConstants.SchemeName);
            model.Property(x => x.Id).HasDefaultValueSql("gen_random_uuid()");
            model.SetDatesPolicy();
        }
    }
}