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
using Coolify.Net.Models.Externals.Servers;
using Coolify.Net.Models.Foundations.Servers;
using Coolify.Net.Models.Foundations.Servers.Exceptions;
using Coolify.Net.Services.Foundations.Servers;
using Moq;
using Xeptions;
using Xunit;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Servers
{
    public partial class ServerServiceTests
    {
        private readonly Mock<ICoolifyApiBroker> coolifyApiBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly IServerService serverService;

        public ServerServiceTests()
        {
            this.coolifyApiBrokerMock = new Mock<ICoolifyApiBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.serverService = new ServerService(
                coolifyApiBroker: this.coolifyApiBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() => Guid.NewGuid().ToString();

        private static int GetRandomNumber() => new Random().Next(1, 9999);

        private static ExternalServer CreateRandomExternalServer() =>
            new ExternalServer
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                Ip = GetRandomString(),
                User = GetRandomString(),
                Port = new Random().Next(1, 9999),
                PrivateKeyUuid = GetRandomString(),
                ProxyType = GetRandomString(),
                IsBuildServer = true,
                InstantValidate = true,
                IsReachable = true,
                IsUsable = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                Settings = CreateRandomExternalServerSetting()
            };

        private static ExternalServerSetting CreateRandomExternalServerSetting() =>
            new ExternalServerSetting
            {
                IsBuildServer = true,
                IsSwarmManager = true,
                IsSwarmWorker = true,
                SentinelEnabled = true,
                SentinelToken = GetRandomString(),
                IsReachable = true,
                IsUsable = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static ServerRegistry CreateRandomServerRegistry() =>
            new ServerRegistry
            {
                Registry = GetRandomString(),
                Username = GetRandomString(),
                Password = GetRandomString()
            };

        private static Server CreateRandomServer() =>
            ConvertToServer(CreateRandomExternalServer());

        private static ExternalServerRegistry CreateRandomExternalServerRegistry() =>
            new ExternalServerRegistry
            {
                Registry = GetRandomString(),
                Username = GetRandomString(),
                Password = GetRandomString(),
                LoggedIn = true,
                Source = GetRandomString()
            };

        private static Server ConvertToServer(ExternalServer externalServer) =>
            new Server
            {
                Uuid = externalServer.Uuid,
                Name = externalServer.Name,
                Description = externalServer.Description,
                Ip = externalServer.Ip,
                User = externalServer.User,
                Port = externalServer.Port,
                PrivateKeyUuid = externalServer.PrivateKeyUuid,
                ProxyType = externalServer.ProxyType ?? externalServer.Proxy?.Type,
                IsReachable = externalServer.IsReachable ?? externalServer.Settings?.IsReachable,
                IsUsable = externalServer.IsUsable ?? externalServer.Settings?.IsUsable,
                CreatedAt = externalServer.CreatedAt,
                UpdatedAt = externalServer.UpdatedAt,

                Settings = externalServer.Settings is null
                    ? null
                    : ConvertToServerSetting(externalServer.Settings)
            };

        private static ExternalServer ConvertToExternalServer(Server server) =>
            new ExternalServer
            {
                Uuid = server.Uuid,
                Name = server.Name,
                Description = server.Description,
                Ip = server.Ip,
                User = server.User,
                Port = server.Port,
                PrivateKeyUuid = server.PrivateKeyUuid,
                ProxyType = server.ProxyType,
                IsBuildServer = server.IsBuildServer,
                InstantValidate = server.InstantValidate
            };

        private static ServerSetting ConvertToServerSetting(ExternalServerSetting externalServerSetting) =>
            new ServerSetting
            {
                IsBuildServer = externalServerSetting.IsBuildServer,
                IsSwarmManager = externalServerSetting.IsSwarmManager,
                IsSwarmWorker = externalServerSetting.IsSwarmWorker,
                SentinelEnabled = externalServerSetting.SentinelEnabled,
                SentinelToken = externalServerSetting.SentinelToken,
                IsReachable = externalServerSetting.IsReachable,
                IsUsable = externalServerSetting.IsUsable,
                CreatedAt = externalServerSetting.CreatedAt,
                UpdatedAt = externalServerSetting.UpdatedAt
            };

        private static ServerRegistry ConvertToServerRegistry(ExternalServerRegistry externalServerRegistry) =>
            new ServerRegistry
            {
                Registry = externalServerRegistry.Registry,
                Username = externalServerRegistry.Username,
                LoggedIn = externalServerRegistry.LoggedIn,
                Source = externalServerRegistry.Source
            };

        private static ExternalServerRegistry ConvertToExternalServerRegistry(ServerRegistry registry) =>
            new ExternalServerRegistry
            {
                Registry = registry.Registry,
                Username = registry.Username,
                Password = registry.Password
            };

        private static bool IsSameExternalServer(ExternalServer actual, ExternalServer expected) =>
            actual.Uuid == expected.Uuid
            && JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static bool IsSameExternalServerRegistry(ExternalServerRegistry actual, ExternalServerRegistry expected) =>
            JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static HttpRequestException CreateHttpRequestException(HttpStatusCode statusCode) =>
            new HttpRequestException(
                message: "HTTP error occurred.",
                inner: null,
                statusCode: statusCode);

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static ServerDependencyValidationException CreateInvalidServerDependencyValidationException(
            HttpRequestException httpRequestException)
        {
            var invalidServerException = new InvalidServerException(
                message: "Invalid server.",
                innerException: httpRequestException);

            return new ServerDependencyValidationException(
                message: "Server dependency validation error occurred, fix the errors and try again.",
                innerException: invalidServerException);
        }

        private static ServerDependencyValidationException CreateAlreadyExistsServerDependencyValidationException(
            HttpRequestException httpRequestException)
        {
            var alreadyExistsServerException = new AlreadyExistsServerException(
                message: "Server already exists.",
                innerException: httpRequestException);

            return new ServerDependencyValidationException(
                message: "Server dependency validation error occurred, fix the errors and try again.",
                innerException: alreadyExistsServerException);
        }

        private static ServerDependencyException CreateFailedServerDependencyException(
            HttpRequestException httpRequestException)
        {
            var failedServerDependencyException = new FailedServerDependencyException(
                message: "Failed server dependency error occurred.",
                innerException: httpRequestException);

            return new ServerDependencyException(
                message: "Server dependency error occurred, contact support.",
                innerException: failedServerDependencyException);
        }

        private static ServerServiceException CreateFailedServerServiceException(Exception exception)
        {
            var failedServerServiceException = new FailedServerServiceException(
                message: "Failed server service error occurred.",
                innerException: exception);

            return new ServerServiceException(
                message: "Server service error occurred, contact support.",
                innerException: failedServerServiceException);
        }
    }
}
