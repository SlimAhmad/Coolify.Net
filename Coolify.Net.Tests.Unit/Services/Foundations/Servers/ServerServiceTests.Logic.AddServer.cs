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
        public async Task ShouldAddServerAsync()
        {
            // given
            Server randomServer = CreateRandomServer();
            Server inputServer = randomServer;

            ExternalServer inputExternalServer = ConvertToExternalServer(inputServer);
            ExternalServer returnedExternalServer = CreateRandomExternalServer();
            Server expectedServer = ConvertToServer(returnedExternalServer);

            this.coolifyApiBrokerMock
                .Setup(broker => broker.PostServerAsync(
                    It.Is<ExternalServer>(external => IsSameExternalServer(external, inputExternalServer))))
                .ReturnsAsync(returnedExternalServer);

            // when
            Server actualServer =
                await this.serverService.AddServerAsync(inputServer);

            // then
            actualServer.Should().BeEquivalentTo(expectedServer);

            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostServerAsync(
                    It.Is<ExternalServer>(external => IsSameExternalServer(external, inputExternalServer))),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
