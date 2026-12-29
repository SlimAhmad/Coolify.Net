// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text;
using Coolify.Net.Brokers.CoolifyApis;
using Coolify.Net.Brokers.Loggings;
using Coolify.Net.Models.Externals.Applications;
using Coolify.Net.Models.Externals.EnvironmentVariables;
using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.Applications.Enums;
using Coolify.Net.Models.Foundations.EnvironmentVariables;

namespace Coolify.Net.Services.Foundations.Applications
{
    public partial class ApplicationService : IApplicationService
    {
        // Coolify reports this build pack for an image application, but refuses it in an update.
        private const string DockerImageBuildPack = "dockerimage";

        private readonly ICoolifyApiBroker coolifyApiBroker;
        private readonly ILoggingBroker loggingBroker;

        public ApplicationService(
            ICoolifyApiBroker coolifyApiBroker,
            ILoggingBroker loggingBroker)
        {
            this.coolifyApiBroker = coolifyApiBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<IEnumerable<Application>> RetrieveAllApplicationsAsync(
            CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    IEnumerable<ExternalApplication> externalApplications =
                        await this.coolifyApiBroker.GetAllApplicationsAsync(cancellationToken);

                    return externalApplications.Select(ConvertToApplication);
                });

        public ValueTask<Application> RetrieveApplicationByUuidAsync(
            string applicationUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);

                    ExternalApplication externalApplication =
                        await this.coolifyApiBroker.GetApplicationByUuidAsync(applicationUuid, cancellationToken);

