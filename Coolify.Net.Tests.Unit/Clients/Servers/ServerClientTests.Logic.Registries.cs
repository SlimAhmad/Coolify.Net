// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Servers;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Clients.Servers
{
    public partial class ServerClientTests
    {
        [Fact]
        public async Task ShouldRetrieveAllServerRegistriesAsync()
        {
            string inputServerUuid = GetRandomString();
            IEnumerable<ServerRegistry> randomServerRegistries =
                Enumerable.Range(0, 3).Select(_ => CreateRandomServerRegistry());

            this.serverServiceMock
                .Setup(service => service.RetrieveAllServerRegistriesAsync(inputServerUuid, It.IsAny<CancellationToken>()))
                .ReturnsAsync(randomServerRegistries);

            IEnumerable<ServerRegistry> actualServerRegistries =
                await this.serverClient.RetrieveAllServerRegistriesAsync(inputServerUuid);

            actualServerRegistries.Should().BeEquivalentTo(randomServerRegistries);

            this.serverServiceMock.Verify(service =>
                service.RetrieveAllServerRegistriesAsync(inputServerUuid, It.IsAny<CancellationToken>()), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldAddServerRegistryAsync()
        {
            string inputServerUuid = GetRandomString();
            ServerRegistry inputRegistry = CreateRandomServerRegistry();

            this.serverServiceMock
                .Setup(service => service.AddServerRegistryAsync(
                    inputServerUuid, inputRegistry, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.serverClient.AddServerRegistryAsync(inputServerUuid, inputRegistry);

            this.serverServiceMock.Verify(service =>
                service.AddServerRegistryAsync(
                    inputServerUuid, inputRegistry, It.IsAny<CancellationToken>()),
                Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task ShouldRemoveServerRegistryAsync()
        {
            string inputServerUuid = GetRandomString();
            string inputRegistryHost = GetRandomString();

            this.serverServiceMock
                .Setup(service => service.RemoveServerRegistryAsync(
                    inputServerUuid, inputRegistryHost, It.IsAny<CancellationToken>()))
                .Returns(ValueTask.CompletedTask);

            await this.serverClient.RemoveServerRegistryAsync(inputServerUuid, inputRegistryHost);

            this.serverServiceMock.Verify(service =>
                service.RemoveServerRegistryAsync(
                    inputServerUuid, inputRegistryHost, It.IsAny<CancellationToken>()),
                Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }
    }
}
