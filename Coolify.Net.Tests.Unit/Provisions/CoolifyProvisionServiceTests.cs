// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Clients.Applications;
using Coolify.Net.Clients.Coolify.Net;
using Coolify.Net.Clients.CoolifyServices;
using Coolify.Net.Clients.Databases;
using Coolify.Net.Clients.Projects;
using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.CoolifyServices;
using Coolify.Net.Models.Foundations.Databases;
using Coolify.Net.Models.Foundations.Projects;
using Coolify.Net.Provision.Brokers.Loggings;
using Coolify.Net.Provision.Models.Configurations;
using Coolify.Net.Provision.Services.Foundations.CoolifyProvisions;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Provisions
{
    public class CoolifyProvisionServiceTests
    {
        private const string ProjectName = "Shop";
        private const string EnvironmentName = "shop-staging";
        private readonly Mock<IProjectClient> projectClientMock = new(MockBehavior.Strict);
        private readonly Mock<IApplicationClient> applicationClientMock = new(MockBehavior.Strict);
        private readonly Mock<IDatabaseClient> databaseClientMock = new(MockBehavior.Strict);
        private readonly Mock<ICoolifyServiceClient> coolifyServiceClientMock = new(MockBehavior.Strict);
        private readonly Project project = new() { Uuid = "project", Name = ProjectName };
        private readonly ICoolifyProvisionService coolifyProvisionService;

        public CoolifyProvisionServiceTests()
        {
            var coolifyClientMock = new Mock<ICoolifyClient>();
            coolifyClientMock.Setup(client => client.Projects).Returns(this.projectClientMock.Object);
            coolifyClientMock.Setup(client => client.Applications).Returns(this.applicationClientMock.Object);
            coolifyClientMock.Setup(client => client.Databases).Returns(this.databaseClientMock.Object);
            coolifyClientMock.Setup(client => client.CoolifyServices).Returns(this.coolifyServiceClientMock.Object);

            this.coolifyProvisionService = new CoolifyProvisionService(
                coolifyClientMock.Object,
                loggingBroker: new Mock<ILoggingBroker>().Object);
        }

        [Fact]
        public async Task ShouldReuseProjectOnProvisionProjectIfItExistsAsync()
        {
            // given
            SetupProjects(this.project);

            // when
            Project actualProject = await this.coolifyProvisionService.ProvisionProjectAsync(ProjectName);

            // then
            actualProject.Should().BeSameAs(this.project);
        }

        [Fact]
        public async Task ShouldAddProjectOnProvisionProjectIfItDoesNotExistAsync()
        {
            // given
            SetupProjects(new Project { Uuid = "other", Name = "Other" });

            this.projectClientMock
                .Setup(client => client.AddProjectAsync(
                    It.Is<Project>(added => added.Name == ProjectName), It.IsAny<CancellationToken>()))
                .ReturnsAsync(this.project);

            // when
            Project actualProject = await this.coolifyProvisionService.ProvisionProjectAsync(ProjectName);

            // then
            actualProject.Should().BeSameAs(this.project);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldAddEnvironmentOnlyIfItDoesNotExistOnProvisionEnvironmentAsync(bool exists)
        {
            // given
            var environment = new CoolifyEnvironment { Uuid = "environment", Name = EnvironmentName };
            SetupEnvironments(exists ? [environment] : []);

            this.projectClientMock
                .Setup(client => client.AddEnvironmentAsync(
                    "project",
                    It.Is<CoolifyEnvironment>(added => added.Name == EnvironmentName),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(environment);

            SetupEnvironment(EnvironmentName, environment);

            // when
            CoolifyEnvironment actualEnvironment =
                await this.coolifyProvisionService.ProvisionEnvironmentAsync(ProjectName, "Staging", this.project);

            // then
            actualEnvironment.Should().BeSameAs(environment);

            this.projectClientMock.Verify(client =>
                client.AddEnvironmentAsync(
                    It.IsAny<string>(), It.IsAny<CoolifyEnvironment>(), It.IsAny<CancellationToken>()),
                exists ? Times.Never : Times.Once);
        }

        [Theory]
        [InlineData("running:healthy", false)]
        [InlineData("exited", true)]
        public async Task ShouldKeepExistingDatabaseOnProvisionPostgresDatabaseAsync(string status, bool isStarted)
        {
            // given
            var environment = new CoolifyEnvironment { Uuid = "environment", Name = EnvironmentName };

            environment.Databases =
                [new Database { Uuid = "postgres", Name = "shop-postgres-staging", Status = status }];

            this.databaseClientMock
                .Setup(client => client.StartDatabaseAsync("postgres", It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            // when
            Database actualDatabase = await this.coolifyProvisionService.ProvisionPostgresDatabaseAsync(
                ProjectName, "staging", "server", this.project, environment, new PostgresConfiguration());

            // then
            actualDatabase.Uuid.Should().Be("postgres");

            this.databaseClientMock.Verify(client =>
                client.StartDatabaseAsync("postgres", It.IsAny<CancellationToken>()),
                isStarted ? Times.Once : Times.Never);
        }

        [Fact]
        public async Task ShouldAddAndStartDatabaseOnProvisionRedisDatabaseIfItDoesNotExistAsync()
        {
            // given
            var environment = new CoolifyEnvironment { Uuid = "environment", Name = EnvironmentName };

            this.databaseClientMock
                .Setup(client => client.AddRedisDatabaseAsync(
                    It.Is<RedisDatabase>(added =>
                        added.Name == "shop-redis-staging"
                        && added.ProjectUuid == "project"
                        && added.EnvironmentUuid == "environment"
                        && added.ServerUuid == "server"),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new RedisDatabase { Uuid = "redis" });

            this.databaseClientMock
                .Setup(client => client.StartDatabaseAsync("redis", It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            // when
            await this.coolifyProvisionService.ProvisionRedisDatabaseAsync(
                ProjectName, "staging", "server", this.project, environment);

            // then
            this.databaseClientMock.VerifyAll();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldModifyApplicationIfItExistsOnProvisionWebsiteApplicationAsync(bool exists)
        {
            // given
            var environment = new CoolifyEnvironment { Uuid = "environment", Name = EnvironmentName };

            environment.Applications =
                exists ? [new Application { Uuid = "website", Name = "shop-website-staging" }] : [];

            var configuration = new GitApplicationConfiguration { GitBranch = "main", PortsExposes = "3000" };

            this.applicationClientMock
                .Setup(client => client.ModifyApplicationAsync(
                    It.Is<Application>(modified =>
                        modified.Uuid == "website" && modified.PortsExposes == "3000" && modified.InstantDeploy == true),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Application { Uuid = "website" });

            this.applicationClientMock
                .Setup(client => client.AddPublicApplicationAsync(
                    It.Is<Application>(added =>
                        added.Name == "shop-website-staging" && added.EnvironmentUuid == "environment"),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Application { Uuid = "website" });

            // when
            Application actualApplication = await this.coolifyProvisionService.ProvisionWebsiteApplicationAsync(
                ProjectName, "staging", "server", this.project, environment, configuration);

            // then
            actualApplication.Uuid.Should().Be("website");

            this.applicationClientMock.Verify(client =>
                client.ModifyApplicationAsync(It.IsAny<Application>(), It.IsAny<CancellationToken>()),
                exists ? Times.Once : Times.Never);

            this.applicationClientMock.Verify(client =>
                client.AddPublicApplicationAsync(It.IsAny<Application>(), It.IsAny<CancellationToken>()),
                exists ? Times.Never : Times.Once);
        }

        [Fact]
        public async Task ShouldEmptyEnvironmentBeforeRemovingItOnDeprovisionEnvironmentAsync()
        {
            // given
            var removed = new List<string>();

            var environment = new CoolifyEnvironment
            {
                Name = EnvironmentName,
                Applications = [new Application { Uuid = "application" }],
                Databases = [new Database { Uuid = "database" }],
                Services = [new CoolifyService { Uuid = "service" }]
            };

            SetupProjects(this.project);
            SetupEnvironments(environment);
            SetupEnvironment(EnvironmentName, environment);

            this.applicationClientMock
                .Setup(client => client.RemoveApplicationAsync("application", It.IsAny<CancellationToken>()))
                .Callback(() => removed.Add("application")).Returns(ValueTask.CompletedTask);

            this.coolifyServiceClientMock
                .Setup(client => client.RemoveCoolifyServiceAsync("service", It.IsAny<CancellationToken>()))
                .Callback(() => removed.Add("service")).Returns(ValueTask.CompletedTask);

            this.databaseClientMock
                .Setup(client => client.RemoveDatabaseAsync("database", It.IsAny<CancellationToken>()))
                .Callback(() => removed.Add("database")).Returns(ValueTask.CompletedTask);

            this.projectClientMock
                .Setup(client => client.RemoveEnvironmentAsync(
                    "project", EnvironmentName, It.IsAny<CancellationToken>()))
                .Callback(() => removed.Add("environment")).Returns(ValueTask.CompletedTask);

            // when
            await this.coolifyProvisionService.DeprovisionEnvironmentAsync(ProjectName, "staging");

            // then
            removed.Should().Equal("application", "service", "database", "environment");
        }

        [Fact]
        public async Task ShouldDoNothingOnDeprovisionIfProjectDoesNotExistAsync()
        {
            // given
            SetupProjects();

            // when
            await this.coolifyProvisionService.DeprovisionEnvironmentAsync(ProjectName, "staging");
            await this.coolifyProvisionService.DeprovisionProjectAsync(ProjectName);

            // then
            this.projectClientMock.Verify(client =>
                client.RetrieveAllProjectsAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));

            this.projectClientMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task ShouldRemoveProjectOnlyIfItIsEmptyOnDeprovisionProjectAsync(bool isEmpty)
        {
            // given
            var environment = new CoolifyEnvironment { Uuid = "production", Name = "production" };
            environment.Databases = isEmpty ? [] : [new Database { Uuid = "database" }];
            SetupProjects(this.project);
            SetupEnvironments(environment);
            SetupEnvironment("production", environment);

            this.projectClientMock
                .Setup(client => client.RemoveProjectAsync("project", It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            // when
            await this.coolifyProvisionService.DeprovisionProjectAsync(ProjectName);

            // then
            this.projectClientMock.Verify(client =>
                client.RemoveProjectAsync("project", It.IsAny<CancellationToken>()),
                isEmpty ? Times.Once : Times.Never);
        }

        private void SetupProjects(params Project[] projects) =>
            this.projectClientMock
                .Setup(client => client.RetrieveAllProjectsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(projects);

        private void SetupEnvironments(params CoolifyEnvironment[] environments) =>
            this.projectClientMock
                .Setup(client => client.RetrieveAllEnvironmentsAsync("project", It.IsAny<CancellationToken>()))
                .ReturnsAsync(environments);

        private void SetupEnvironment(string environmentNameOrUuid, CoolifyEnvironment environment) =>
            this.projectClientMock
                .Setup(client => client.RetrieveEnvironmentAsync(
                    "project", environmentNameOrUuid, It.IsAny<CancellationToken>()))
                .ReturnsAsync(environment);
    }
}