                    return ConvertToApplication(externalApplication);
                });

        public ValueTask<Application> AddPublicApplicationAsync(
            Application application, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplication(application);

                    ExternalApplication externalApplication = ConvertToExternalApplication(application);

                    ExternalApplication returnedExternalApplication =
                        await this.coolifyApiBroker.PostPublicApplicationAsync(externalApplication, cancellationToken);

                    return ConvertToApplication(returnedExternalApplication);
                });

        public ValueTask<Application> AddPrivateGithubAppApplicationAsync(
            Application application, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplication(application);

                    ExternalApplication externalApplication = ConvertToExternalApplication(application);

                    ExternalApplication returnedExternalApplication =
                        await this.coolifyApiBroker.PostPrivateGithubAppApplicationAsync(
                            externalApplication, cancellationToken);

                    return ConvertToApplication(returnedExternalApplication);
                });

        public ValueTask<Application> AddPrivateDeployKeyApplicationAsync(
            Application application, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplication(application);

                    ExternalApplication externalApplication = ConvertToExternalApplication(application);

                    ExternalApplication returnedExternalApplication =
                        await this.coolifyApiBroker.PostPrivateDeployKeyApplicationAsync(
                            externalApplication, cancellationToken);

                    return ConvertToApplication(returnedExternalApplication);
                });

        public ValueTask<Application> AddDockerfileApplicationAsync(
            Application application, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplication(application);

                    ExternalApplication externalApplication = ConvertToExternalApplication(application);

                    ExternalApplication returnedExternalApplication =
                        await this.coolifyApiBroker.PostDockerfileApplicationAsync(
                            externalApplication, cancellationToken);

                    return ConvertToApplication(returnedExternalApplication);
                });

        public ValueTask<Application> AddDockerImageApplicationAsync(
            Application application, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplication(application);

                    ExternalApplication externalApplication = ConvertToExternalApplication(application);

                    ExternalApplication returnedExternalApplication =
                        await this.coolifyApiBroker.PostDockerImageApplicationAsync(
                            externalApplication, cancellationToken);

                    return ConvertToApplication(returnedExternalApplication);
                });

        public ValueTask<Application> ModifyApplicationAsync(
            Application application, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationOnModify(application);

                    ExternalApplication externalApplication = ConvertToExternalApplicationOnModify(application);

                    ExternalApplication returnedExternalApplication =
                        await this.coolifyApiBroker.PatchApplicationAsync(externalApplication, cancellationToken);

                    return ConvertToApplication(returnedExternalApplication);
                });

        public ValueTask RemoveApplicationAsync(
            string applicationUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    await this.coolifyApiBroker.DeleteApplicationAsync(applicationUuid, cancellationToken);
                });

        public ValueTask<IEnumerable<EnvironmentVariable>> RetrieveAllApplicationEnvVarsAsync(
            string applicationUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);

                    IEnumerable<ExternalEnvironmentVariable> externalEnvironmentVariables =
                        await this.coolifyApiBroker.GetApplicationEnvVarsAsync(applicationUuid, cancellationToken);

                    return externalEnvironmentVariables.Select(ConvertToEnvironmentVariable);
                });

        public ValueTask<EnvironmentVariable> AddApplicationEnvVarAsync(
            string applicationUuid,
            EnvironmentVariable environmentVariable,
            CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    ValidateEnvironmentVariable(environmentVariable);

                    ExternalEnvironmentVariable externalEnvironmentVariable =
                        ConvertToExternalEnvironmentVariable(environmentVariable);

                    ExternalEnvironmentVariable returnedExternalEnvironmentVariable =
                        await this.coolifyApiBroker.PostApplicationEnvVarAsync(
                            applicationUuid, externalEnvironmentVariable, cancellationToken);

                    return ConvertToEnvironmentVariable(returnedExternalEnvironmentVariable);
                });

        public ValueTask<EnvironmentVariable> ModifyApplicationEnvVarAsync(
            string applicationUuid,
            EnvironmentVariable environmentVariable,
            CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    ValidateEnvironmentVariable(environmentVariable);

                    ExternalEnvironmentVariable externalEnvironmentVariable =
                        ConvertToExternalEnvironmentVariable(environmentVariable);

                    ExternalEnvironmentVariable returnedExternalEnvironmentVariable =
                        await this.coolifyApiBroker.PatchApplicationEnvVarAsync(
                            applicationUuid, externalEnvironmentVariable, cancellationToken);

                    return ConvertToEnvironmentVariable(returnedExternalEnvironmentVariable);
                });

        public ValueTask<IEnumerable<EnvironmentVariable>> ModifyBulkApplicationEnvVarsAsync(
            string applicationUuid,
            IEnumerable<EnvironmentVariable> environmentVariables,
            CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    ValidateEnvironmentVariables(environmentVariables);

                    IEnumerable<ExternalEnvironmentVariable> externalEnvironmentVariables =
                        environmentVariables.Select(ConvertToExternalEnvironmentVariable);

                    IEnumerable<ExternalEnvironmentVariable> returnedExternalEnvironmentVariables =
                        await this.coolifyApiBroker.PatchApplicationEnvVarsBulkAsync(
                            applicationUuid, externalEnvironmentVariables, cancellationToken);

                    return returnedExternalEnvironmentVariables.Select(ConvertToEnvironmentVariable);
                });

        public ValueTask RemoveApplicationEnvVarAsync(
            string applicationUuid, string environmentVariableUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    ValidateEnvironmentVariableUuid(environmentVariableUuid);

                    await this.coolifyApiBroker.DeleteApplicationEnvVarAsync(
                        applicationUuid, environmentVariableUuid, cancellationToken);
                });

        public ValueTask StartApplicationAsync(
            string applicationUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    await this.coolifyApiBroker.PostApplicationStartAsync(applicationUuid, cancellationToken);
                });

        public ValueTask StopApplicationAsync(
            string applicationUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    await this.coolifyApiBroker.PostApplicationStopAsync(applicationUuid, cancellationToken);
                });

        public ValueTask RestartApplicationAsync(
            string applicationUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    await this.coolifyApiBroker.PostApplicationRestartAsync(applicationUuid, cancellationToken);
                });

        public ValueTask<IEnumerable<ApplicationStorage>> RetrieveAllApplicationStoragesAsync(
            string applicationUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);

                    ExternalApplicationStorageCollection externalStorages =
                        await this.coolifyApiBroker.GetApplicationStoragesAsync(applicationUuid, cancellationToken);

                    return ConvertToApplicationStorages(externalStorages);
                });

        public ValueTask<ApplicationStorage> AddApplicationStorageAsync(
            string applicationUuid, ApplicationStorage storage, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    ValidateApplicationStorage(storage);

                    ExternalApplicationStorage externalStorage = ConvertToExternalApplicationStorage(storage);

                    ExternalApplicationStorage returnedExternalStorage =
                        await this.coolifyApiBroker.PostApplicationStorageAsync(
                            applicationUuid, externalStorage, cancellationToken);

                    return ConvertToApplicationStorage(returnedExternalStorage, storage.StorageType);
                });

        public ValueTask<ApplicationStorage> ModifyApplicationStorageAsync(
            string applicationUuid, ApplicationStorage storage, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    ValidateApplicationStorageOnModify(storage);

                    ExternalApplicationStorage externalStorage = ConvertToExternalApplicationStorageOnModify(storage);

                    ExternalApplicationStorage returnedExternalStorage =
                        await this.coolifyApiBroker.PatchApplicationStorageAsync(
                            applicationUuid, externalStorage, cancellationToken);

                    return ConvertToApplicationStorage(returnedExternalStorage, storage.StorageType);
                });

        public ValueTask RemoveApplicationStorageAsync(
            string applicationUuid, string storageUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateApplicationUuid(applicationUuid);
                    ValidateStorageUuid(storageUuid);

                    await this.coolifyApiBroker.DeleteApplicationStorageAsync(
                        applicationUuid, storageUuid, cancellationToken);
                });

        // ---- Conversion helpers ----

        private static Application ConvertToApplication(ExternalApplication externalApplication) =>
            new Application
            {
                Uuid = externalApplication.Uuid,
                Name = externalApplication.Name,
                Description = externalApplication.Description,
                Domains = externalApplication.Domains ?? externalApplication.Fqdn,
                Redirect = externalApplication.Redirect,
                GitRepository = externalApplication.GitRepository,
                GitBranch = externalApplication.GitBranch,
                GitCommitSha = externalApplication.GitCommitSha,
                GithubAppUuid = externalApplication.GithubAppUuid,
                PrivateKeyUuid = externalApplication.PrivateKeyUuid,
                BuildPack = externalApplication.BuildPack,
                InstallCommand = externalApplication.InstallCommand,
                BuildCommand = externalApplication.BuildCommand,
                StartCommand = externalApplication.StartCommand,
                BaseDirectory = externalApplication.BaseDirectory,
                PublishDirectory = externalApplication.PublishDirectory,
                WatchPaths = externalApplication.WatchPaths,
                Dockerfile = externalApplication.Dockerfile,
                DockerfileLocation = externalApplication.DockerfileLocation,
                DockerfileTargetBuild = externalApplication.DockerfileTargetBuild,
                DockerComposeLocation = externalApplication.DockerComposeLocation,
                DockerComposeRaw = externalApplication.DockerComposeRaw,
                DockerRegistryImageName = externalApplication.DockerRegistryImageName,
                DockerRegistryImageTag = externalApplication.DockerRegistryImageTag,
                PortsExposes = externalApplication.PortsExposes,
                PortsMappings = externalApplication.PortsMappings,
                CustomNetworkAliases = externalApplication.CustomNetworkAliases,
                CustomDockerRunOptions = externalApplication.CustomDockerRunOptions,
                PreDeploymentCommand = externalApplication.PreDeploymentCommand,
                PreDeploymentCommandContainer = externalApplication.PreDeploymentCommandContainer,
                PostDeploymentCommand = externalApplication.PostDeploymentCommand,
                PostDeploymentCommandContainer = externalApplication.PostDeploymentCommandContainer,
                HealthCheckEnabled = externalApplication.HealthCheckEnabled,
                HealthCheckType = externalApplication.HealthCheckType,
                HealthCheckCommand = externalApplication.HealthCheckCommand,
                HealthCheckPath = externalApplication.HealthCheckPath,
                HealthCheckPort = externalApplication.HealthCheckPort,
                HealthCheckHost = externalApplication.HealthCheckHost,
                HealthCheckMethod = externalApplication.HealthCheckMethod,
                HealthCheckReturnCode = externalApplication.HealthCheckReturnCode,
                HealthCheckScheme = externalApplication.HealthCheckScheme,
                HealthCheckResponseText = externalApplication.HealthCheckResponseText,
                HealthCheckInterval = externalApplication.HealthCheckInterval,
                HealthCheckTimeout = externalApplication.HealthCheckTimeout,
                HealthCheckRetries = externalApplication.HealthCheckRetries,
                HealthCheckStartPeriod = externalApplication.HealthCheckStartPeriod,
                LimitsMemory = externalApplication.LimitsMemory,
                LimitsMemorySwap = externalApplication.LimitsMemorySwap,
                LimitsMemorySwappiness = externalApplication.LimitsMemorySwappiness,
                LimitsMemoryReservation = externalApplication.LimitsMemoryReservation,
                LimitsCpus = externalApplication.LimitsCpus,
                LimitsCpuset = externalApplication.LimitsCpuset,
                LimitsCpuShares = externalApplication.LimitsCpuShares,
                ServerUuid = externalApplication.ServerUuid,
                ProjectUuid = externalApplication.ProjectUuid,
                EnvironmentUuid = externalApplication.EnvironmentUuid,
                EnvironmentName = externalApplication.EnvironmentName,
                DestinationUuid = externalApplication.DestinationUuid,
                Status = externalApplication.Status,
                AutoDeployEnabled = externalApplication.IsAutoDeployEnabled ?? externalApplication.Settings?.IsAutoDeployEnabled,
                IsForceHttpsEnabled = externalApplication.IsForceHttpsEnabled ?? externalApplication.Settings?.IsForceHttpsEnabled,
                IsStatic = externalApplication.IsStatic ?? externalApplication.Settings?.IsStatic,
                IsSpa = externalApplication.IsSpa ?? externalApplication.Settings?.IsSpa,
                ConnectToDockerNetwork = externalApplication.ConnectToDockerNetwork ?? externalApplication.Settings?.ConnectToDockerNetwork,
                CreatedAt = externalApplication.CreatedAt,
                UpdatedAt = externalApplication.UpdatedAt
            };

        private static ExternalApplication ConvertToExternalApplication(Application application) =>
            new ExternalApplication
            {
                Uuid = application.Uuid,
                Name = application.Name,
                Description = application.Description,
                Domains = application.Domains,
                Redirect = application.Redirect,
                GitRepository = application.GitRepository,
                GitBranch = application.GitBranch,
                GitCommitSha = application.GitCommitSha,
                GithubAppUuid = application.GithubAppUuid,
                PrivateKeyUuid = application.PrivateKeyUuid,
                BuildPack = application.BuildPack,
                InstallCommand = application.InstallCommand,
                BuildCommand = application.BuildCommand,
                StartCommand = application.StartCommand,
                BaseDirectory = application.BaseDirectory,
                PublishDirectory = application.PublishDirectory,
                WatchPaths = application.WatchPaths,
                Dockerfile = ConvertToBase64(application.Dockerfile),
                DockerfileLocation = application.DockerfileLocation,
                DockerfileTargetBuild = application.DockerfileTargetBuild,
                DockerComposeLocation = application.DockerComposeLocation,
                DockerComposeRaw = ConvertToBase64(application.DockerComposeRaw),
                DockerRegistryImageName = application.DockerRegistryImageName,
                DockerRegistryImageTag = application.DockerRegistryImageTag,
                PortsExposes = application.PortsExposes,
                PortsMappings = application.PortsMappings,
                CustomNetworkAliases = application.CustomNetworkAliases,
                CustomLabels = ConvertToBase64(application.CustomLabels),
                CustomDockerRunOptions = application.CustomDockerRunOptions,
                PreDeploymentCommand = application.PreDeploymentCommand,
                PreDeploymentCommandContainer = application.PreDeploymentCommandContainer,
                PostDeploymentCommand = application.PostDeploymentCommand,
                PostDeploymentCommandContainer = application.PostDeploymentCommandContainer,
                HealthCheckEnabled = application.HealthCheckEnabled,
                HealthCheckType = application.HealthCheckType,
                HealthCheckCommand = application.HealthCheckCommand,
                HealthCheckPath = application.HealthCheckPath,
                HealthCheckPort = application.HealthCheckPort,
                HealthCheckHost = application.HealthCheckHost,
                HealthCheckMethod = application.HealthCheckMethod,
                HealthCheckReturnCode = application.HealthCheckReturnCode,
                HealthCheckScheme = application.HealthCheckScheme,
                HealthCheckResponseText = application.HealthCheckResponseText,
                HealthCheckInterval = application.HealthCheckInterval,
                HealthCheckTimeout = application.HealthCheckTimeout,
                HealthCheckRetries = application.HealthCheckRetries,
                HealthCheckStartPeriod = application.HealthCheckStartPeriod,
                LimitsMemory = application.LimitsMemory,
                LimitsMemorySwap = application.LimitsMemorySwap,
                LimitsMemorySwappiness = application.LimitsMemorySwappiness,
                LimitsMemoryReservation = application.LimitsMemoryReservation,
                LimitsCpus = application.LimitsCpus,
                LimitsCpuset = application.LimitsCpuset,
                LimitsCpuShares = application.LimitsCpuShares,
                ServerUuid = application.ServerUuid,
                ProjectUuid = application.ProjectUuid,
                EnvironmentUuid = application.EnvironmentUuid,
                EnvironmentName = application.EnvironmentName,
                DestinationUuid = application.DestinationUuid,
                InstantDeploy = application.InstantDeploy,
                IsAutoDeployEnabled = application.AutoDeployEnabled,
                IsForceHttpsEnabled = application.IsForceHttpsEnabled,
                IsStatic = application.IsStatic,
                IsSpa = application.IsSpa,
                ConnectToDockerNetwork = application.ConnectToDockerNetwork,
                ForceDomainOverride = application.ForceDomainOverride,
                AutogenerateDomain = application.AutogenerateDomain
            };

        private static ExternalApplication ConvertToExternalApplicationOnModify(Application application) =>
            new ExternalApplication
            {
                Uuid = application.Uuid,
                Name = application.Name,
                Description = application.Description,
                Domains = application.Domains,
                Redirect = application.Redirect,
                GitRepository = application.GitRepository,
                GitBranch = application.GitBranch,
                GitCommitSha = application.GitCommitSha,
                GithubAppUuid = application.GithubAppUuid,
                BuildPack = application.BuildPack is DockerImageBuildPack ? null : application.BuildPack,
                InstallCommand = application.InstallCommand,
                BuildCommand = application.BuildCommand,
                StartCommand = application.StartCommand,
                BaseDirectory = application.BaseDirectory,
                PublishDirectory = application.PublishDirectory,
                WatchPaths = application.WatchPaths,
                Dockerfile = ConvertToBase64(application.Dockerfile),
                DockerfileLocation = application.DockerfileLocation,
                DockerfileTargetBuild = application.DockerfileTargetBuild,
                DockerComposeLocation = application.DockerComposeLocation,
                DockerRegistryImageName = application.DockerRegistryImageName,
                DockerRegistryImageTag = application.DockerRegistryImageTag,
                PortsExposes = application.PortsExposes,
                PortsMappings = application.PortsMappings,
                CustomNetworkAliases = application.CustomNetworkAliases,
                CustomLabels = ConvertToBase64(application.CustomLabels),
                CustomDockerRunOptions = application.CustomDockerRunOptions,
                PreDeploymentCommand = application.PreDeploymentCommand,
                PreDeploymentCommandContainer = application.PreDeploymentCommandContainer,
                PostDeploymentCommand = application.PostDeploymentCommand,
                PostDeploymentCommandContainer = application.PostDeploymentCommandContainer,
                HealthCheckEnabled = application.HealthCheckEnabled,
                HealthCheckType = application.HealthCheckType,
                HealthCheckCommand = application.HealthCheckCommand,
                HealthCheckPath = application.HealthCheckPath,
                HealthCheckPort = application.HealthCheckPort,
                HealthCheckHost = application.HealthCheckHost,
                HealthCheckMethod = application.HealthCheckMethod,
                HealthCheckReturnCode = application.HealthCheckReturnCode,
                HealthCheckScheme = application.HealthCheckScheme,
                HealthCheckResponseText = application.HealthCheckResponseText,
                HealthCheckInterval = application.HealthCheckInterval,
                HealthCheckTimeout = application.HealthCheckTimeout,
                HealthCheckRetries = application.HealthCheckRetries,
                HealthCheckStartPeriod = application.HealthCheckStartPeriod,
                LimitsMemory = application.LimitsMemory,
                LimitsMemorySwap = application.LimitsMemorySwap,
                LimitsMemorySwappiness = application.LimitsMemorySwappiness,
                LimitsMemoryReservation = application.LimitsMemoryReservation,
                LimitsCpus = application.LimitsCpus,
                LimitsCpuset = application.LimitsCpuset,
                LimitsCpuShares = application.LimitsCpuShares,
                InstantDeploy = application.InstantDeploy,
                IsAutoDeployEnabled = application.AutoDeployEnabled,
                IsForceHttpsEnabled = application.IsForceHttpsEnabled,
                IsStatic = application.IsStatic,
                IsSpa = application.IsSpa,
                ConnectToDockerNetwork = application.ConnectToDockerNetwork,
                ForceDomainOverride = application.ForceDomainOverride
            };

        private static EnvironmentVariable ConvertToEnvironmentVariable(
            ExternalEnvironmentVariable externalEnvironmentVariable) =>
                new EnvironmentVariable
                {
                    Uuid = externalEnvironmentVariable.Uuid,
                    Key = externalEnvironmentVariable.Key,
                    Value = externalEnvironmentVariable.Value,
                    Comment = externalEnvironmentVariable.Comment,
                    IsPreview = externalEnvironmentVariable.IsPreview,
                    IsBuildTime = externalEnvironmentVariable.IsBuildTime,
                    IsRuntime = externalEnvironmentVariable.IsRuntime,
                    IsLiteral = externalEnvironmentVariable.IsLiteral,
                    IsMultiline = externalEnvironmentVariable.IsMultiline,
                    IsShownOnce = externalEnvironmentVariable.IsShownOnce,
                    CreatedAt = externalEnvironmentVariable.CreatedAt,
                    UpdatedAt = externalEnvironmentVariable.UpdatedAt
                };

        private static ExternalEnvironmentVariable ConvertToExternalEnvironmentVariable(EnvironmentVariable environmentVariable) =>
                new ExternalEnvironmentVariable
                {
                    Uuid = environmentVariable.Uuid,
                    Key = environmentVariable.Key,
                    Value = environmentVariable.Value,
                    Comment = environmentVariable.Comment,
                    IsPreview = environmentVariable.IsPreview,
                    IsBuildTime = environmentVariable.IsBuildTime,
                    IsRuntime = environmentVariable.IsRuntime,
                    IsLiteral = environmentVariable.IsLiteral,
                    IsMultiline = environmentVariable.IsMultiline,
                    IsShownOnce = environmentVariable.IsShownOnce
                };

        private static IEnumerable<ApplicationStorage> ConvertToApplicationStorages(
            ExternalApplicationStorageCollection externalStorages)
        {
            IEnumerable<ApplicationStorage> persistentStorages =
                (externalStorages.PersistentStorages ?? []).Select(externalStorage =>
                    ConvertToApplicationStorage(externalStorage, storageType: StorageTypes.Persistent));

            IEnumerable<ApplicationStorage> fileStorages =
                (externalStorages.FileStorages ?? []).Select(externalStorage =>
                    ConvertToApplicationStorage(externalStorage, storageType: StorageTypes.File));

            return persistentStorages.Concat(fileStorages);
        }

        private static ApplicationStorage ConvertToApplicationStorage(
            ExternalApplicationStorage externalStorage, string storageType) =>
                new ApplicationStorage
                {
                    Uuid = externalStorage.Uuid,
                    StorageType = externalStorage.StorageType ?? storageType,
                    Name = externalStorage.Name,
                    MountPath = externalStorage.MountPath,
                    HostPath = externalStorage.HostPath,
                    Content = externalStorage.Content,
                    IsDirectory = externalStorage.IsDirectory,
                    FsPath = externalStorage.FsPath,
                    IsHostFile = externalStorage.IsHostFile,
                    CreatedAt = externalStorage.CreatedAt,
                    UpdatedAt = externalStorage.UpdatedAt
                };

        private static ExternalApplicationStorage ConvertToExternalApplicationStorage(ApplicationStorage storage) =>
            new ExternalApplicationStorage
            {
                StorageType = storage.StorageType,
                Name = storage.Name,
                MountPath = storage.MountPath,
                Content = storage.Content,
                IsDirectory = storage.IsDirectory,
                FsPath = storage.FsPath,
                IsHostFile = storage.IsHostFile
            };

        private static ExternalApplicationStorage ConvertToExternalApplicationStorageOnModify(
            ApplicationStorage storage) =>
                new ExternalApplicationStorage
                {
                    Uuid = storage.Uuid,
                    StorageType = storage.StorageType,
                    Name = storage.Name,
                    MountPath = storage.MountPath,
                    Content = storage.Content
                };

        private static string ConvertToBase64(string text) =>
            text is null ? null : Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
    }
}
