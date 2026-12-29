// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.CoolifyServices;
using Coolify.Net.Models.Foundations.EnvironmentVariables;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.CoolifyServices
{
    public partial class CoolifyServiceClientTests
    {
        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddCoolifyServiceAsync()
        {
            // given
            var inputService = new CoolifyService
            {
                Name = "stack",
                DockerComposeRaw = "services: {}",
                Status = "ignored",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/services").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.CoolifyServices.AddCoolifyServiceAsync(inputService);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/services",
                expectedBody: new
                {
                    name = "stack",
                    docker_compose_raw = "c2VydmljZXM6IHt9",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyCoolifyServiceAsync()
        {
            // given
            var inputService = new CoolifyService
            {
                Uuid = "service",
                Name = "stack",
                ServerUuid = "ignored",
                ServiceType = "ignored"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/services/service").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.CoolifyServices.ModifyCoolifyServiceAsync(inputService);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/services/service",
                expectedBody: new { name = "stack" });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddServiceEnvVarAsync()
        {
            // given
            var inputEnvironmentVariable = new EnvironmentVariable
            {
                Uuid = "ignored",
                Key = "KEY",
                Value = "value",
                IsLiteral = true
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/services/service/envs").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.CoolifyServices.AddServiceEnvVarAsync(
                "service", inputEnvironmentVariable);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/services/service/envs",
                expectedBody: new
                {
                    key = "KEY",
                    value = "value",
                    is_literal = true
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyServiceEnvVarAsync()
        {
            // given
            var inputEnvironmentVariable = new EnvironmentVariable
            {
                Uuid = "ignored",
                Key = "KEY",
                Value = "value",
                IsLiteral = true
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/services/service/envs").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.CoolifyServices.ModifyServiceEnvVarAsync(
                "service", inputEnvironmentVariable);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/services/service/envs",
                expectedBody: new
                {
                    key = "KEY",
                    value = "value",
                    is_literal = true
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyBulkServiceEnvVarsAsync()
        {
            // given
            var inputEnvironmentVariables = new[] { new EnvironmentVariable { Key = "A", Value = "1" } };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/services/service/envs/bulk").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(Array.Empty<object>()));

            // when
            await this.clientBroker.Client.CoolifyServices.ModifyBulkServiceEnvVarsAsync(
                "service", inputEnvironmentVariables);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/services/service/envs/bulk",
                expectedBody: new { data = new[] { new { key = "A", value = "1" } } });
        }
    }
}
