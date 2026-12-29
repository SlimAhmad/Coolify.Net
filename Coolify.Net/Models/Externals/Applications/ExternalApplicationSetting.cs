// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Applications
{
    public class ExternalApplicationSetting
    {
        [JsonPropertyName("is_auto_deploy_enabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsAutoDeployEnabled { get; set; }

        [JsonPropertyName("is_force_https_enabled")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsForceHttpsEnabled { get; set; }

        [JsonPropertyName("is_static")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsStatic { get; set; }

        [JsonPropertyName("is_spa")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? IsSpa { get; set; }

        [JsonPropertyName("connect_to_docker_network")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? ConnectToDockerNetwork { get; set; }
    }
}
