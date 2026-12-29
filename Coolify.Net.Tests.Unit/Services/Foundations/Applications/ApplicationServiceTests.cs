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
using Coolify.Net.Models.Externals.Applications;
using Coolify.Net.Models.Externals.EnvironmentVariables;
using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.Applications.Enums;
using Coolify.Net.Models.Foundations.Applications.Exceptions;
using Coolify.Net.Models.Foundations.EnvironmentVariables;
using Coolify.Net.Services.Foundations.Applications;
using Moq;
using Xeptions;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Applications
{
    public partial class ApplicationServiceTests
    {
        private readonly Mock<ICoolifyApiBroker> coolifyApiBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IApplicationService applicationService;

        public ApplicationServiceTests()
        {
            this.coolifyApiBrokerMock = new Mock<ICoolifyApiBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.applicationService = new ApplicationService(
                coolifyApiBroker: this.coolifyApiBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() => Guid.NewGuid().ToString();

        private static ExternalApplication CreateRandomExternalApplication() =>
            new ExternalApplication
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                Domains = GetRandomString(),
                Redirect = GetRandomString(),
                GitRepository = GetRandomString(),
                GitBranch = GetRandomString(),
                GitCommitSha = GetRandomString(),
                GithubAppUuid = GetRandomString(),
                PrivateKeyUuid = GetRandomString(),
                BuildPack = GetRandomString(),
                InstallCommand = GetRandomString(),
                BuildCommand = GetRandomString(),
                StartCommand = GetRandomString(),
                BaseDirectory = GetRandomString(),
                PublishDirectory = GetRandomString(),
                WatchPaths = GetRandomString(),
                Dockerfile = GetRandomString(),
                DockerfileLocation = GetRandomString(),
                DockerfileTargetBuild = GetRandomString(),
                DockerComposeLocation = GetRandomString(),
                DockerComposeRaw = GetRandomString(),
                DockerRegistryImageName = GetRandomString(),
                DockerRegistryImageTag = GetRandomString(),
                PortsExposes = GetRandomString(),
                PortsMappings = GetRandomString(),
                CustomNetworkAliases = GetRandomString(),
                CustomLabels = GetRandomString(),
                CustomDockerRunOptions = GetRandomString(),
                PreDeploymentCommand = GetRandomString(),
                PreDeploymentCommandContainer = GetRandomString(),
                PostDeploymentCommand = GetRandomString(),
                PostDeploymentCommandContainer = GetRandomString(),
                HealthCheckEnabled = true,
                HealthCheckType = GetRandomString(),
                HealthCheckCommand = GetRandomString(),
                HealthCheckPath = GetRandomString(),
                HealthCheckPort = new Random().Next(1, 9999),
                HealthCheckHost = GetRandomString(),
                HealthCheckMethod = GetRandomString(),
                HealthCheckReturnCode = new Random().Next(1, 9999),
                HealthCheckScheme = GetRandomString(),
                HealthCheckResponseText = GetRandomString(),
                HealthCheckInterval = new Random().Next(1, 9999),
                HealthCheckTimeout = new Random().Next(1, 9999),
                HealthCheckRetries = new Random().Next(1, 9999),
                HealthCheckStartPeriod = new Random().Next(1, 9999),
                LimitsMemory = GetRandomString(),
                LimitsMemorySwap = GetRandomString(),
                LimitsMemorySwappiness = new Random().Next(1, 9999),
                LimitsMemoryReservation = GetRandomString(),
                LimitsCpus = GetRandomString(),
                LimitsCpuset = GetRandomString(),
                LimitsCpuShares = new Random().Next(1, 9999),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                Status = GetRandomString(),
                InstantDeploy = true,
                IsAutoDeployEnabled = true,
                IsForceHttpsEnabled = true,
                IsStatic = true,
                IsSpa = true,
                ConnectToDockerNetwork = true,
                ForceDomainOverride = true,
                AutogenerateDomain = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static Application CreateRandomApplication() =>
            ConvertToApplication(CreateRandomExternalApplication());

        private static ExternalEnvironmentVariable CreateRandomExternalEnvironmentVariable() =>
            new ExternalEnvironmentVariable
            {
                Uuid = GetRandomString(),
                Key = GetRandomString(),
                Value = GetRandomString(),
                Comment = GetRandomString(),
                IsPreview = true,
                IsBuildTime = true,
                IsRuntime = true,
                IsLiteral = true,
                IsMultiline = true,
                IsShownOnce = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static EnvironmentVariable CreateRandomEnvironmentVariable() =>
            ConvertToEnvironmentVariable(CreateRandomExternalEnvironmentVariable());

        private static ExternalApplicationStorage CreateRandomExternalApplicationStorage() =>
            new ExternalApplicationStorage
            {
                Uuid = GetRandomString(),
                StorageType = GetRandomString(),
                Name = GetRandomString(),
                MountPath = GetRandomString(),
                HostPath = GetRandomString(),
                Content = GetRandomString(),
                IsDirectory = true,
                FsPath = GetRandomString(),
                IsHostFile = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static ApplicationStorage CreateRandomApplicationStorage() =>
            ConvertToApplicationStorage(CreateRandomExternalApplicationStorage(), storageType: null);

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
                BuildPack = application.BuildPack is "dockerimage" ? null : application.BuildPack,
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

        private static bool IsSameExternalApplication(ExternalApplication actual, ExternalApplication expected) =>
            actual.Uuid == expected.Uuid
            && JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static bool IsSameExternalEnvironmentVariable(ExternalEnvironmentVariable actual, ExternalEnvironmentVariable expected) =>
            JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static bool IsSameExternalApplicationStorage(ExternalApplicationStorage actual, ExternalApplicationStorage expected) =>
            actual.Uuid == expected.Uuid
            && JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static HttpRequestException CreateHttpRequestException(HttpStatusCode statusCode) =>
            new HttpRequestException(
                message: "HTTP error occurred.",
                inner: null,
                statusCode: statusCode);

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static ApplicationDependencyValidationException CreateInvalidApplicationDependencyValidationException(
            HttpRequestException httpRequestException)
        {
            var invalidApplicationException = new InvalidApplicationException(
                message: "Invalid application.",
                innerException: httpRequestException);

            return new ApplicationDependencyValidationException(
                message: "Application dependency validation error occurred, fix the errors and try again.",
                innerException: invalidApplicationException);
        }

        private static ApplicationDependencyValidationException CreateAlreadyExistsApplicationDependencyValidationException(
            HttpRequestException httpRequestException)
        {
            var alreadyExistsApplicationException = new AlreadyExistsApplicationException(
                message: "Application already exists.",
                innerException: httpRequestException);

            return new ApplicationDependencyValidationException(
                message: "Application dependency validation error occurred, fix the errors and try again.",
                innerException: alreadyExistsApplicationException);
        }

        private static ApplicationDependencyException CreateFailedApplicationDependencyException(
            HttpRequestException httpRequestException)
        {
            var failedApplicationDependencyException = new FailedApplicationDependencyException(
                message: "Failed application dependency error occurred.",
                innerException: httpRequestException);

            return new ApplicationDependencyException(
                message: "Application dependency error occurred, contact support.",
                innerException: failedApplicationDependencyException);
        }

        private static ApplicationServiceException CreateFailedApplicationServiceException(Exception exception)
        {
            var failedApplicationServiceException = new FailedApplicationServiceException(
                message: "Failed application service error occurred.",
                innerException: exception);

            return new ApplicationServiceException(
                message: "Application service error occurred, contact support.",
                innerException: failedApplicationServiceException);
        }
    }
}
