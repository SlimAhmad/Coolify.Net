// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Projects;
using FluentAssertions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Projects
{
    public partial class ProjectClientTests
    {
        [Fact]
        public async Task ShouldRetrieveEnvironmentAsync()
        {
            // given
            string projectUuid = GetRandomString();
            string environmentNameOrUuid = GetRandomString();

            this.clientBroker.Server
                .Given(Request.Create()
                    .WithPath($"/api/v1/projects/{projectUuid}/{environmentNameOrUuid}").UsingGet())
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new
                    {
                        uuid = environmentNameOrUuid,
                        name = "production",
                        applications = new[] { new { uuid = "app", name = "web", status = "running:healthy" } },
                        postgresqls = new[] { new { uuid = "pg", name = "postgres", status = "exited" } },
                        redis = new[] { new { uuid = "rd", name = "cache", status = "running" } },
                        services = new[] { new { uuid = "svc", name = "plausible", status = "running" } }
                    }));

            // when
            CoolifyEnvironment actualEnvironment =
                await this.clientBroker.Client.Projects.RetrieveEnvironmentAsync(
                    projectUuid, environmentNameOrUuid);

            // then
            actualEnvironment.Name.Should().Be("production");
            actualEnvironment.Applications.Should().ContainSingle(application => application.Uuid == "app");
            actualEnvironment.Databases.Select(database => database.Uuid).Should().Equal("pg", "rd");
            actualEnvironment.Services.Should().ContainSingle(service => service.Uuid == "svc");

            this.clientBroker.Server
                .FindLogEntries(Request.Create()
                    .WithPath($"/api/v1/projects/{projectUuid}/{environmentNameOrUuid}").UsingGet())
                .Should().ContainSingle();
        }
    }
}
