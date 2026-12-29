// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Externals.Servers;
using Coolify.Net.Models.Foundations.Servers;
using FluentAssertions;
using Moq;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Servers
{
    public partial class ServerServiceTests
    {
        [Fact]
        public async Task ShouldRetrieveAllServerRegistriesAsync()
        {
            // given
            string inputServerUuid = GetRandomString();

            var returnedExternalRegistries = new ExternalServerRegistryCollection();

            returnedExternalRegistries.Registries =
                Enumerable.Range(0, 3).Select(_ => CreateRandomExternalServerRegistry()).ToList();

            List<ServerRegistry> expectedRegistries =
                returnedExternalRegistries.Registries.Select(ConvertToServerRegistry).ToList();

            this.coolifyApiBrokerMock
                .Setup(broker => broker.GetServerRegistriesAsync(inputServerUuid))
                .ReturnsAsync(returnedExternalRegistries);

            // when
            IEnumerable<ServerRegistry> actualRegistries =
                await this.serverService.RetrieveAllServerRegistriesAsync(inputServerUuid);

            // then
            actualRegistries.Should().BeEquivalentTo(expectedRegistries);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.GetServerRegistriesAsync(inputServerUuid), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
