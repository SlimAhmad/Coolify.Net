// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.PrivateKeys;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.PrivateKeys
{
    public partial class PrivateKeyClientTests
    {
        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddPrivateKeyAsync()
        {
            // given
            var inputPrivateKey = new PrivateKey { Name = "deploy", PrivateKeyValue = "key" };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/security/keys").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.PrivateKeys.AddPrivateKeyAsync(inputPrivateKey);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/security/keys",
                expectedBody: new { name = "deploy", private_key = "key" });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyPrivateKeyAsync()
        {
            // given
            var inputPrivateKey = new PrivateKey { Uuid = "key", Name = "deploy", PrivateKeyValue = "value" };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/security/keys/key").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.PrivateKeys.ModifyPrivateKeyAsync(inputPrivateKey);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/security/keys/key",
                expectedBody: new { name = "deploy", private_key = "value" });
        }
    }
}
