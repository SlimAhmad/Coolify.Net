// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Clients.Servers.Exceptions;
using Coolify.Net.Models.Foundations.Servers;
using FluentAssertions;
using Moq;
using Xeptions;

namespace Coolify.Net.Tests.Unit.Clients.Servers
{
    public partial class ServerClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowClientValidationExceptionOnAddRegistryWhenValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            string someServerUuid = GetRandomString();
            ServerRegistry someRegistry = CreateRandomServerRegistry();

            var expectedServerClientValidationException =
                new ServerClientValidationException(
                    message: "Server client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption,
                    data: (validationException.InnerException as Xeption).Data);

            this.serverServiceMock
                .Setup(service => service.AddServerRegistryAsync(someServerUuid, someRegistry))
                .ThrowsAsync(validationException);

            // when
            ValueTask addServerRegistryTask =
                this.serverClient.AddServerRegistryAsync(someServerUuid, someRegistry);

            ServerClientValidationException actualException =
                await Assert.ThrowsAsync<ServerClientValidationException>(
                    addServerRegistryTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedServerClientValidationException);

            this.serverServiceMock.Verify(
                service => service.AddServerRegistryAsync(someServerUuid, someRegistry), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyAndServiceExceptions))]
        public async Task ShouldThrowClientDependencyExceptionOnAddRegistryWhenDependencyOrServiceErrorOccursAsync(
            Xeption dependencyOrServiceException)
        {
            // given
            string someServerUuid = GetRandomString();
            ServerRegistry someRegistry = CreateRandomServerRegistry();

            var expectedServerClientDependencyException =
                new ServerClientDependencyException(
                    message: "Server client dependency error occurred, contact support.",
                    innerException: dependencyOrServiceException.InnerException as Xeption,
                    data: (dependencyOrServiceException.InnerException as Xeption).Data);

            this.serverServiceMock
                .Setup(service => service.AddServerRegistryAsync(someServerUuid, someRegistry))
                .ThrowsAsync(dependencyOrServiceException);

            // when
            ValueTask addServerRegistryTask =
                this.serverClient.AddServerRegistryAsync(someServerUuid, someRegistry);

            ServerClientDependencyException actualException =
                await Assert.ThrowsAsync<ServerClientDependencyException>(
                    addServerRegistryTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedServerClientDependencyException);

            this.serverServiceMock.Verify(
                service => service.AddServerRegistryAsync(someServerUuid, someRegistry), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowClientServiceExceptionOnAddRegistryWhenExceptionOccursAsync()
        {
            // given
            string someServerUuid = GetRandomString();
            ServerRegistry someRegistry = CreateRandomServerRegistry();
            var exception = new Exception("Unexpected error.");

            this.serverServiceMock
                .Setup(service => service.AddServerRegistryAsync(someServerUuid, someRegistry))
                .ThrowsAsync(exception);

            // when
            ValueTask addServerRegistryTask =
                this.serverClient.AddServerRegistryAsync(someServerUuid, someRegistry);

            // then
            await Assert.ThrowsAsync<ServerClientServiceException>(addServerRegistryTask.AsTask);

            this.serverServiceMock.Verify(
                service => service.AddServerRegistryAsync(someServerUuid, someRegistry), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }
    }
}
