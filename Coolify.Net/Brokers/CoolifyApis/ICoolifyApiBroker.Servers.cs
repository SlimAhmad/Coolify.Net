// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Externals.Servers;

namespace Coolify.Net.Brokers.CoolifyApis
{
    public partial interface ICoolifyApiBroker
    {
        ValueTask<IEnumerable<ExternalServer>> GetAllServersAsync(CancellationToken cancellationToken = default);
        ValueTask<ExternalServer> GetServerByUuidAsync(string serverUuid, CancellationToken cancellationToken = default);
        ValueTask<ExternalServer> PostServerAsync(ExternalServer server, CancellationToken cancellationToken = default);
        ValueTask<ExternalServer> PatchServerAsync(ExternalServer server, CancellationToken cancellationToken = default);
        ValueTask DeleteServerAsync(string serverUuid, CancellationToken cancellationToken = default);
        ValueTask PostServerValidationAsync(string serverUuid, CancellationToken cancellationToken = default);
        ValueTask<IEnumerable<object>> GetServerResourcesAsync(string serverUuid, CancellationToken cancellationToken = default);
        ValueTask<IEnumerable<string>> GetServerDomainsAsync(string serverUuid, CancellationToken cancellationToken = default);
        ValueTask<ExternalServerRegistryCollection> GetServerRegistriesAsync(string serverUuid, CancellationToken cancellationToken = default);
        ValueTask PostServerRegistryAsync(string serverUuid, ExternalServerRegistry registry, CancellationToken cancellationToken = default);
        ValueTask DeleteServerRegistryAsync(string serverUuid, string registryHost, CancellationToken cancellationToken = default);
    }
}
