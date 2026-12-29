// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Servers
{
    public class ExternalServer
    {
        [JsonPropertyName("uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Uuid { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("ip")]
        public string Ip { get; set; }

        [JsonPropertyName("user")]
        public string User { get; set; }

        [JsonPropertyName("port")]
        public int? Port { get; set; }

        [JsonPropertyName("private_key_uuid")]
        public string PrivateKeyUuid { get; set; }

        [JsonPropertyName("proxy_type")]
        public string ProxyType { get; set; }

        [JsonPropertyName("is_build_server")]
        public bool? IsBuildServer { get; set; }

        [JsonPropertyName("instant_validate")]
        public bool? InstantValidate { get; set; }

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

        [JsonPropertyName("proxy")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public ExternalServerProxy Proxy { get; set; }

        [JsonPropertyName("settings")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public ExternalServerSetting Settings { get; set; }
    }
}
