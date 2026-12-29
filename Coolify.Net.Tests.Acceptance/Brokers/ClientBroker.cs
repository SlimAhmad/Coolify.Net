// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json;
using System.Text.Json.Nodes;
using Coolify.Net.Clients.Coolify.Net;
using FluentAssertions;
using WireMock.RequestBuilders;
using WireMock.Server;

namespace Coolify.Net.Tests.Acceptance.Brokers
{
    /// <summary>
    /// Emulates the Coolify REST API (a resource this library does not own) using an
    /// in-process WireMock server, and exposes a real <see cref="CoolifyClient"/> wired to
    /// point at it. Acceptance tests drive the full Broker/Foundation/Processing/Client
    /// stack through this broker's <see cref="Client"/> and assert against the emulated
    /// server's received requests/configured stubs. Shared once per test assembly via
    /// <see cref="ClientTestCollection"/>.
    /// </summary>
    public class ClientBroker : IDisposable
    {
        public const string ApiToken = "acceptance-test-token";

        public WireMockServer Server { get; }
        public ICoolifyClient Client { get; }

        public ClientBroker()
        {
            this.Server = WireMockServer.Start();

            this.Client = new CoolifyClient(options =>
            {
                options.BaseUrl = this.Server.Urls[0];
                options.ApiToken = ApiToken;
            });
        }

        /// <summary>Clears all stubbed mappings and received request logs between tests.</summary>
        public void Reset() =>
            this.Server.Reset();

        /// <summary>
        /// Checks that exactly one request with a body reached the path, and that its JSON holds the expected
        /// fields and nothing else. Coolify answers 422 to any field that it does not know.
        /// </summary>
        public void VerifyRequestBody(string method, string path, object expectedBody)
        {
            string actualBody = this.Server
                .FindLogEntries(Request.Create().WithPath(path).UsingMethod(method))
                .Single().RequestMessage.Body;

            Normalize(actualBody).Should().Be(Normalize(JsonSerializer.Serialize(expectedBody)));
        }

        private static string Normalize(string json) =>
            SortProperties(JsonNode.Parse(json)).ToJsonString();

        private static JsonNode SortProperties(JsonNode node) =>
            node switch
            {
                JsonObject jsonObject => new JsonObject(
                    jsonObject.OrderBy(property => property.Key, StringComparer.Ordinal)
                        .Select(property => KeyValuePair.Create(property.Key, SortProperties(property.Value)))),

                JsonArray jsonArray => new JsonArray(jsonArray.Select(SortProperties).ToArray()),
                _ => node?.DeepClone()
            };

        public void Dispose() =>
            this.Server.Stop();
    }
}
