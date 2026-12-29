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
using Coolify.Net.Models.Externals.CoolifyServices;
using Coolify.Net.Models.Externals.EnvironmentVariables;
using Coolify.Net.Models.Foundations.CoolifyServices;
using Coolify.Net.Models.Foundations.CoolifyServices.Exceptions;
using Coolify.Net.Models.Foundations.EnvironmentVariables;
using Coolify.Net.Services.Foundations.CoolifyServices;
using Moq;
using Xeptions;

namespace Coolify.Net.Tests.Unit.Services.Foundations.CoolifyServices
{
    public partial class CoolifyServiceServiceTests
    {
        private readonly Mock<ICoolifyApiBroker> coolifyApiBrokerMock;
        private readonly Mock<ILoggingBroker> loggingBrokerMock;
        private readonly ICoolifyServiceService coolifyServiceService;

        public CoolifyServiceServiceTests()
        {
            this.coolifyApiBrokerMock = new Mock<ICoolifyApiBroker>();
            this.loggingBrokerMock = new Mock<ILoggingBroker>();

            this.coolifyServiceService = new CoolifyServiceService(
                coolifyApiBroker: this.coolifyApiBrokerMock.Object,
                loggingBroker: this.loggingBrokerMock.Object);
        }

        private static string GetRandomString() => Guid.NewGuid().ToString();

