// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Externals.Servers;
using Coolify.Net.Models.Foundations.Servers;
using Moq;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Servers
{
    public partial class ServerServiceTests
    {
        [Fact]
        public async Task ShouldAddServerRegistryAsync()
        {
            // given
            string inputServerUuid = GetRandomString();
            ServerRegistry inputRegistry = CreateRandomServerRegistry();
            ExternalServerRegistry inputExternalRegistry = ConvertToExternalServerRegistry(inputRegistry);

            // when
            await this.serverService.AddServerRegistryAsync(inputServerUuid, inputRegistry);

            // then
            this.coolifyApiBrokerMock.Verify(broker =>
                broker.PostServerRegistryAsync(
                    inputServerUuid,
                    It.Is<ExternalServerRegistry>(external =>
                        IsSameExternalServerRegistry(external, inputExternalRegistry))),
                Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
