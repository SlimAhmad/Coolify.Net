// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Externals.Systems;

namespace Coolify.Net.Brokers.CoolifyApis
{
    public partial class CoolifyApiBroker
    {
        public async ValueTask<ExternalSystemInfo> GetVersionAsync(
            CancellationToken cancellationToken = default) =>
                new ExternalSystemInfo { Version = await GetTextAsync("version", cancellationToken) };

        public async ValueTask<bool> GetHealthCheckAsync(
            CancellationToken cancellationToken = default) =>
                await GetBooleanAsync("health", cancellationToken);

        public async ValueTask<bool> PostDisableApiAsync(
            CancellationToken cancellationToken = default) =>
                await PostBooleanAsync("disable", cancellationToken);
    }
}