        private static ExternalCoolifyService CreateRandomExternalCoolifyService() =>
            new ExternalCoolifyService
            {
                Uuid = GetRandomString(),
                Name = GetRandomString(),
                Description = GetRandomString(),
                DockerComposeRaw = GetRandomString(),
                ServiceType = GetRandomString(),
                ServerUuid = GetRandomString(),
                ProjectUuid = GetRandomString(),
                EnvironmentUuid = GetRandomString(),
                EnvironmentName = GetRandomString(),
                DestinationUuid = GetRandomString(),
                InstantDeploy = true,
                ConnectToDockerNetwork = true,
                Status = GetRandomString(),
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static CoolifyService CreateRandomCoolifyService() =>
            ConvertToCoolifyService(CreateRandomExternalCoolifyService());

        private static ExternalEnvironmentVariable CreateRandomExternalEnvironmentVariable() =>
            new ExternalEnvironmentVariable
            {
                Uuid = GetRandomString(),
                Key = GetRandomString(),
                Value = GetRandomString(),
                Comment = GetRandomString(),
                IsLiteral = true,
                IsMultiline = true,
                IsShownOnce = true,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

        private static EnvironmentVariable CreateRandomEnvironmentVariable() =>
            ConvertToEnvironmentVariable(CreateRandomExternalEnvironmentVariable());

        private static CoolifyService ConvertToCoolifyService(ExternalCoolifyService externalCoolifyService) =>
            new CoolifyService
            {
                Uuid = externalCoolifyService.Uuid,
                Name = externalCoolifyService.Name,
                Description = externalCoolifyService.Description,
                DockerComposeRaw = externalCoolifyService.DockerComposeRaw,
                ServiceType = externalCoolifyService.ServiceType,
                ServerUuid = externalCoolifyService.ServerUuid,
                ProjectUuid = externalCoolifyService.ProjectUuid,
                EnvironmentUuid = externalCoolifyService.EnvironmentUuid,
                EnvironmentName = externalCoolifyService.EnvironmentName,
                DestinationUuid = externalCoolifyService.DestinationUuid,
                ConnectToDockerNetwork = externalCoolifyService.ConnectToDockerNetwork,
                Status = externalCoolifyService.Status,
                CreatedAt = externalCoolifyService.CreatedAt,
                UpdatedAt = externalCoolifyService.UpdatedAt
            };

        private static ExternalCoolifyService ConvertToExternalCoolifyService(CoolifyService service) =>
            new ExternalCoolifyService
            {
                Uuid = service.Uuid,
                Name = service.Name,
                Description = service.Description,
                DockerComposeRaw = ConvertToBase64(service.DockerComposeRaw),
                ServiceType = service.ServiceType,
                ServerUuid = service.ServerUuid,
                ProjectUuid = service.ProjectUuid,
                EnvironmentUuid = service.EnvironmentUuid,
                EnvironmentName = service.EnvironmentName,
                DestinationUuid = service.DestinationUuid,
                InstantDeploy = service.InstantDeploy,
                ConnectToDockerNetwork = service.ConnectToDockerNetwork
            };

        private static ExternalCoolifyService ConvertToExternalCoolifyServiceOnModify(CoolifyService service) =>
            new ExternalCoolifyService
            {
                Uuid = service.Uuid,
                Name = service.Name,
                Description = service.Description,
                DockerComposeRaw = ConvertToBase64(service.DockerComposeRaw),
                InstantDeploy = service.InstantDeploy,
                ConnectToDockerNetwork = service.ConnectToDockerNetwork
            };

        private static EnvironmentVariable ConvertToEnvironmentVariable(
            ExternalEnvironmentVariable externalEnvironmentVariable) =>
                new EnvironmentVariable
                {
                    Uuid = externalEnvironmentVariable.Uuid,
                    Key = externalEnvironmentVariable.Key,
                    Value = externalEnvironmentVariable.Value,
                    Comment = externalEnvironmentVariable.Comment,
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
                    IsLiteral = environmentVariable.IsLiteral,
                    IsMultiline = environmentVariable.IsMultiline,
                    IsShownOnce = environmentVariable.IsShownOnce
                };

        private static string ConvertToBase64(string text) =>
            text is null ? null : Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

        private static bool IsSameExternalCoolifyService(ExternalCoolifyService actual, ExternalCoolifyService expected) =>
            actual.Uuid == expected.Uuid
            && JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static bool IsSameExternalEnvironmentVariable(ExternalEnvironmentVariable actual, ExternalEnvironmentVariable expected) =>
            JsonSerializer.Serialize(actual) == JsonSerializer.Serialize(expected);

        private static HttpRequestException CreateHttpRequestException(HttpStatusCode statusCode) =>
            new HttpRequestException(
                message: "HTTP error occurred.",
                inner: null,
                statusCode: statusCode);

        private static Expression<Func<Xeption, bool>> SameExceptionAs(Xeption expectedException) =>
            actualException => actualException.SameExceptionAs(expectedException);

        private static CoolifyServiceDependencyValidationException
            CreateInvalidCoolifyServiceDependencyValidationException(HttpRequestException httpRequestException)
        {
            var invalidCoolifyServiceException = new InvalidCoolifyServiceException(
                message: "Invalid service.",
                innerException: httpRequestException);

            return new CoolifyServiceDependencyValidationException(
                message: "Service dependency validation error occurred, fix the errors and try again.",
                innerException: invalidCoolifyServiceException);
        }

        private static CoolifyServiceDependencyValidationException
            CreateAlreadyExistsCoolifyServiceDependencyValidationException(HttpRequestException httpRequestException)
        {
            var alreadyExistsCoolifyServiceException = new AlreadyExistsCoolifyServiceException(
                message: "Service already exists.",
                innerException: httpRequestException);

            return new CoolifyServiceDependencyValidationException(
                message: "Service dependency validation error occurred, fix the errors and try again.",
                innerException: alreadyExistsCoolifyServiceException);
        }

        private static CoolifyServiceDependencyException CreateFailedCoolifyServiceDependencyException(
            HttpRequestException httpRequestException)
        {
            var failedCoolifyServiceDependencyException = new FailedCoolifyServiceDependencyException(
                message: "Failed service dependency error occurred.",
                innerException: httpRequestException);

            return new CoolifyServiceDependencyException(
                message: "Service dependency error occurred, contact support.",
                innerException: failedCoolifyServiceDependencyException);
        }

        private static CoolifyServiceServiceException CreateFailedCoolifyServiceServiceException(Exception exception)
        {
            var failedCoolifyServiceServiceException = new FailedCoolifyServiceServiceException(
                message: "Failed service error occurred.",
                innerException: exception);

            return new CoolifyServiceServiceException(
                message: "Service error occurred, contact support.",
                innerException: failedCoolifyServiceServiceException);
        }
    }
}
