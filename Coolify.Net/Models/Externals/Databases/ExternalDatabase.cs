// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Databases
{
    public class ExternalDatabase
    {
        [JsonPropertyName("uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Uuid { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("server_uuid")]
        public string ServerUuid { get; set; }

        [JsonPropertyName("project_uuid")]
        public string ProjectUuid { get; set; }

        [JsonPropertyName("environment_uuid")]
        public string EnvironmentUuid { get; set; }

        [JsonPropertyName("environment_name")]
        public string EnvironmentName { get; set; }

        [JsonPropertyName("destination_uuid")]
        public string DestinationUuid { get; set; }

        [JsonPropertyName("image")]
        public string Image { get; set; }

        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Status { get; set; }

        [JsonPropertyName("public_port")]
        public int? PublicPort { get; set; }

        [JsonPropertyName("public_port_timeout")]
        public int? PublicPortTimeout { get; set; }

        [JsonPropertyName("is_public")]
        public bool? IsPublic { get; set; }

        [JsonPropertyName("limits_memory")]
        public string LimitsMemory { get; set; }

        [JsonPropertyName("limits_memory_swap")]
        public string LimitsMemorySwap { get; set; }

        [JsonPropertyName("limits_memory_swappiness")]
        public int? LimitsMemorySwappiness { get; set; }

        [JsonPropertyName("limits_memory_reservation")]
        public string LimitsMemoryReservation { get; set; }

        [JsonPropertyName("limits_cpus")]
        public string LimitsCpus { get; set; }

        [JsonPropertyName("limits_cpuset")]
        public string LimitsCpuset { get; set; }

        [JsonPropertyName("limits_cpu_shares")]
        public int? LimitsCpuShares { get; set; }

        [JsonPropertyName("instant_deploy")]
        public bool? InstantDeploy { get; set; }

        [JsonPropertyName("database_type")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string DatabaseType { get; set; }

        [JsonPropertyName("internal_db_url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string InternalDbUrl { get; set; }

        [JsonPropertyName("external_db_url")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string ExternalDbUrl { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
