// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Projects;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Projects
{
    public partial class ProjectClientTests
    {
        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddProjectAsync()
        {
            // given
            var inputProject = new Project { Name = "shop", Description = "The shop" };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/projects").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Projects.AddProjectAsync(inputProject);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/projects",
                expectedBody: new { name = "shop", description = "The shop" });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnModifyProjectAsync()
        {
            // given
            var inputProject = new Project
            {
                Uuid = "project",
                Name = "shop",
                CreatedAt = DateTimeOffset.UtcNow
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/projects/project").UsingMethod("PATCH"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Projects.ModifyProjectAsync(inputProject);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "PATCH",
                path: "/api/v1/projects/project",
                expectedBody: new { name = "shop" });
        }

        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddEnvironmentAsync()
        {
            // given
            var inputEnvironment = new CoolifyEnvironment { Name = "staging", Description = "ignored" };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/projects/project/environments").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Projects.AddEnvironmentAsync("project", inputEnvironment);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/projects/project/environments",
                expectedBody: new { name = "staging" });
        }
    }
}
