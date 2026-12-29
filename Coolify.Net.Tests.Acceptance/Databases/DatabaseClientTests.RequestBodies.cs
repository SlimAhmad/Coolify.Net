// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Databases;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Databases
{
    public partial class DatabaseClientTests
    {
        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddPostgreSqlDatabaseAsync()
        {
            // given
            var inputDatabase = new PostgreSqlDatabase
            {
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentName = "production",
                PostgresUser = "app"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/postgresql").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddPostgreSqlDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/postgresql",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_name = "production",
                    postgres_user = "app"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddMySqlDatabaseAsync()
        {
            // given
            var inputDatabase = new MySqlDatabase
            {
                Uuid = "ignored",
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment",
                Status = "ignored",
                DatabaseType = "ignored",
                LimitsMemory = "1G",
                MysqlDatabase = "shop"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/mysql").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddMySqlDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/mysql",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment",
                    limits_memory = "1G",
                    mysql_database = "shop"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddMariaDbDatabaseAsync()
        {
            // given
            var inputDatabase = new MariaDbDatabase
            {
                Uuid = "ignored",
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment",
                Status = "ignored",
                DatabaseType = "ignored",
                LimitsMemory = "1G",
                MariadbDatabase = "shop"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/mariadb").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddMariaDbDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/mariadb",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment",
                    limits_memory = "1G",
                    mariadb_database = "shop"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddMongoDbDatabaseAsync()
        {
            // given
            var inputDatabase = new MongoDbDatabase
            {
                Uuid = "ignored",
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment",
                Status = "ignored",
                DatabaseType = "ignored",
                LimitsMemory = "1G",
                MongoInitdbDatabase = "shop"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/mongodb").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddMongoDbDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/mongodb",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment",
                    limits_memory = "1G",
                    mongo_initdb_database = "shop"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddRedisDatabaseAsync()
        {
            // given
            var inputDatabase = new RedisDatabase
            {
                Uuid = "ignored",
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment",
                Status = "ignored",
                DatabaseType = "ignored",
                LimitsMemory = "1G",
                RedisConf = "appendonly yes"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/redis").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddRedisDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/redis",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment",
                    limits_memory = "1G",
                    redis_conf = "YXBwZW5kb25seSB5ZXM="
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddClickHouseDatabaseAsync()
        {
            // given
            var inputDatabase = new ClickHouseDatabase
            {
                Uuid = "ignored",
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment",
                Status = "ignored",
                DatabaseType = "ignored",
                LimitsMemory = "1G",
                ClickhouseAdminUser = "admin"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/clickhouse").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddClickHouseDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/clickhouse",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment",
                    limits_memory = "1G",
                    clickhouse_admin_user = "admin"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddDragonflyDatabaseAsync()
        {
            // given
            var inputDatabase = new DragonflyDatabase
            {
                Uuid = "ignored",
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment",
                Status = "ignored",
                DatabaseType = "ignored",
                LimitsMemory = "1G",
                DragonflyPassword = "secret"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/dragonfly").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddDragonflyDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/dragonfly",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment",
                    limits_memory = "1G",
                    dragonfly_password = "secret"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddKeyDbDatabaseAsync()
        {
            // given
            var inputDatabase = new KeyDbDatabase
            {
                Uuid = "ignored",
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment",
                Status = "ignored",
                DatabaseType = "ignored",
                LimitsMemory = "1G",
                KeydbPassword = "secret"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/keydb").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddKeyDbDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/keydb",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment",
                    limits_memory = "1G",
                    keydb_password = "secret"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyDatabaseAsync()
        {
            // given
            var inputDatabase = new Database
            {
                Uuid = "database",
                Name = "orders",
                ServerUuid = "ignored",
                ProjectUuid = "ignored",
                Status = "ignored",
                LimitsMemory = "2G"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/database").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { message = "Updated." }));

            // when
            await this.clientBroker.Client.Databases.ModifyDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/databases/database",
                expectedBody: new { name = "orders", limits_memory = "2G" });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddBackupAsync()
        {
            // given
            var inputBackup = new DatabaseBackup
            {
                Uuid = "backup",
                FrequencyExpression = "0 2 * * *",
                Enabled = true,
                NumberOfBackupsLocally = 7
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/database/backups").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddBackupAsync("database", inputBackup);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/database/backups",
                expectedBody: new
                {
                    frequency = "0 2 * * *",
                    enabled = true,
                    database_backup_retention_amount_locally = 7
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyBackupAsync()
        {
            // given
            var inputBackup = new DatabaseBackup
            {
                Uuid = "backup",
                FrequencyExpression = "0 2 * * *",
                Enabled = true,
                NumberOfBackupsLocally = 7
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/database/backups/backup").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { message = "Updated." }));

            // when
            await this.clientBroker.Client.Databases.ModifyBackupAsync("database", inputBackup);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/databases/database/backups/backup",
                expectedBody: new
                {
                    frequency = "0 2 * * *",
                    enabled = true,
                    database_backup_retention_amount_locally = 7
                });
        }
    }
}
