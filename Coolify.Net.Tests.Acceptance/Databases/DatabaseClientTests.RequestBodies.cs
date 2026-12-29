// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Databases;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Coolify.Net.Tests.Acceptance.Databases
{
    public partial class DatabaseClientTests
    {
        [Fact]
        public async Task ShouldSendOnlyAcceptedFieldsOnAddPostgreSqlDatabaseAsync()
        {
            // given
            var inputDatabase = new PostgreSqlDatabase
            {
                Name = "orders",
                ServerUuid = "server",
                ProjectUuid = "project",
                EnvironmentName = "production",
                PostgresUser = "app"
            };

            this.clientBroker.Server
                .Given(Request.Create().WithPath("/api/v1/databases/postgresql").UsingMethod("POST"))
                .RespondWith(Response.Create()
                    .WithStatusCode(201)
                    .WithBodyAsJson(new { uuid = GetRandomString() }));

            // when
            await this.clientBroker.Client.Databases.AddPostgreSqlDatabaseAsync(inputDatabase);

            // then
            this.clientBroker.VerifyRequestBody(
                method: "POST",
                path: "/api/v1/databases/postgresql",
                expectedBody: new
                {
                    name = "orders",
                    server_uuid = "server",
                    project_uuid = "project",
                    environment_name = "production",
                    postgres_user = "app"
                });
        }
    }
}
