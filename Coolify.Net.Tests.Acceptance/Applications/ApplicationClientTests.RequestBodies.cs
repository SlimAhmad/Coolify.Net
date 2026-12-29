// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.Applications.Enums;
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

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddPublicApplicationAsync()
        {
            // given
            var inputApplication = new Application
            {
                Uuid = "ignored",
                Status = "ignored",
                CreatedAt = DateTimeOffset.UtcNow,
                Name = "web",
                GitRepository = "https://example.com/web.git",
                GitBranch = "main",
                BuildPack = "nixpacks",
                PortsExposes = "3000",
                InstantDeploy = true,
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/public").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.AddPublicApplicationAsync(inputApplication);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/applications/public",
                expectedBody: new
                {
                    name = "web",
                    git_repository = "https://example.com/web.git",
                    git_branch = "main",
                    build_pack = "nixpacks",
                    ports_exposes = "3000",
                    instant_deploy = true,
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddPrivateGithubAppApplicationAsync()
        {
            // given
            var inputApplication = new Application
            {
                Uuid = "ignored",
                Status = "ignored",
                CreatedAt = DateTimeOffset.UtcNow,
                Name = "web",
                GitRepository = "example/web",
                GitBranch = "main",
                GithubAppUuid = "github",
                BuildPack = "nixpacks",
                PortsExposes = "3000",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/private-github-app").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.AddPrivateGithubAppApplicationAsync(inputApplication);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/applications/private-github-app",
                expectedBody: new
                {
                    name = "web",
                    git_repository = "example/web",
                    git_branch = "main",
                    github_app_uuid = "github",
                    build_pack = "nixpacks",
                    ports_exposes = "3000",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddPrivateDeployKeyApplicationAsync()
        {
            // given
            var inputApplication = new Application
            {
                Uuid = "ignored",
                Status = "ignored",
                CreatedAt = DateTimeOffset.UtcNow,
                Name = "web",
                GitRepository = "git@example.com:web.git",
                GitBranch = "main",
                PrivateKeyUuid = "key",
                BuildPack = "nixpacks",
                PortsExposes = "3000",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/private-deploy-key").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.AddPrivateDeployKeyApplicationAsync(inputApplication);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/applications/private-deploy-key",
                expectedBody: new
                {
                    name = "web",
                    git_repository = "git@example.com:web.git",
                    git_branch = "main",
                    private_key_uuid = "key",
                    build_pack = "nixpacks",
                    ports_exposes = "3000",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddDockerfileApplicationAsync()
        {
            // given
            var inputApplication = new Application
            {
                Uuid = "ignored",
                Status = "ignored",
                CreatedAt = DateTimeOffset.UtcNow,
                Name = "web",
                Dockerfile = "FROM nginx",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/dockerfile").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.AddDockerfileApplicationAsync(inputApplication);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/applications/dockerfile",
                expectedBody: new
                {
                    name = "web",
                    dockerfile = "RlJPTSBuZ2lueA==",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddDockerImageApplicationAsync()
        {
            // given
            var inputApplication = new Application
            {
                Uuid = "ignored",
                Status = "ignored",
                CreatedAt = DateTimeOffset.UtcNow,
                Name = "web",
                Domains = "https://example.com",
                DockerRegistryImageName = "ghcr.io/example/web",
                DockerRegistryImageTag = "1.2.3",
                PortsExposes = "8080",
                CustomNetworkAliases = "web",
                HealthCheckEnabled = true,
                HealthCheckPath = "/health",
                LimitsMemory = "512M",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentUuid = "environment"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/dockerimage").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.AddDockerImageApplicationAsync(inputApplication);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/applications/dockerimage",
                expectedBody: new
                {
                    name = "web",
                    domains = "https://example.com",
                    docker_registry_image_name = "ghcr.io/example/web",
                    docker_registry_image_tag = "1.2.3",
                    ports_exposes = "8080",
                    custom_network_aliases = "web",
                    health_check_enabled = true,
                    health_check_path = "/health",
                    limits_memory = "512M",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_uuid = "environment"
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyApplicationAsync()
        {
            // given
            var inputApplication = new Application
            {
                Uuid = "app",
                BuildPack = "dockerimage",
                DockerRegistryImageTag = "1.2.4",
                ServerUuid = "ignored",
                ProjectUuid = "ignored",
                EnvironmentName = "ignored",
                Status = "ignored"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.ModifyApplicationAsync(inputApplication);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/applications/app",
                expectedBody: new { docker_registry_image_tag = "1.2.4" });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddApplicationEnvVarAsync()
        {
            // given
            var inputEnvironmentVariable = new EnvironmentVariable
            {
                Uuid = "ignored",
                Key = "KEY",
                Value = "value",
                IsPreview = false,
                IsBuildTime = true,
                IsRuntime = true,
                IsLiteral = true
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app/envs").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.AddApplicationEnvVarAsync(
                "app", inputEnvironmentVariable);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/applications/app/envs",
                expectedBody: new
                {
                    key = "KEY",
                    value = "value",
                    is_preview = false,
                    is_buildtime = true,
                    is_runtime = true,
                    is_literal = true
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyApplicationEnvVarAsync()
        {
            // given
            var inputEnvironmentVariable = new EnvironmentVariable
            {
                Uuid = "ignored",
                Key = "KEY",
                Value = "value",
                IsPreview = false,
                IsBuildTime = true,
                IsRuntime = true,
                IsLiteral = true
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app/envs").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.ModifyApplicationEnvVarAsync(
                "app", inputEnvironmentVariable);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/applications/app/envs",
                expectedBody: new
                {
                    key = "KEY",
                    value = "value",
                    is_preview = false,
                    is_buildtime = true,
                    is_runtime = true,
                    is_literal = true
                });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddApplicationStorageAsync()
        {
            // given
            var inputStorage = new ApplicationStorage
            {
                StorageType = StorageTypes.Persistent,
                Name = "data",
                MountPath = "/data"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app/storages").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.AddApplicationStorageAsync("app", inputStorage);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/applications/app/storages",
                expectedBody: new { type = "persistent", name = "data", mount_path = "/data" });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyApplicationStorageAsync()
        {
            // given
            var inputStorage = new ApplicationStorage
            {
                Uuid = "storage",
                StorageType = StorageTypes.File,
                Content = "text",
                IsDirectory = false
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app/storages").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Applications.ModifyApplicationStorageAsync("app", inputStorage);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/applications/app/storages",
                expectedBody: new { uuid = "storage", type = "file", content = "text" });
        }
    }
}
