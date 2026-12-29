// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Clients.Coolify.Net;
using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.CoolifyServices;
using Coolify.Net.Models.Foundations.Databases;
using Coolify.Net.Models.Foundations.Projects;
using Coolify.Net.Provision.Brokers.Loggings;
using Coolify.Net.Provision.Models.Configurations;

namespace Coolify.Net.Provision.Services.Foundations.CoolifyProvisions
{
    public class CoolifyProvisionService : ICoolifyProvisionService
    {
        private readonly ICoolifyClient coolifyClient;
        private readonly ILoggingBroker loggingBroker;

        public CoolifyProvisionService(
            ICoolifyClient coolifyClient,
            ILoggingBroker loggingBroker)
        {
            this.coolifyClient = coolifyClient;
            this.loggingBroker = loggingBroker;
        }

        public async ValueTask<Project> ProvisionProjectAsync(
            string projectName)
        {
            this.loggingBroker.LogActivity(message: $"Provisioning project {projectName}...");
            Project existingProject = await FindProjectAsync(projectName);

            if (existingProject is not null)
            {
                this.loggingBroker.LogActivity(message: $"Project {projectName} already exists.");

                return existingProject;
            }

            var project = new Project
            {
                Name = projectName,
                Description = $"Provisioned by {nameof(Coolify.Net.Provision)}."
            };

            Project provisionedProject =
                await this.coolifyClient.Projects.AddProjectAsync(project);

            this.loggingBroker.LogActivity(message: $"Project {projectName} provisioned.");

            return provisionedProject;
        }

        public async ValueTask<CoolifyEnvironment> ProvisionEnvironmentAsync(
            string projectName,
            string environment,
            Project project)
        {
            string environmentName = GetEnvironmentName(projectName, environment);
            this.loggingBroker.LogActivity(message: $"Provisioning environment {environmentName}...");
            CoolifyEnvironment existingEnvironment = await FindEnvironmentAsync(project, environmentName);

            if (existingEnvironment is null)
            {
                var coolifyEnvironment = new CoolifyEnvironment();
                coolifyEnvironment.Name = environmentName;
                await this.coolifyClient.Projects.AddEnvironmentAsync(project.Uuid, coolifyEnvironment);
            }

            // Retrieving one environment also lists what it holds, so the next steps can see what already exists.
            CoolifyEnvironment provisionedEnvironment =
                await this.coolifyClient.Projects.RetrieveEnvironmentAsync(project.Uuid, environmentName);

            this.loggingBroker.LogActivity(message: $"Environment {environmentName} provisioned.");

            return provisionedEnvironment;
        }

        public async ValueTask<Database> ProvisionPostgresDatabaseAsync(
            string projectName,
            string environment,
            string serverUuid,
            Project project,
            CoolifyEnvironment coolifyEnvironment,
            PostgresConfiguration postgresConfiguration)
        {
            string databaseName = $"{projectName}-postgres-{environment}".ToLower();
            this.loggingBroker.LogActivity(message: $"Provisioning {databaseName}...");
            Database database = FindDatabase(coolifyEnvironment, databaseName);

            if (database is null)
            {
                var postgresDatabase = new PostgreSqlDatabase
                {
                    Name = databaseName,
                    ServerUuid = serverUuid,
                    ProjectUuid = project.Uuid,
                    EnvironmentUuid = coolifyEnvironment.Uuid,
                    PostgresUser = postgresConfiguration.PostgresUser,
                    PostgresPassword = postgresConfiguration.PostgresPassword,
                    PostgresDb = postgresConfiguration.PostgresDb
                };

                database = await this.coolifyClient.Databases.AddPostgreSqlDatabaseAsync(postgresDatabase);
            }

            await StartDatabaseIfStoppedAsync(database);
            this.loggingBroker.LogActivity(message: $"{databaseName} provisioned and started.");

            return database;
        }

        public async ValueTask<Database> ProvisionRedisDatabaseAsync(
            string projectName,
            string environment,
            string serverUuid,
            Project project,
            CoolifyEnvironment coolifyEnvironment)
        {
            string databaseName = $"{projectName}-redis-{environment}".ToLower();
            this.loggingBroker.LogActivity(message: $"Provisioning {databaseName}...");
            Database database = FindDatabase(coolifyEnvironment, databaseName);

            if (database is null)
            {
                var redisDatabase = new RedisDatabase
                {
                    Name = databaseName,
                    ServerUuid = serverUuid,
                    ProjectUuid = project.Uuid,
                    EnvironmentUuid = coolifyEnvironment.Uuid
                };

                database = await this.coolifyClient.Databases.AddRedisDatabaseAsync(redisDatabase);
            }

            await StartDatabaseIfStoppedAsync(database);
            this.loggingBroker.LogActivity(message: $"{databaseName} provisioned and started.");

            return database;
        }

        public async ValueTask<Application> ProvisionWebsiteApplicationAsync(
            string projectName,
            string environment,
            string serverUuid,
            Project project,
            CoolifyEnvironment coolifyEnvironment,
            GitApplicationConfiguration websiteConfiguration)
        {
            return await ProvisionGitApplicationAsync(
                applicationName: $"{projectName}-website-{environment}".ToLower(),
                serverUuid,
                project,
                coolifyEnvironment,
                websiteConfiguration);
        }

        public async ValueTask<Application> ProvisionWebApiApplicationAsync(
            string projectName,
            string environment,
            string serverUuid,
            Project project,
            CoolifyEnvironment coolifyEnvironment,
            GitApplicationConfiguration webApiConfiguration)
        {
            return await ProvisionGitApplicationAsync(
                applicationName: $"{projectName}-webapi-{environment}".ToLower(),
                serverUuid,
                project,
                coolifyEnvironment,
                webApiConfiguration);
        }

