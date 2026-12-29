// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Externals.Servers;

namespace Coolify.Net.Brokers.CoolifyApis
{
    public partial class CoolifyApiBroker
    {
        private const string ServersRelativeUrl = "servers";

        public async ValueTask<IEnumerable<ExternalServer>> GetAllServersAsync(
            CancellationToken cancellationToken = default) =>
                await GetAsync<IEnumerable<ExternalServer>>(ServersRelativeUrl, cancellationToken);

        public async ValueTask<ExternalServer> GetServerByUuidAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                await GetAsync<ExternalServer>($"{ServersRelativeUrl}/{serverUuid}", cancellationToken);

        public async ValueTask<ExternalServer> PostServerAsync(
            ExternalServer server, CancellationToken cancellationToken = default) =>
                await PostAsync<ExternalServer>(ServersRelativeUrl, server, cancellationToken);

        public async ValueTask<ExternalServer> PatchServerAsync(
            ExternalServer server, CancellationToken cancellationToken = default) =>
                await PatchAsync<ExternalServer>($"{ServersRelativeUrl}/{server.Uuid}", server, cancellationToken);

        public async ValueTask DeleteServerAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                await DeleteAsync($"{ServersRelativeUrl}/{serverUuid}", cancellationToken);

        public async ValueTask PostServerValidationAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                await PostAsync($"{ServersRelativeUrl}/{serverUuid}/validate", cancellationToken);

        public async ValueTask<IEnumerable<object>> GetServerResourcesAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                await GetAsync<IEnumerable<object>>($"{ServersRelativeUrl}/{serverUuid}/resources", cancellationToken);

        public async ValueTask<IEnumerable<string>> GetServerDomainsAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                (await GetAsync<IEnumerable<ExternalServerDomain>>(
                    $"{ServersRelativeUrl}/{serverUuid}/domains", cancellationToken))
                        .SelectMany(serverDomain => serverDomain.Domains);

        public async ValueTask<ExternalServerRegistryCollection> GetServerRegistriesAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                await GetAsync<ExternalServerRegistryCollection>(
                    $"{ServersRelativeUrl}/{serverUuid}/registries", cancellationToken);

        public async ValueTask PostServerRegistryAsync(
            string serverUuid, ExternalServerRegistry registry, CancellationToken cancellationToken = default) =>
                await PostAsync($"{ServersRelativeUrl}/{serverUuid}/registries", registry, cancellationToken);

        public async ValueTask DeleteServerRegistryAsync(
            string serverUuid, string registryHost, CancellationToken cancellationToken = default) =>
                await DeleteAsync(
                    $"{ServersRelativeUrl}/{serverUuid}/registries/{registryHost}", cancellationToken);
    }
}
