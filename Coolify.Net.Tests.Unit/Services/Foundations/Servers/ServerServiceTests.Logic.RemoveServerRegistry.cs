// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Moq;

namespace Coolify.Net.Tests.Unit.Services.Foundations.Servers
{
    public partial class ServerServiceTests
    {
        [Fact]
        public async Task ShouldRemoveServerRegistryAsync()
        {
            // given
            string inputServerUuid = GetRandomString();
            string inputRegistryHost = GetRandomString();

            // when
            await this.serverService.RemoveServerRegistryAsync(inputServerUuid, inputRegistryHost);

            // then
            this.coolifyApiBrokerMock.Verify(broker =>
                broker.DeleteServerRegistryAsync(inputServerUuid, inputRegistryHost), Times.Once);

            this.coolifyApiBrokerMock.VerifyNoOtherCalls();
            this.loggingBrokerMock.VerifyNoOtherCalls();
        }
    }
}
