// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Text.Json;
using Coolify.Net.Brokers.CoolifyApis;
using Coolify.Net.Brokers.Loggings;
using Coolify.Net.Models.Externals.Databases;
using Coolify.Net.Models.Foundations.Databases;
using Coolify.Net.Models.Foundations.Databases.Exceptions;
using Coolify.Net.Services.Foundations.Databases;
using Moq;
using Xeptions;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Databases
{
    public partial class DatabaseServiceTests
    {
        private readonly Mock<ICoolifyApiBroker> coolifyApiBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IDatabaseService databaseService;

        public DatabaseServiceTests()
        {
            this.coolifyApiBrokerMock = new Mock<ICoolifyApiBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.databaseService = new DatabaseService(
                coolifyApiBroker: this.coolifyApiBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() => Guid.NewGuid().ToString();

        private static ExternalDatabase CreateRandomExternalDatabase() =>
            new ExternalDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static Database CreateRandomDatabase() =>
            ConvertToDatabase(CreateRandomExternalDatabase());

        private static ExternalPostgreSqlDatabase CreateRandomExternalPostgreSqlDatabase() =>
            new ExternalPostgreSqlDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                PostgresUser = GetRandomString(),
                PostgresPassword = GetRandomString(),
                PostgresDb = GetRandomString(),
                PostgresInitdbArgs = GetRandomString(),
                PostgresHostAuthMethod = GetRandomString(),
                PostgresConf = GetRandomString()
            };

        private static PostgreSqlDatabase CreateRandomPostgreSqlDatabase() =>
            ConvertToPostgreSqlDatabase(CreateRandomExternalPostgreSqlDatabase());

        private static ExternalMySqlDatabase CreateRandomExternalMySqlDatabase() =>
            new ExternalMySqlDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                MysqlRootPassword = GetRandomString(),
                MysqlUser = GetRandomString(),
                MysqlPassword = GetRandomString(),
                MysqlDatabase = GetRandomString(),
                MysqlConf = GetRandomString()
            };

        private static MySqlDatabase CreateRandomMySqlDatabase() =>
            ConvertToMySqlDatabase(CreateRandomExternalMySqlDatabase());

        private static ExternalMariaDbDatabase CreateRandomExternalMariaDbDatabase() =>
            new ExternalMariaDbDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                MariadbRootPassword = GetRandomString(),
                MariadbUser = GetRandomString(),
                MariadbPassword = GetRandomString(),
                MariadbDatabase = GetRandomString(),
                MariadbConf = GetRandomString()
            };

        private static MariaDbDatabase CreateRandomMariaDbDatabase() =>
            ConvertToMariaDbDatabase(CreateRandomExternalMariaDbDatabase());

        private static ExternalMongoDbDatabase CreateRandomExternalMongoDbDatabase() =>
            new ExternalMongoDbDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                MongoInitdbRootUsername = GetRandomString(),
                MongoInitdbRootPassword = GetRandomString(),
                MongoInitdbDatabase = GetRandomString(),
                MongoConf = GetRandomString()
            };

        private static MongoDbDatabase CreateRandomMongoDbDatabase() =>
            ConvertToMongoDbDatabase(CreateRandomExternalMongoDbDatabase());

        private static ExternalRedisDatabase CreateRandomExternalRedisDatabase() =>
            new ExternalRedisDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                RedisPassword = GetRandomString(),
                RedisConf = GetRandomString()
            };

        private static RedisDatabase CreateRandomRedisDatabase() =>
            ConvertToRedisDatabase(CreateRandomExternalRedisDatabase());

        private static ExternalClickHouseDatabase CreateRandomExternalClickHouseDatabase() =>
            new ExternalClickHouseDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                ClickhouseAdminUser = GetRandomString(),
                ClickhouseAdminPassword = GetRandomString()
            };

        private static ClickHouseDatabase CreateRandomClickHouseDatabase() =>
            ConvertToClickHouseDatabase(CreateRandomExternalClickHouseDatabase());

        private static ExternalDragonflyDatabase CreateRandomExternalDragonflyDatabase() =>
            new ExternalDragonflyDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                DragonflyPassword = GetRandomString()
            };

        private static DragonflyDatabase CreateRandomDragonflyDatabase() =>
            ConvertToDragonflyDatabase(CreateRandomExternalDragonflyDatabase());

        private static ExternalKeyDbDatabase CreateRandomExternalKeyDbDatabase() =>
            new ExternalKeyDbDatabase
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Image = GetRandomString(),
                Status = GetRandomString(),
                PublicPort = new Random().Next(1, 9999),
                PublicPortTimeout = new Random().Next(1, 9999),
                IsPublic = true,
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                InstantDeploy = true,
                DatabaseType = GetRandomString(),
                InternalDbUrl = GetRandomString(),
                ExternalDbUrl = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                KeydbPassword = GetRandomString(),
                KeydbConf = GetRandomString()
            };

        private static KeyDbDatabase CreateRandomKeyDbDatabase() =>
            ConvertToKeyDbDatabase(CreateRandomExternalKeyDbDatabase());

        private static ExternalDatabaseBackup CreateRandomExternalDatabaseBackup() =>
            new ExternalDatabaseBackup
            {
                Uuid = GetRandomString(),
                FrequencyExpression = GetRandomString(),
                Enabled = true,
                SaveS3 = true,
                S3StorageUuid = GetRandomString(),
                DatabasesToBackup = GetRandomString(),
                DumpAll = true,
                BackupNow = true,
                NumberOfBackupsLocally = new Random().Next(1, 9999),
                RetentionDaysLocally = new Random().Next(1, 9999),
                NumberOfBackupsOnS3 = new Random().Next(1, 9999),
                RetentionDaysOnS3 = new Random().Next(1, 9999),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static DatabaseBackup CreateRandomDatabaseBackup() =>
            ConvertToDatabaseBackup(CreateRandomExternalDatabaseBackup());

        private static ExternalBackupExecution CreateRandomExternalBackupExecution() =>
            new ExternalBackupExecution
            {
                Uuid = GetRandomString(),
                Status = GetRandomString(),
                Message = GetRandomString(),
                Filename = GetRandomString(),
                Size = 1024,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static Database ConvertToDatabase(ExternalDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new Database());

        private static ExternalDatabase ConvertToExternalDatabaseOnModify(Database database) =>
            new ExternalDatabase
            {
                Uuid = database.Uuid,
                Name = database.Name,
                Description = database.Description,
                Image = database.Image,
                PublicPort = database.PublicPort,
                PublicPortTimeout = database.PublicPortTimeout,
                IsPublic = database.IsPublic,
                LimitsMemory = database.LimitsMemory,
                LimitsMemorySwap = database.LimitsMemorySwap,
                LimitsMemorySwappiness = database.LimitsMemorySwappiness,
                LimitsMemoryReservation = database.LimitsMemoryReservation,
                LimitsCpus = database.LimitsCpus,
                LimitsCpuset = database.LimitsCpuset,
                LimitsCpuShares = database.LimitsCpuShares,
                InstantDeploy = database.InstantDeploy
            };

        private static PostgreSqlDatabase ConvertToPostgreSqlDatabase(ExternalPostgreSqlDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new PostgreSqlDatabase
            {
                PostgresUser = externalDatabase.PostgresUser,
                PostgresPassword = externalDatabase.PostgresPassword,
                PostgresDb = externalDatabase.PostgresDb,
                PostgresInitdbArgs = externalDatabase.PostgresInitdbArgs,
                PostgresHostAuthMethod = externalDatabase.PostgresHostAuthMethod,
                PostgresConf = externalDatabase.PostgresConf
            });

        private static ExternalPostgreSqlDatabase ConvertToExternalPostgreSqlDatabase(PostgreSqlDatabase database) =>
            MapToExternalDatabase(database, new ExternalPostgreSqlDatabase
            {
                PostgresUser = database.PostgresUser,
                PostgresPassword = database.PostgresPassword,
                PostgresDb = database.PostgresDb,
                PostgresInitdbArgs = database.PostgresInitdbArgs,
                PostgresHostAuthMethod = database.PostgresHostAuthMethod,
                PostgresConf = ConvertToBase64(database.PostgresConf)
            });

        private static MySqlDatabase ConvertToMySqlDatabase(ExternalMySqlDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new MySqlDatabase
            {
                MysqlRootPassword = externalDatabase.MysqlRootPassword,
                MysqlUser = externalDatabase.MysqlUser,
                MysqlPassword = externalDatabase.MysqlPassword,
                MysqlDatabase = externalDatabase.MysqlDatabase,
                MysqlConf = externalDatabase.MysqlConf
            });

        private static ExternalMySqlDatabase ConvertToExternalMySqlDatabase(MySqlDatabase database) =>
            MapToExternalDatabase(database, new ExternalMySqlDatabase
            {
                MysqlRootPassword = database.MysqlRootPassword,
                MysqlUser = database.MysqlUser,
                MysqlPassword = database.MysqlPassword,
                MysqlDatabase = database.MysqlDatabase,
                MysqlConf = ConvertToBase64(database.MysqlConf)
            });

        private static MariaDbDatabase ConvertToMariaDbDatabase(ExternalMariaDbDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new MariaDbDatabase
            {
                MariadbRootPassword = externalDatabase.MariadbRootPassword,
                MariadbUser = externalDatabase.MariadbUser,
                MariadbPassword = externalDatabase.MariadbPassword,
                MariadbDatabase = externalDatabase.MariadbDatabase,
                MariadbConf = externalDatabase.MariadbConf
            });

        private static ExternalMariaDbDatabase ConvertToExternalMariaDbDatabase(MariaDbDatabase database) =>
            MapToExternalDatabase(database, new ExternalMariaDbDatabase
            {
                MariadbRootPassword = database.MariadbRootPassword,
                MariadbUser = database.MariadbUser,
                MariadbPassword = database.MariadbPassword,
                MariadbDatabase = database.MariadbDatabase,
                MariadbConf = ConvertToBase64(database.MariadbConf)
            });

        private static MongoDbDatabase ConvertToMongoDbDatabase(ExternalMongoDbDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new MongoDbDatabase
            {
                MongoInitdbRootUsername = externalDatabase.MongoInitdbRootUsername,
                MongoInitdbRootPassword = externalDatabase.MongoInitdbRootPassword,
                MongoInitdbDatabase = externalDatabase.MongoInitdbDatabase,
                MongoConf = externalDatabase.MongoConf
            });

        private static ExternalMongoDbDatabase ConvertToExternalMongoDbDatabase(MongoDbDatabase database) =>
            MapToExternalDatabase(database, new ExternalMongoDbDatabase
            {
                MongoInitdbRootUsername = database.MongoInitdbRootUsername,
                MongoInitdbRootPassword = database.MongoInitdbRootPassword,
                MongoInitdbDatabase = database.MongoInitdbDatabase,
                MongoConf = ConvertToBase64(database.MongoConf)
            });

        private static RedisDatabase ConvertToRedisDatabase(ExternalRedisDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new RedisDatabase
            {
                RedisPassword = externalDatabase.RedisPassword,
                RedisConf = externalDatabase.RedisConf
            });

        private static ExternalRedisDatabase ConvertToExternalRedisDatabase(RedisDatabase database) =>
            MapToExternalDatabase(database, new ExternalRedisDatabase
            {
                RedisPassword = database.RedisPassword,
                RedisConf = ConvertToBase64(database.RedisConf)
            });

        private static ClickHouseDatabase ConvertToClickHouseDatabase(ExternalClickHouseDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new ClickHouseDatabase
            {
                ClickhouseAdminUser = externalDatabase.ClickhouseAdminUser,
                ClickhouseAdminPassword = externalDatabase.ClickhouseAdminPassword
            });

        private static ExternalClickHouseDatabase ConvertToExternalClickHouseDatabase(ClickHouseDatabase database) =>
            MapToExternalDatabase(database, new ExternalClickHouseDatabase
            {
                ClickhouseAdminUser = database.ClickhouseAdminUser,
                ClickhouseAdminPassword = database.ClickhouseAdminPassword
            });

        private static DragonflyDatabase ConvertToDragonflyDatabase(ExternalDragonflyDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new DragonflyDatabase
            {
                DragonflyPassword = externalDatabase.DragonflyPassword
            });

        private static ExternalDragonflyDatabase ConvertToExternalDragonflyDatabase(DragonflyDatabase database) =>
            MapToExternalDatabase(database, new ExternalDragonflyDatabase
            {
                DragonflyPassword = database.DragonflyPassword
            });

        private static KeyDbDatabase ConvertToKeyDbDatabase(ExternalKeyDbDatabase externalDatabase) =>
            MapToDatabase(externalDatabase, new KeyDbDatabase
            {
                KeydbPassword = externalDatabase.KeydbPassword,
                KeydbConf = externalDatabase.KeydbConf
            });

        private static ExternalKeyDbDatabase ConvertToExternalKeyDbDatabase(KeyDbDatabase database) =>
            MapToExternalDatabase(database, new ExternalKeyDbDatabase
            {
                KeydbPassword = database.KeydbPassword,
                KeydbConf = ConvertToBase64(database.KeydbConf)
            });

        private static TDatabase MapToDatabase<TDatabase>(ExternalDatabase externalDatabase, TDatabase database)
            where TDatabase : Database
        {
            database.Uuid = externalDatabase.Uuid;
            database.Name = externalDatabase.Name;
            database.Description = externalDatabase.Description;
            database.ServerUuid = externalDatabase.ServerUuid;
            database.ProjectUuid = externalDatabase.ProjectUuid;
            database.EnvironmentUuid = externalDatabase.EnvironmentUuid;
            database.EnvironmentName = externalDatabase.EnvironmentName;
            database.DestinationUuid = externalDatabase.DestinationUuid;
            database.Image = externalDatabase.Image;
            database.Status = externalDatabase.Status;
            database.PublicPort = externalDatabase.PublicPort;
            database.PublicPortTimeout = externalDatabase.PublicPortTimeout;
            database.IsPublic = externalDatabase.IsPublic;
            database.LimitsMemory = externalDatabase.LimitsMemory;
            database.LimitsMemorySwap = externalDatabase.LimitsMemorySwap;
            database.LimitsMemorySwappiness = externalDatabase.LimitsMemorySwappiness;
            database.LimitsMemoryReservation = externalDatabase.LimitsMemoryReservation;
            database.LimitsCpus = externalDatabase.LimitsCpus;
            database.LimitsCpuset = externalDatabase.LimitsCpuset;
            database.LimitsCpuShares = externalDatabase.LimitsCpuShares;
            database.DatabaseType = externalDatabase.DatabaseType;
            database.InternalDbUrl = externalDatabase.InternalDbUrl;
            database.ExternalDbUrl = externalDatabase.ExternalDbUrl;
            database.CreatedAt = externalDatabase.CreatedAt;
            database.UpdatedAt = externalDatabase.UpdatedAt;

            return database;
        }

        private static TExternalDatabase MapToExternalDatabase<TExternalDatabase>(
            Database database, TExternalDatabase externalDatabase) where TExternalDatabase : ExternalDatabase
        {
            externalDatabase.Name = database.Name;
            externalDatabase.Description = database.Description;
            externalDatabase.ServerUuid = database.ServerUuid;
            externalDatabase.ProjectUuid = database.ProjectUuid;
            externalDatabase.EnvironmentUuid = database.EnvironmentUuid;
            externalDatabase.EnvironmentName = database.EnvironmentName;
            externalDatabase.DestinationUuid = database.DestinationUuid;
            externalDatabase.Image = database.Image;
            externalDatabase.PublicPort = database.PublicPort;
            externalDatabase.PublicPortTimeout = database.PublicPortTimeout;
            externalDatabase.IsPublic = database.IsPublic;
            externalDatabase.LimitsMemory = database.LimitsMemory;
            externalDatabase.LimitsMemorySwap = database.LimitsMemorySwap;
            externalDatabase.LimitsMemorySwappiness = database.LimitsMemorySwappiness;
            externalDatabase.LimitsMemoryReservation = database.LimitsMemoryReservation;
            externalDatabase.LimitsCpus = database.LimitsCpus;
            externalDatabase.LimitsCpuset = database.LimitsCpuset;
            externalDatabase.LimitsCpuShares = database.LimitsCpuShares;
            externalDatabase.InstantDeploy = database.InstantDeploy;

            return externalDatabase;
        }

        private static DatabaseBackup ConvertToDatabaseBackup(ExternalDatabaseBackup externalDatabaseBackup) =>
            new DatabaseBackup
            {
                Uuid = externalDatabaseBackup.Uuid,
                FrequencyExpression = externalDatabaseBackup.FrequencyExpression,
                Enabled = externalDatabaseBackup.Enabled,
                SaveS3 = externalDatabaseBackup.SaveS3,
                DatabasesToBackup = externalDatabaseBackup.DatabasesToBackup,
                DumpAll = externalDatabaseBackup.DumpAll,
                NumberOfBackupsLocally = externalDatabaseBackup.NumberOfBackupsLocally,
                RetentionDaysLocally = externalDatabaseBackup.RetentionDaysLocally,
                NumberOfBackupsOnS3 = externalDatabaseBackup.NumberOfBackupsOnS3,
                RetentionDaysOnS3 = externalDatabaseBackup.RetentionDaysOnS3,
                CreatedAt = externalDatabaseBackup.CreatedAt,
                UpdatedAt = externalDatabaseBackup.UpdatedAt
            };

        private static ExternalDatabaseBackup ConvertToExternalDatabaseBackup(DatabaseBackup backup) =>
            new ExternalDatabaseBackup
            {
                Uuid = backup.Uuid,
                FrequencyExpression = backup.FrequencyExpression,
                Enabled = backup.Enabled,
                SaveS3 = backup.SaveS3,
                S3StorageUuid = backup.S3StorageUuid,
                DatabasesToBackup = backup.DatabasesToBackup,
                DumpAll = backup.DumpAll,
                BackupNow = backup.BackupNow,
                NumberOfBackupsLocally = backup.NumberOfBackupsLocally,
                RetentionDaysLocally = backup.RetentionDaysLocally,
                NumberOfBackupsOnS3 = backup.NumberOfBackupsOnS3,
                RetentionDaysOnS3 = backup.RetentionDaysOnS3
            };

        private static BackupExecution ConvertToBackupExecution(ExternalBackupExecution externalBackupExecution) =>
            new BackupExecution
            {
                Uuid = externalBackupExecution.Uuid,
                Status = externalBackupExecution.Status,
                Message = externalBackupExecution.Message,
                Filename = externalBackupExecution.Filename,
                Size = externalBackupExecution.Size,
                CreatedAt = externalBackupExecution.CreatedAt,
                UpdatedAt = externalBackupExecution.UpdatedAt
            };

        private static string ConvertToBase64(string text) =>
            text is null ? null : Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

        private static bool IsSameExternalDatabase(ExternalDatabase actual, ExternalDatabase expected) =>
            actual.Uuid == expected.Uuid
            && JsonSerializer.Serialize<object>(actual) == JsonSerializer.Serialize<object>(expected);

        private static bool IsSameExternalDatabaseBackup(ExternalDatabaseBackup actual, ExternalDatabaseBackup expected) =>
            actual.Uuid == expected.Uuid
            && JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static HttpRequestException CreateHttpRequestException(HttpStatusCode statusCode) =>
            new HttpRequestException(
                message: "HTTP error occurred.",
                inner: null,
                statusCode: statusCode);

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static DatabaseDependencyValidationException CreateInvalidDatabaseDependencyValidationException(
            HttpRequestException httpRequestException)
        {
            var invalidDatabaseException = new InvalidDatabaseException(
                message: "Invalid database.",
                innerException: httpRequestException);

            return new DatabaseDependencyValidationException(
                message: "Database dependency validation error occurred, fix the errors and try again.",
                innerException: invalidDatabaseException);
        }

        private static DatabaseDependencyValidationException CreateAlreadyExistsDatabaseDependencyValidationException(
            HttpRequestException httpRequestException)
        {
            var alreadyExistsDatabaseException = new AlreadyExistsDatabaseException(
                message: "Database already exists.",
                innerException: httpRequestException);

            return new DatabaseDependencyValidationException(
                message: "Database dependency validation error occurred, fix the errors and try again.",
                innerException: alreadyExistsDatabaseException);
        }

        private static DatabaseDependencyException CreateFailedDatabaseDependencyException(
            HttpRequestException httpRequestException)
        {
            var failedDatabaseDependencyException = new FailedDatabaseDependencyException(
                message: "Failed database dependency error occurred.",
                innerException: httpRequestException);

            return new DatabaseDependencyException(
                message: "Database dependency error occurred, contact support.",
                innerException: failedDatabaseDependencyException);
        }

        private static DatabaseServiceException CreateFailedDatabaseServiceException(Exception exception)
        {
            var failedDatabaseServiceException = new FailedDatabaseServiceException(
                message: "Failed database service error occurred.",
                innerException: exception);

            return new DatabaseServiceException(
                message: "Database service error occurred, contact support.",
                innerException: failedDatabaseServiceException);
        }
    }
}
