// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Moq;

namespace Coolify.Net.Tests.Unit.Clients.Servers
{
    public partial class ServerClientTests
    {
        [Fact]
        public async Task ShouldStartServerValidationAsync()
        {
            // given
            string inputServerUuid = GetRandomString();

            this.serverServiceMock
                .Setup(service => service.StartServerValidationAsync(inputServerUuid))
                .Returns(ValueTask.CompletedTask);

            // when
            await this.serverClient.StartServerValidationAsync(inputServerUuid);

            // then
            this.serverServiceMock.Verify(
                service => service.StartServerValidationAsync(inputServerUuid), Times.Once);

            this.serverServiceMock.VerifyNoOtherCalls();
        }
    }
}
