// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Servers
{
    public class ExternalServerSetting
    {
        [JsonPropertyName("is_build_server")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsBuildServer { get; set; }

        [JsonPropertyName("is_swarm_manager")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsSwarmManager { get; set; }

        [JsonPropertyName("is_swarm_worker")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsSwarmWorker { get; set; }

        [JsonPropertyName("is_sentinel_enabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? SentinelEnabled { get; set; }

        [JsonPropertyName("sentinel_token")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string SentinelToken { get; set; }

        [JsonPropertyName("is_reachable")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsReachable { get; set; }

        [JsonPropertyName("is_usable")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsUsable { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
