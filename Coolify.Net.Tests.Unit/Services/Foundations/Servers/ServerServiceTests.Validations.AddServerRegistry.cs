// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Servers;
using Coolify.Net.Models.Foundations.Servers.Exceptions;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Servers
{
    public partial class ServerServiceTests
    {
        [Fact]
        public async Task ShouldThrowValidationExceptionOnAddRegistryWhenRegistryIsNullAndLogItAsync()
        {
            // given
            string someServerUuid = GetRandomString();
            ServerRegistry nullRegistry = null;

            var nullServerException = new NullServerException(message: "Server registry is null.");

            var expectedServerValidationException =
                new ServerValidationException(
                    message: "Server validation error occurred, fix the errors and try again.",
                    innerException: nullServerException);

            // when
            ValueTask task =
                this.serverService.AddServerRegistryAsync(someServerUuid, nullRegistry);

            ServerValidationException actualException =
                await Assert.ThrowsAsync<ServerValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedServerValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async Task ShouldThrowValidationExceptionOnAddRegistryWhenRegistryIsInvalidAndLogItAsync(
            string invalidText)
        {
            // given
            string someServerUuid = GetRandomString();

            var invalidRegistry = new ServerRegistry
            {
                Registry = invalidText,
                Username = invalidText,
                Password = invalidText
            };

            var invalidServerException =
                new InvalidServerException(
                    message: "Invalid server. Please fix the errors and try again.");

            invalidServerException.UpsertDataList(key: nameof(ServerRegistry.Registry), value: "Text is required");
            invalidServerException.UpsertDataList(key: nameof(ServerRegistry.Username), value: "Text is required");
            invalidServerException.UpsertDataList(key: nameof(ServerRegistry.Password), value: "Text is required");

            var expectedServerValidationException =
                new ServerValidationException(
                    message: "Server validation error occurred, fix the errors and try again.",
                    innerException: invalidServerException);

            // when
            ValueTask task =
                this.serverService.AddServerRegistryAsync(someServerUuid, invalidRegistry);

            ServerValidationException actualException =
                await Assert.ThrowsAsync<ServerValidationException>(task.AsTask);

            // then
            actualException.Should().BeEquivalentTo(expectedServerValidationException);

            this.loggingBrokerMock.Verify(broker =>
                broker.LogErrorAsync(It.IsAny<Exception>()), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
