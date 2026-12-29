// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Externals.Databases;
using Coolify.Net.Models.Foundations.Databases;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Databases
{
    public partial class DatabaseServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAllDatabasesAsync()
        {
            List<ExternalDatabase> randomExternalDatabases =
                Enumerable.Range(0, 3).Select(_ => CreateRandomExternalDatabase()).ToList();

            IEnumerable<Database> expectedDatabases = randomExternalDatabases.Select(ConvertToDatabase);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.GetAllDatabasesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(randomExternalDatabases);

            IEnumerable<Database> actualDatabases = await this.databaseService.RetrieveAllDatabasesAsync();

            actualDatabases.Should().BeEquivalentTo(expectedDatabases);

            this.coolifyApiBrokerMock.Verify(
                broker => broker.GetAllDatabasesAsync(It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveDatabaseByUuidAsync()
        {
            ExternalDatabase randomExternalDatabase = CreateRandomExternalDatabase();
            string inputDatabaseUuid = randomExternalDatabase.Uuid;
            Database expectedDatabase = ConvertToDatabase(randomExternalDatabase);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.GetDatabaseByUuidAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()))
                .ReturnsAsync(randomExternalDatabase);

            Database actualDatabase = await this.databaseService.RetrieveDatabaseByUuidAsync(inputDatabaseUuid);

            actualDatabase.Should().BeEquivalentTo(expectedDatabase);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.GetDatabaseByUuidAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddPostgreSqlDatabaseAsync()
        {
            PostgreSqlDatabase inputDatabase = CreateRandomPostgreSqlDatabase();
            ExternalPostgreSqlDatabase inputExternal = ConvertToExternalPostgreSqlDatabase(inputDatabase);
            ExternalPostgreSqlDatabase returnedExternalDatabase = CreateRandomExternalPostgreSqlDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostPostgreSqlDatabaseAsync(
                    It.Is<ExternalPostgreSqlDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            PostgreSqlDatabase actualDatabase = await this.databaseService.AddPostgreSqlDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToPostgreSqlDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostPostgreSqlDatabaseAsync(
                    It.Is<ExternalPostgreSqlDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddMySqlDatabaseAsync()
        {
            MySqlDatabase inputDatabase = CreateRandomMySqlDatabase();
            ExternalMySqlDatabase inputExternal = ConvertToExternalMySqlDatabase(inputDatabase);
            ExternalMySqlDatabase returnedExternalDatabase = CreateRandomExternalMySqlDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostMySqlDatabaseAsync(
                    It.Is<ExternalMySqlDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            MySqlDatabase actualDatabase = await this.databaseService.AddMySqlDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToMySqlDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostMySqlDatabaseAsync(
                    It.Is<ExternalMySqlDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddMariaDbDatabaseAsync()
        {
            MariaDbDatabase inputDatabase = CreateRandomMariaDbDatabase();
            ExternalMariaDbDatabase inputExternal = ConvertToExternalMariaDbDatabase(inputDatabase);
            ExternalMariaDbDatabase returnedExternalDatabase = CreateRandomExternalMariaDbDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostMariaDbDatabaseAsync(
                    It.Is<ExternalMariaDbDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            MariaDbDatabase actualDatabase = await this.databaseService.AddMariaDbDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToMariaDbDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostMariaDbDatabaseAsync(
                    It.Is<ExternalMariaDbDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddMongoDbDatabaseAsync()
        {
            MongoDbDatabase inputDatabase = CreateRandomMongoDbDatabase();
            ExternalMongoDbDatabase inputExternal = ConvertToExternalMongoDbDatabase(inputDatabase);
            ExternalMongoDbDatabase returnedExternalDatabase = CreateRandomExternalMongoDbDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostMongoDbDatabaseAsync(
                    It.Is<ExternalMongoDbDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            MongoDbDatabase actualDatabase = await this.databaseService.AddMongoDbDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToMongoDbDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostMongoDbDatabaseAsync(
                    It.Is<ExternalMongoDbDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddRedisDatabaseAsync()
        {
            RedisDatabase inputDatabase = CreateRandomRedisDatabase();
            ExternalRedisDatabase inputExternal = ConvertToExternalRedisDatabase(inputDatabase);
            ExternalRedisDatabase returnedExternalDatabase = CreateRandomExternalRedisDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostRedisDatabaseAsync(
                    It.Is<ExternalRedisDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            RedisDatabase actualDatabase = await this.databaseService.AddRedisDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToRedisDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostRedisDatabaseAsync(
                    It.Is<ExternalRedisDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddClickHouseDatabaseAsync()
        {
            ClickHouseDatabase inputDatabase = CreateRandomClickHouseDatabase();
            ExternalClickHouseDatabase inputExternal = ConvertToExternalClickHouseDatabase(inputDatabase);
            ExternalClickHouseDatabase returnedExternalDatabase = CreateRandomExternalClickHouseDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostClickHouseDatabaseAsync(
                    It.Is<ExternalClickHouseDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            ClickHouseDatabase actualDatabase = await this.databaseService.AddClickHouseDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToClickHouseDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostClickHouseDatabaseAsync(
                    It.Is<ExternalClickHouseDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddDragonflyDatabaseAsync()
        {
            DragonflyDatabase inputDatabase = CreateRandomDragonflyDatabase();
            ExternalDragonflyDatabase inputExternal = ConvertToExternalDragonflyDatabase(inputDatabase);
            ExternalDragonflyDatabase returnedExternalDatabase = CreateRandomExternalDragonflyDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostDragonflyDatabaseAsync(
                    It.Is<ExternalDragonflyDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            DragonflyDatabase actualDatabase = await this.databaseService.AddDragonflyDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToDragonflyDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostDragonflyDatabaseAsync(
                    It.Is<ExternalDragonflyDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddKeyDbDatabaseAsync()
        {
            KeyDbDatabase inputDatabase = CreateRandomKeyDbDatabase();
            ExternalKeyDbDatabase inputExternal = ConvertToExternalKeyDbDatabase(inputDatabase);
            ExternalKeyDbDatabase returnedExternalDatabase = CreateRandomExternalKeyDbDatabase();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostKeyDbDatabaseAsync(
                    It.Is<ExternalKeyDbDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            KeyDbDatabase actualDatabase = await this.databaseService.AddKeyDbDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(ConvertToKeyDbDatabase(returnedExternalDatabase));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostKeyDbDatabaseAsync(
                    It.Is<ExternalKeyDbDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldModifyDatabaseAsync()
        {
            Database inputDatabase = ConvertToDatabase(CreateRandomExternalDatabase());
            ExternalDatabase inputExternal = ConvertToExternalDatabaseOnModify(inputDatabase);
            ExternalDatabase returnedExternalDatabase = CreateRandomExternalDatabase();
            Database expectedDatabase = ConvertToDatabase(returnedExternalDatabase);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PatchDatabaseAsync(
                    It.Is<ExternalDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalDatabase);

            Database actualDatabase = await this.databaseService.ModifyDatabaseAsync(inputDatabase);

            actualDatabase.Should().BeEquivalentTo(expectedDatabase);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PatchDatabaseAsync(
                    It.Is<ExternalDatabase>(external => IsSameExternalDatabase(external, inputExternal)),
                    It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveDatabaseAsync()
        {
            string inputDatabaseUuid = GetRandomString();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.DeleteDatabaseAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.databaseService.RemoveDatabaseAsync(inputDatabaseUuid);

            this.coolifyApiBrokerMock.Verify(
                broker => broker.DeleteDatabaseAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveAllBackupsAsync()
        {
            string inputDatabaseUuid = GetRandomString();

            List<ExternalDatabaseBackup> randomExternalBackups =
                Enumerable.Range(0, 3).Select(_ => CreateRandomExternalDatabaseBackup()).ToList();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.GetDatabaseBackupsAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()))
                .ReturnsAsync(randomExternalBackups);

            IEnumerable<DatabaseBackup> actualBackups =
                await this.databaseService.RetrieveAllBackupsAsync(inputDatabaseUuid);

            actualBackups.Should().BeEquivalentTo(randomExternalBackups.Select(ConvertToDatabaseBackup));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.GetDatabaseBackupsAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddBackupAsync()
        {
            string inputDatabaseUuid = GetRandomString();
            DatabaseBackup inputBackup = CreateRandomDatabaseBackup();
            ExternalDatabaseBackup inputExternal = ConvertToExternalDatabaseBackup(inputBackup);
            ExternalDatabaseBackup returnedExternalBackup = CreateRandomExternalDatabaseBackup();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostDatabaseBackupAsync(
                    inputDatabaseUuid,
                    It.Is<ExternalDatabaseBackup>(external => IsSameExternalDatabaseBackup(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalBackup);

            DatabaseBackup actualBackup = await this.databaseService.AddBackupAsync(inputDatabaseUuid, inputBackup);

            actualBackup.Should().BeEquivalentTo(ConvertToDatabaseBackup(returnedExternalBackup));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostDatabaseBackupAsync(
                    inputDatabaseUuid,
                    It.Is<ExternalDatabaseBackup>(external => IsSameExternalDatabaseBackup(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldModifyBackupAsync()
        {
            string inputDatabaseUuid = GetRandomString();
            DatabaseBackup inputBackup = CreateRandomDatabaseBackup();
            ExternalDatabaseBackup inputExternal = ConvertToExternalDatabaseBackup(inputBackup);
            ExternalDatabaseBackup returnedExternalBackup = CreateRandomExternalDatabaseBackup();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PatchDatabaseBackupAsync(
                    inputDatabaseUuid,
                    inputBackup.Uuid,
                    It.Is<ExternalDatabaseBackup>(external => IsSameExternalDatabaseBackup(external, inputExternal)),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(returnedExternalBackup);

            DatabaseBackup actualBackup = await this.databaseService.ModifyBackupAsync(inputDatabaseUuid, inputBackup);

            actualBackup.Should().BeEquivalentTo(ConvertToDatabaseBackup(returnedExternalBackup));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PatchDatabaseBackupAsync(
                    inputDatabaseUuid,
                    inputBackup.Uuid,
                    It.Is<ExternalDatabaseBackup>(external => IsSameExternalDatabaseBackup(external, inputExternal)),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveBackupAsync()
        {
            string inputDatabaseUuid = GetRandomString();
            string inputBackupUuid = GetRandomString();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.DeleteDatabaseBackupAsync(
                    inputDatabaseUuid, inputBackupUuid, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.databaseService.RemoveBackupAsync(inputDatabaseUuid, inputBackupUuid);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.DeleteDatabaseBackupAsync(inputDatabaseUuid, inputBackupUuid, It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRetrieveAllBackupExecutionsAsync()
        {
            string inputDatabaseUuid = GetRandomString();
            string inputBackupUuid = GetRandomString();

            List<ExternalBackupExecution> randomExecutions =
                Enumerable.Range(0, 3).Select(_ => CreateRandomExternalBackupExecution()).ToList();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.GetDatabaseBackupExecutionsAsync(
                    inputDatabaseUuid, inputBackupUuid, It.IsAny<CancellationToken>()))
                .ReturnsAsync(randomExecutions);

            IEnumerable<BackupExecution> actualExecutions =
                await this.databaseService.RetrieveAllBackupExecutionsAsync(inputDatabaseUuid, inputBackupUuid);

            actualExecutions.Should().BeEquivalentTo(randomExecutions.Select(ConvertToBackupExecution));

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.GetDatabaseBackupExecutionsAsync(inputDatabaseUuid, inputBackupUuid, It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveBackupExecutionAsync()
        {
            string inputDatabaseUuid = GetRandomString();
            string inputBackupUuid = GetRandomString();
            string inputExecutionUuid = GetRandomString();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.DeleteDatabaseBackupExecutionAsync(
                    inputDatabaseUuid, inputBackupUuid, inputExecutionUuid, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.databaseService.RemoveBackupExecutionAsync(
                inputDatabaseUuid, inputBackupUuid, inputExecutionUuid);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.DeleteDatabaseBackupExecutionAsync(
                    inputDatabaseUuid, inputBackupUuid, inputExecutionUuid, It.IsAny<CancellationToken>()),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStartDatabaseAsync()
        {
            string inputDatabaseUuid = GetRandomString();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostDatabaseStartAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.databaseService.StartDatabaseAsync(inputDatabaseUuid);

            this.coolifyApiBrokerMock.Verify(
                broker => broker.PostDatabaseStartAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldStopDatabaseAsync()
        {
            string inputDatabaseUuid = GetRandomString();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostDatabaseStopAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.databaseService.StopDatabaseAsync(inputDatabaseUuid);

            this.coolifyApiBrokerMock.Verify(
                broker => broker.PostDatabaseStopAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRestartDatabaseAsync()
        {
            string inputDatabaseUuid = GetRandomString();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostDatabaseRestartAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.databaseService.RestartDatabaseAsync(inputDatabaseUuid);

            this.coolifyApiBrokerMock.Verify(
                broker => broker.PostDatabaseRestartAsync(inputDatabaseUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