        public async ValueTask DeprovisionEnvironmentAsync(
            string projectName,
            string environment)
        {
            string environmentName = GetEnvironmentName(projectName, environment);
            this.loggingBroker.LogActivity(message: $"Deprovisioning environment {environmentName}...");
            Project project = await FindProjectAsync(projectName);

            CoolifyEnvironment existingEnvironment = project is null
                ? null
                : await FindEnvironmentAsync(project, environmentName);

            if (existingEnvironment is null)
            {
                this.loggingBroker.LogActivity(message: $"Environment {environmentName} does not exist.");

                return;
            }

            // Coolify refuses to delete an environment that still holds resources.
            await RemoveResourcesAsync(project, environmentName);
            await this.coolifyClient.Projects.RemoveEnvironmentAsync(project.Uuid, environmentName);
            this.loggingBroker.LogActivity(message: $"Environment {environmentName} deprovisioned.");
        }

        public async ValueTask DeprovisionProjectAsync(
            string projectName)
        {
            this.loggingBroker.LogActivity(message: $"Deprovisioning project {projectName}...");
            Project project = await FindProjectAsync(projectName);

            if (project is null)
            {
                this.loggingBroker.LogActivity(message: $"Project {projectName} does not exist.");

                return;
            }

            if (await HasResourcesAsync(project))
            {
                this.loggingBroker.LogActivity(
                    message: $"Project {projectName} still holds other resources, so it was kept.");

                return;
            }

            await this.coolifyClient.Projects.RemoveProjectAsync(project.Uuid);
            this.loggingBroker.LogActivity(message: $"Project {projectName} deprovisioned.");
        }

        private async ValueTask<Application> ProvisionGitApplicationAsync(
            string applicationName,
            string serverUuid,
            Project project,
            CoolifyEnvironment coolifyEnvironment,
            GitApplicationConfiguration applicationConfiguration)
        {
            this.loggingBroker.LogActivity(message: $"Provisioning {applicationName}...");

            var application = new Application
            {
                Name = applicationName,
                GitRepository = applicationConfiguration.GitRepository,
                GitBranch = applicationConfiguration.GitBranch,
                BuildPack = applicationConfiguration.BuildPack,
                PortsExposes = applicationConfiguration.PortsExposes,
                ServerUuid = serverUuid,
                ProjectUuid = project.Uuid,
                EnvironmentUuid = coolifyEnvironment.Uuid,
                InstantDeploy = true
            };

            application.Uuid = coolifyEnvironment.Applications?
                .FirstOrDefault(existingApplication => existingApplication.Name == applicationName)?.Uuid;

            Application provisionedApplication = application.Uuid is null
                ? await this.coolifyClient.Applications.AddPublicApplicationAsync(application)
                : await this.coolifyClient.Applications.ModifyApplicationAsync(application);

            this.loggingBroker.LogActivity(message: $"{applicationName} provisioned and deploying.");

            return provisionedApplication;
        }

        private async ValueTask StartDatabaseIfStoppedAsync(Database database)
        {
            bool isRunning = database.Status?.StartsWith("running") is true;

            if (isRunning is false)
            {
                await this.coolifyClient.Databases.StartDatabaseAsync(database.Uuid);
            }
        }

        private async ValueTask RemoveResourcesAsync(Project project, string environmentName)
        {
            CoolifyEnvironment environment =
                await this.coolifyClient.Projects.RetrieveEnvironmentAsync(project.Uuid, environmentName);

            foreach (Application application in environment.Applications ?? [])
            {
                await this.coolifyClient.Applications.RemoveApplicationAsync(application.Uuid);
                this.loggingBroker.LogActivity(message: $"{application.Name} removed.");
            }

            foreach (CoolifyService service in environment.Services ?? [])
            {
                await this.coolifyClient.CoolifyServices.RemoveCoolifyServiceAsync(service.Uuid);
                this.loggingBroker.LogActivity(message: $"{service.Name} removed.");
            }

            foreach (Database database in environment.Databases ?? [])
            {
                await this.coolifyClient.Databases.RemoveDatabaseAsync(database.Uuid);
                this.loggingBroker.LogActivity(message: $"{database.Name} removed.");
            }
        }

        private async ValueTask<bool> HasResourcesAsync(Project project)
        {
            IEnumerable<CoolifyEnvironment> environments =
                await this.coolifyClient.Projects.RetrieveAllEnvironmentsAsync(project.Uuid);

            foreach (CoolifyEnvironment environment in environments)
            {
                CoolifyEnvironment details =
                    await this.coolifyClient.Projects.RetrieveEnvironmentAsync(project.Uuid, environment.Uuid);

                if (details.Applications?.Any() is true
                    || details.Services?.Any() is true
                    || details.Databases?.Any() is true)
                {
                    return true;
                }
            }

            return false;
        }

        private async ValueTask<Project> FindProjectAsync(string projectName)
        {
            IEnumerable<Project> projects = await this.coolifyClient.Projects.RetrieveAllProjectsAsync();

            return projects.FirstOrDefault(project => project.Name == projectName);
        }

        private async ValueTask<CoolifyEnvironment> FindEnvironmentAsync(Project project, string environmentName)
        {
            IEnumerable<CoolifyEnvironment> environments =
                await this.coolifyClient.Projects.RetrieveAllEnvironmentsAsync(project.Uuid);

            return environments.FirstOrDefault(environment => environment.Name == environmentName);
        }

        private static Database FindDatabase(CoolifyEnvironment environment, string databaseName) =>
            environment.Databases?.FirstOrDefault(database => database.Name == databaseName);

        // Coolify stores environment names in lower case.
        private static string GetEnvironmentName(string projectName, string environment) =>
            $"{projectName}-{environment}".ToLower();
    }
}
