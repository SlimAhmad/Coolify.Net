// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Servers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Servers
{
    public partial class ServerClientTests
    {
        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddServerAsync()
        {
            // given
            var inputServer = new Server
            {
                Uuid = "ignored",
                Name = "web-1",
                Ip = "10.0.0.2",
                User = "root",
                Port = 22,
                PrivateKeyUuid = "key",
                IsReachable = true
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/servers").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Servers.AddServerAsync(inputServer);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/servers",
                expectedBody: new
                {
                    name = "web-1",
                    ip = "10.0.0.2",
                    user = "root",
                    port = 22,
                    private_key_uuid = "key"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyServerAsync()
        {
            // given
            var inputServer = new Server
            {
                Uuid = "server",
                Name = "web-1",
                Ip = "10.0.0.2",
                User = "root",
                Port = 22,
                PrivateKeyUuid = "key",
                IsReachable = true
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/servers/server").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Servers.ModifyServerAsync(inputServer);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/servers/server",
                expectedBody: new
                {
                    name = "web-1",
                    ip = "10.0.0.2",
                    user = "root",
                    port = 22,
                    private_key_uuid = "key"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddServerRegistryAsync()
        {
            // given
            var inputRegistry = new ServerRegistry
            {
                Registry = "ghcr.io",
                Username = "robot",
                Password = "token",
                LoggedIn = true
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/servers/server/registries").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { message = "Logged in." }));

            // when
            await this.clientBroker.Client.Servers.AddServerRegistryAsync("server", inputRegistry);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/servers/server/registries",
                expectedBody: new { registry = "ghcr.io", username = "robot", password = "token" });
        }
    }
}
