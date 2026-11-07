using Lotus.Core;
using Lotus.DeNova.DataLayer;
using Lotus.DeNova.PlayerContext;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lotus.DeNova.Test
{
    /// <summary>
    /// Фабрика тестового окружения без зависимости от WebApp/<c>Program</c>.
    /// Поддерживает прогон на <see cref="DataStorageInMemory"/> и PostgreSQL.
    /// </summary>
    public sealed class DeNovaDefaultFactory : IDisposable
    {
        /// <summary>
        /// Идентификатор тестового пользователя.
        /// </summary>
        public static readonly Guid DefaultUserId = Guid.Parse("42863dae-924f-4385-9967-fb800f44a984");

        /// <summary>
        /// Наборы хранилищ для Theory-тестов: сначала InMemory, затем Postgres.
        /// </summary>
        public static TheoryData<TStorageKind> StorageKinds { get; } =
        [
            TStorageKind.InMemory,
            TStorageKind.Postgres,
        ];

        private readonly ServiceProvider _rootProvider;
        private readonly IServiceScope _scope;
        private readonly string? _postgresConnectionString;
        private bool _disposed;

        /// <summary>
        /// Тип хранилища текущего окружения.
        /// </summary>
        public TStorageKind StorageKind { get; }

        /// <summary>
        /// Поставщик сервисов.
        /// </summary>
        public IServiceProvider ServiceProvider => _scope.ServiceProvider;

        /// <summary>
        /// Конструктор инициализирует окружение указанным типом хранилища.
        /// </summary>
        /// <param name="storageKind">Тип хранилища.</param>
        public DeNovaDefaultFactory(TStorageKind storageKind)
        {
            StorageKind = storageKind;

            var services = new ServiceCollection();
            services.AddScoped<ILotusPersonService, PersonService>();
            services.AddScoped<ILotusGameService, GameService>();

            if (storageKind == TStorageKind.InMemory)
            {
                services.AddSingleton<ILotusDataStorage, DeNovaTestDataStorage>();
            }
            else
            {
                _postgresConnectionString = BuildPostgresConnectionString();
                var connectionString = _postgresConnectionString;

                services.AddDbContext<DeNovaDbContext>(options => options.UseNpgsql(connectionString));
                services.AddScoped<ILotusDataStorage, DataStorageDeNova>();
            }

            _rootProvider = services.BuildServiceProvider();
            _scope = _rootProvider.CreateScope();

            if (storageKind == TStorageKind.Postgres)
            {
                var context = _scope.ServiceProvider.GetRequiredService<DeNovaDbContext>();
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            if (_postgresConnectionString is not null)
            {
                try
                {
                    var options = new DbContextOptionsBuilder<DeNovaDbContext>()
                        .UseNpgsql(_postgresConnectionString)
                        .Options;

                    using var context = new DeNovaDbContext(options);
                    context.Database.EnsureDeleted();
                }
                catch
                {
                    // Игнорируем ошибки очистки тестовой БД.
                }
            }

            _scope.Dispose();
            _rootProvider.Dispose();
            _disposed = true;
        }

        private static string BuildPostgresConnectionString()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var options = configuration
                .GetSection("PostgresDbConnection")
                .Get<PostgresDbConnectionOptions>()
                ?? throw new InvalidOperationException(
                    "Секция PostgresDbConnection не найдена в appsettings.json.");

            if (string.IsNullOrWhiteSpace(options.Server) ||
                string.IsNullOrWhiteSpace(options.Port) ||
                string.IsNullOrWhiteSpace(options.UserId) ||
                string.IsNullOrWhiteSpace(options.Password))
            {
                throw new InvalidOperationException(
                    "Параметры PostgresDbConnection заполнены неполностью.");
            }

            var dbName = $"denova_test_{Math.Abs(Guid.NewGuid().GetHashCode())}";
            return $"Host={options.Server};Port={options.Port};Username={options.UserId};Password={options.Password};Database={dbName}";
        }
    }
}
