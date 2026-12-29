// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Clients.Applications.Exceptions;
using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.Applications.Enums;
using FluentAssertions;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Applications
{
    public partial class ApplicationClientTests
    {
        [Fact]
        public async Task ShouldRetrieveAllApplicationStoragesAsync()
        {
            // given
            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app/storages").UsingGet())
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new
                    {
                        persistent_storages = new[] { new { uuid = "volume", name = "data", mount_path = "/data" } },
                        file_storages = new[] { new { uuid = "file", mount_path = "/app.conf", content = "text" } }
                    }));

            // when
            IEnumerable<ApplicationStorage> actualStorages =
                await this.clientBroker.Client.Applications.RetrieveAllApplicationStoragesAsync("app");

            // then
            actualStorages.Should().BeEquivalentTo(new[]
            {
                new ApplicationStorage
                {
                    Uuid = "volume",
                    StorageType = StorageTypes.Persistent,
                    Name = "data",
                    MountPath = "/data"
                },
                new ApplicationStorage
                {
                    Uuid = "file",
                    StorageType = StorageTypes.File,
                    MountPath = "/app.conf",
                    Content = "text"
                }
            });
        }

        [Fact]
        public async Task ShouldRemoveApplicationStorageAsync()
        {
            // given
            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/app/storages/storage").UsingDelete())
                .RespondWith(Response.Create()
                    .WithStatusCode(200)
                    .WithBodyAsJson(new { message = "Deleted." }));

            // when
            await this.clientBroker.Client.Applications.RemoveApplicationStorageAsync("app", "storage");

            // then
            this.clientBroker.Server
                .FindLogEntries(Request.Create().WithPath("/api/v1/applications/app/storages/storage").UsingDelete())
                .Should().ContainSingle();
        }

        [Fact]
        public async Task ShouldReportWhyCoolifyRefusedOnAddApplicationAsync()
        {
            // given
            var inputApplication = new Application
            {
                Name = "web",
                ServerUuid = "server",
                ProjectUuid = "project"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/applications/public").UsingPost())
                .RespondWith(Response.Create()
                    .WithStatusCode(422)
                    .WithBodyAsJson(new { message = "Validation failed.", errors = new { git_branch = "Required." } }));

            // when
            ValueTask<Application> addApplicationTask =
                this.clientBroker.Client.Applications.AddPublicApplicationAsync(inputApplication);

            ApplicationClientValidationException actualException =
                await Assert.ThrowsAsync<ApplicationClientValidationException>(addApplicationTask.AsTask);

            // then
            actualException.ToString().Should().Contain("422").And.Contain("git_branch");
        }
    }
}
