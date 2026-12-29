// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Brokers.CoolifyApis;
using Coolify.Net.Brokers.Loggings;
using Coolify.Net.Models.Externals.Servers;
using Coolify.Net.Models.Foundations.Servers;

namespace Coolify.Net.Services.Foundations.Servers
{
    public partial class ServerService : IServerService
    {
        private readonly ICoolifyApiBroker coolifyApiBroker;
        private readonly ILoggingBroker loggingBroker;

        public ServerService(
            ICoolifyApiBroker coolifyApiBroker,
            ILoggingBroker loggingBroker)
        {
            this.coolifyApiBroker = coolifyApiBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<IEnumerable<Server>> RetrieveAllServersAsync(CancellationToken cancellationToken = default) =>
            TryCatch(async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();

                IEnumerable<ExternalServer> externalServers =
                    await this.coolifyApiBroker.GetAllServersAsync(cancellationToken);

                return externalServers.Select(ConvertToServer);
            });

        public ValueTask<Server> RetrieveServerByUuidAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateServerUuid(serverUuid);

                    ExternalServer externalServer =
                        await this.coolifyApiBroker.GetServerByUuidAsync(serverUuid, cancellationToken);

                    return ConvertToServer(externalServer);
                });

        public ValueTask<Server> AddServerAsync(Server server, CancellationToken cancellationToken = default) =>
            TryCatch(async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                ValidateServer(server);

                ExternalServer externalServer = ConvertToExternalServer(server);

                ExternalServer returnedExternalServer =
                    await this.coolifyApiBroker.PostServerAsync(externalServer, cancellationToken);

                return ConvertToServer(returnedExternalServer);
            });

        public ValueTask<Server> ModifyServerAsync(Server server, CancellationToken cancellationToken = default) =>
            TryCatch(async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                ValidateServerOnModify(server);

                ExternalServer externalServer = ConvertToExternalServer(server);

                ExternalServer returnedExternalServer =
                    await this.coolifyApiBroker.PatchServerAsync(externalServer, cancellationToken);

                return ConvertToServer(returnedExternalServer);
            });

        public ValueTask RemoveServerAsync(string serverUuid, CancellationToken cancellationToken = default) =>
            TryCatch(async () =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                ValidateServerUuid(serverUuid);
                await this.coolifyApiBroker.DeleteServerAsync(serverUuid, cancellationToken);
            });

        public ValueTask StartServerValidationAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateServerUuid(serverUuid);

                    await this.coolifyApiBroker.PostServerValidationAsync(serverUuid, cancellationToken);
                });

        public ValueTask<IEnumerable<object>> RetrieveServerResourcesAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateServerUuid(serverUuid);

                    return await this.coolifyApiBroker.GetServerResourcesAsync(serverUuid, cancellationToken);
                });

        public ValueTask<IEnumerable<string>> RetrieveServerDomainsAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateServerUuid(serverUuid);

                    return await this.coolifyApiBroker.GetServerDomainsAsync(serverUuid, cancellationToken);
                });

        public ValueTask<IEnumerable<ServerRegistry>> RetrieveAllServerRegistriesAsync(
            string serverUuid, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateServerUuid(serverUuid);

                    ExternalServerRegistryCollection externalRegistries =
                        await this.coolifyApiBroker.GetServerRegistriesAsync(serverUuid, cancellationToken);

                    return externalRegistries.Registries.Select(ConvertToServerRegistry);
                });

        public ValueTask AddServerRegistryAsync(
            string serverUuid, ServerRegistry registry, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateServerUuid(serverUuid);
                    ValidateServerRegistry(registry);

                    ExternalServerRegistry externalRegistry = ConvertToExternalServerRegistry(registry);

                    await this.coolifyApiBroker.PostServerRegistryAsync(
                        serverUuid, externalRegistry, cancellationToken);
                });

        public ValueTask RemoveServerRegistryAsync(
            string serverUuid, string registryHost, CancellationToken cancellationToken = default) =>
                TryCatch(async () =>
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    ValidateServerUuid(serverUuid);
                    ValidateRegistryHost(registryHost);

                    await this.coolifyApiBroker.DeleteServerRegistryAsync(serverUuid, registryHost, cancellationToken);
                });

        // ---- Conversion helpers ----

        private static Server ConvertToServer(ExternalServer externalServer) =>
            new Server
            {
                Uuid = externalServer.Uuid,
                Name = externalServer.Name,
                Description = externalServer.Description,
                Ip = externalServer.Ip,
                User = externalServer.User,
                Port = externalServer.Port,
                PrivateKeyUuid = externalServer.PrivateKeyUuid,
                ProxyType = externalServer.ProxyType ?? externalServer.Proxy?.Type,
                IsReachable = externalServer.IsReachable ?? externalServer.Settings?.IsReachable,
                IsUsable = externalServer.IsUsable ?? externalServer.Settings?.IsUsable,
                CreatedAt = externalServer.CreatedAt,
                UpdatedAt = externalServer.UpdatedAt,

                Settings = externalServer.Settings is null
                    ? null
                    : ConvertToServerSetting(externalServer.Settings)
            };

        private static ExternalServer ConvertToExternalServer(Server server) =>
            new ExternalServer
            {
                Uuid = server.Uuid,
                Name = server.Name,
                Description = server.Description,
                Ip = server.Ip,
                User = server.User,
                Port = server.Port,
                PrivateKeyUuid = server.PrivateKeyUuid,
                ProxyType = server.ProxyType,
                IsBuildServer = server.IsBuildServer,
                InstantValidate = server.InstantValidate
            };

        private static ServerSetting ConvertToServerSetting(ExternalServerSetting externalServerSetting) =>
            new ServerSetting
            {
                IsBuildServer = externalServerSetting.IsBuildServer,
                IsSwarmManager = externalServerSetting.IsSwarmManager,
                IsSwarmWorker = externalServerSetting.IsSwarmWorker,
                SentinelEnabled = externalServerSetting.SentinelEnabled,
                SentinelToken = externalServerSetting.SentinelToken,
                IsReachable = externalServerSetting.IsReachable,
                IsUsable = externalServerSetting.IsUsable,
                CreatedAt = externalServerSetting.CreatedAt,
                UpdatedAt = externalServerSetting.UpdatedAt
            };

        private static ServerRegistry ConvertToServerRegistry(ExternalServerRegistry externalServerRegistry) =>
            new ServerRegistry
            {
                Registry = externalServerRegistry.Registry,
                Username = externalServerRegistry.Username,
                LoggedIn = externalServerRegistry.LoggedIn,
                Source = externalServerRegistry.Source
            };

        private static ExternalServerRegistry ConvertToExternalServerRegistry(ServerRegistry registry) =>
            new ExternalServerRegistry
            {
                Registry = registry.Registry,
                Username = registry.Username,
                Password = registry.Password
            };
    }
}
