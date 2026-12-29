// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.EnvironmentVariables;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Applications
{
    public partial class ApplicationClientTests
    {
        [Fact]
        public async Task ShouldWrapVariablesInDataOnModifyBulkApplicationEnvVarsAsync()
        {
            // given
            var inputEnvironmentVariables = new[]
            {
                new EnvironmentVariable { Key = "A", Value = "1" },
                new EnvironmentVariable { Key = "B", Value = "2" }
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app/envs/bulk").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(Array.Empty<object>()));

            // when
            await this.clientBroker.Client.Applications.ModifyBulkApplicationEnvVarsAsync(
                applicationUuid: "app", inputEnvironmentVariables);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/applications/app/envs/bulk",
                expectedBody: new
                {
                    data = new[]
                    {
                        new { key = "A", value = "1" },
                        new { key = "B", value = "2" }
                    }
                });
        }
    }
}
