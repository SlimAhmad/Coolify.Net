// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Servers;
using FluentAssertions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Servers
{
    public partial class ServerClientTests
    {
        [Fact]
        public async Task ShouldRetrieveAllServerRegistriesAsync()
        {
            // given
            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/servers/server/registries").UsingGet())
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new
                    {
                        registries = new[] { new { registry = "ghcr.io", username = "robot", logged_in = true } }
                    }));

            // when
            IEnumerable<ServerRegistry> actualRegistries =
                await this.clientBroker.Client.Servers.RetrieveAllServerRegistriesAsync("server");

            // then
            actualRegistries.Should().ContainSingle().Which.Should().BeEquivalentTo(
                new ServerRegistry { Registry = "ghcr.io", Username = "robot", LoggedIn = true });
        }

        [Fact]
        public async Task ShouldRemoveServerRegistryAsync()
        {
            // given
            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/servers/server/registries/ghcr.io").UsingDelete())
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { message = "Deleted." }));

            // when
            await this.clientBroker.Client.Servers.RemoveServerRegistryAsync("server", "ghcr.io");

            // then
            this.clientBroker.Server
                .FindLogEntries(Request.Create().WithPath("/api/v1/servers/server/registries/ghcr.io").UsingDelete())
                .Should().ContainSingle();
        }
    }
}
