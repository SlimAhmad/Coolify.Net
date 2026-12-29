// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace Coolify.Net.Models.Foundations.Databases
{
    public class Database
    {
        public string Uuid { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ServerUuid { get; set; }
        public string ProjectUuid { get; set; }
        public string EnvironmentUuid { get; set; }
        public string EnvironmentName { get; set; }
        public string DestinationUuid { get; set; }
        public string Image { get; set; }
        public string Status { get; set; }
        public int? PublicPort { get; set; }
        public int? PublicPortTimeout { get; set; }
        public bool? IsPublic { get; set; }
        public string LimitsMemory { get; set; }
        public string LimitsMemorySwap { get; set; }
        public int? LimitsMemorySwappiness { get; set; }
        public string LimitsMemoryReservation { get; set; }
        public string LimitsCpus { get; set; }
        public string LimitsCpuset { get; set; }
        public int? LimitsCpuShares { get; set; }
        public bool? InstantDeploy { get; set; }
        public string DatabaseType { get; set; }
        public string InternalDbUrl { get; set; }
        public string ExternalDbUrl { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
