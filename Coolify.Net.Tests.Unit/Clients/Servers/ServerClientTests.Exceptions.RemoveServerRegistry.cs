// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Clients.Servers.Exceptions;
using FluentAssertions;
using Moq;
using Xeptions;

namespace Coolify.Net.Tests.Unit.Clients.Servers
{
    public partial class ServerClientTests
    {
        [Theory]
        [MemberData(nameof(ValidationExceptions))]
        public async Task ShouldThrowClientValidationExceptionOnRemoveRegistryWhenValidationErrorOccursAsync(
            Xeption validationException)
        {
            // given
            string someServerUuid = GetRandomString();
            string someRegistryHost = GetRandomString();

            var expectedServerClientValidationException =
                new ServerClientValidationException(
                    message: "Server client validation error occurred, fix the errors and try again.",
                    innerException: validationException.InnerException as Xeption,
                    data: (validationException.InnerException as Xeption).Data);

            this.serverServiceMock
                .Setup(service => service.RemoveServerRegistryAsync(someServerUuid, someRegistryHost))
                .ThrowsAsync(validationException);

            // when
            ValueTask removeServerRegistryTask =
                this.serverClient.RemoveServerRegistryAsync(someServerUuid, someRegistryHost);

            ServerClientValidationException actualException =
                await Assert.ThrowsAsync<ServerClientValidationException>(
                    removeServerRegistryTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedServerClientValidationException);

            this.serverServiceMock.Verify(
                service => service.RemoveServerRegistryAsync(someServerUuid, someRegistryHost), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }

        [Theory]
        [MemberData(nameof(DependencyAndServiceExceptions))]
        public async Task ShouldThrowClientDependencyExceptionOnRemoveRegistryWhenDependencyOrServiceErrorOccursAsync(
            Xeption dependencyOrServiceException)
        {
            // given
            string someServerUuid = GetRandomString();
            string someRegistryHost = GetRandomString();

            var expectedServerClientDependencyException =
                new ServerClientDependencyException(
                    message: "Server client dependency error occurred, contact support.",
                    innerException: dependencyOrServiceException.InnerException as Xeption,
                    data: (dependencyOrServiceException.InnerException as Xeption).Data);

            this.serverServiceMock
                .Setup(service => service.RemoveServerRegistryAsync(someServerUuid, someRegistryHost))
                .ThrowsAsync(dependencyOrServiceException);

            // when
            ValueTask removeServerRegistryTask =
                this.serverClient.RemoveServerRegistryAsync(someServerUuid, someRegistryHost);

            ServerClientDependencyException actualException =
                await Assert.ThrowsAsync<ServerClientDependencyException>(
                    removeServerRegistryTask.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedServerClientDependencyException);

            this.serverServiceMock.Verify(
                service => service.RemoveServerRegistryAsync(someServerUuid, someRegistryHost), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldThrowClientServiceExceptionOnRemoveRegistryWhenExceptionOccursAsync()
        {
            // given
            string someServerUuid = GetRandomString();
            string someRegistryHost = GetRandomString();
            var exception = new Exception("Unexpected error.");

            this.serverServiceMock
                .Setup(service => service.RemoveServerRegistryAsync(someServerUuid, someRegistryHost))
                .ThrowsAsync(exception);

            // when
            ValueTask removeServerRegistryTask =
                this.serverClient.RemoveServerRegistryAsync(someServerUuid, someRegistryHost);

            // then
            await Assert.ThrowsAsync<ServerClientServiceException>(removeServerRegistryTask.AsTask);

            this.serverServiceMock.Verify(
                service => service.RemoveServerRegistryAsync(someServerUuid, someRegistryHost), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }
    }
}
