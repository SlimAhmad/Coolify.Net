// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text;
using Coolify.Net.Brokers.CoolifyApis;
using Coolify.Net.Brokers.Loggings;
using Coolify.Net.Models.Externals.Databases;
using Coolify.Net.Models.Foundations.Databases;

namespace Coolify.Net.Services.Foundations.Databases
{
    public partial class DatabaseService : IDatabaseService
    {
        private readonly ICoolifyApiBroker coolifyApiBroker;
        private readonly ILoggingBroker loggingBroker;

        public DatabaseService(
            ICoolifyApiBroker coolifyApiBroker,
            ILoggingBroker loggingBroker)
        {
            this.coolifyApiBroker = coolifyApiBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<IEnumerable<Database>> RetrieveAllDatabasesAsync(
            CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    IEnumerable<ExternalDatabase> externalDatabases =
                        await this.coolifyApiBroker.GetAllDatabasesAsync(cancellationToken);

                    return externalDatabases.Select(ConvertToDatabase);
                });

        public ValueTask<Database> RetrieveDatabaseByUuidAsync(
            string databaseUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);

                    ExternalDatabase externalDatabase =
                        await this.coolifyApiBroker.GetDatabaseByUuidAsync(databaseUuid, cancellationToken);

                    return ConvertToDatabase(externalDatabase);
                });

        public ValueTask<PostgreSqlDatabase> AddPostgreSqlDatabaseAsync(
            PostgreSqlDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalPostgreSqlDatabase externalDatabase = ConvertToExternalPostgreSqlDatabase(database);

                    ExternalPostgreSqlDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostPostgreSqlDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToPostgreSqlDatabase(returnedExternalDatabase);
                });

        public ValueTask<MySqlDatabase> AddMySqlDatabaseAsync(
            MySqlDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalMySqlDatabase externalDatabase = ConvertToExternalMySqlDatabase(database);

                    ExternalMySqlDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostMySqlDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToMySqlDatabase(returnedExternalDatabase);
                });

        public ValueTask<MariaDbDatabase> AddMariaDbDatabaseAsync(
            MariaDbDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalMariaDbDatabase externalDatabase = ConvertToExternalMariaDbDatabase(database);

                    ExternalMariaDbDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostMariaDbDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToMariaDbDatabase(returnedExternalDatabase);
                });

        public ValueTask<MongoDbDatabase> AddMongoDbDatabaseAsync(
            MongoDbDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalMongoDbDatabase externalDatabase = ConvertToExternalMongoDbDatabase(database);

                    ExternalMongoDbDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostMongoDbDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToMongoDbDatabase(returnedExternalDatabase);
                });

        public ValueTask<RedisDatabase> AddRedisDatabaseAsync(
            RedisDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalRedisDatabase externalDatabase = ConvertToExternalRedisDatabase(database);

                    ExternalRedisDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostRedisDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToRedisDatabase(returnedExternalDatabase);
                });

        public ValueTask<ClickHouseDatabase> AddClickHouseDatabaseAsync(
            ClickHouseDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalClickHouseDatabase externalDatabase = ConvertToExternalClickHouseDatabase(database);

                    ExternalClickHouseDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostClickHouseDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToClickHouseDatabase(returnedExternalDatabase);
                });

        public ValueTask<DragonflyDatabase> AddDragonflyDatabaseAsync(
            DragonflyDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalDragonflyDatabase externalDatabase = ConvertToExternalDragonflyDatabase(database);

                    ExternalDragonflyDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostDragonflyDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToDragonflyDatabase(returnedExternalDatabase);
                });

        public ValueTask<KeyDbDatabase> AddKeyDbDatabaseAsync(
            KeyDbDatabase database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseIsNotNull(database);

                    ExternalKeyDbDatabase externalDatabase = ConvertToExternalKeyDbDatabase(database);

                    ExternalKeyDbDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PostKeyDbDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToKeyDbDatabase(returnedExternalDatabase);
                });

        public ValueTask<Database> ModifyDatabaseAsync(
            Database database, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseOnModify(database);

                    ExternalDatabase externalDatabase = ConvertToExternalDatabaseOnModify(database);

                    ExternalDatabase returnedExternalDatabase =
                        await this.coolifyApiBroker.PatchDatabaseAsync(externalDatabase, cancellationToken);

                    return ConvertToDatabase(returnedExternalDatabase);
                });

        public ValueTask RemoveDatabaseAsync(
            string databaseUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);

                    await this.coolifyApiBroker.DeleteDatabaseAsync(databaseUuid, cancellationToken);
                });

        public ValueTask<IEnumerable<DatabaseBackup>> RetrieveAllBackupsAsync(
            string databaseUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);

                    IEnumerable<ExternalDatabaseBackup> externalBackups =
                        await this.coolifyApiBroker.GetDatabaseBackupsAsync(databaseUuid, cancellationToken);

                    return externalBackups.Select(ConvertToDatabaseBackup);
                });

        public ValueTask<DatabaseBackup> AddBackupAsync(
            string databaseUuid, DatabaseBackup backup, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    ValidateBackupIsNotNull(backup);

                    ExternalDatabaseBackup externalBackup = ConvertToExternalDatabaseBackup(backup);

                    ExternalDatabaseBackup returnedExternalBackup =
                        await this.coolifyApiBroker.PostDatabaseBackupAsync(databaseUuid, externalBackup, cancellationToken);

                    return ConvertToDatabaseBackup(returnedExternalBackup);
                });

        public ValueTask<DatabaseBackup> ModifyBackupAsync(
            string databaseUuid, DatabaseBackup backup, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    ValidateBackupOnModify(backup);

                    ExternalDatabaseBackup externalBackup = ConvertToExternalDatabaseBackup(backup);

                    ExternalDatabaseBackup returnedExternalBackup =
                        await this.coolifyApiBroker.PatchDatabaseBackupAsync(
                            databaseUuid, backup.Uuid, externalBackup, cancellationToken);

                    return ConvertToDatabaseBackup(returnedExternalBackup);
                });

        public ValueTask RemoveBackupAsync(
            string databaseUuid, string backupUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    ValidateBackupUuid(backupUuid);

                    await this.coolifyApiBroker.DeleteDatabaseBackupAsync(databaseUuid, backupUuid, cancellationToken);
                });

        public ValueTask<IEnumerable<BackupExecution>> RetrieveAllBackupExecutionsAsync(
            string databaseUuid, string backupUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    ValidateBackupUuid(backupUuid);

                    IEnumerable<ExternalBackupExecution> externalExecutions =
                        await this.coolifyApiBroker.GetDatabaseBackupExecutionsAsync(
                            databaseUuid, backupUuid, cancellationToken);

                    return externalExecutions.Select(ConvertToBackupExecution);
                });

        public ValueTask RemoveBackupExecutionAsync(
            string databaseUuid, string backupUuid, string executionUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    ValidateBackupUuid(backupUuid);
                    ValidateExecutionUuid(executionUuid);

                    await this.coolifyApiBroker.DeleteDatabaseBackupExecutionAsync(
                        databaseUuid, backupUuid, executionUuid, cancellationToken);
                });

        public ValueTask StartDatabaseAsync(
            string databaseUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    await this.coolifyApiBroker.PostDatabaseStartAsync(databaseUuid, cancellationToken);
                });

        public ValueTask StopDatabaseAsync(
            string databaseUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    await this.coolifyApiBroker.PostDatabaseStopAsync(databaseUuid, cancellationToken);
                });

        public ValueTask RestartDatabaseAsync(
            string databaseUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateDatabaseUuid(databaseUuid);
                    await this.coolifyApiBroker.PostDatabaseRestartAsync(databaseUuid, cancellationToken);
                });

        // ---- Conversion helpers ----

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
    }
}
