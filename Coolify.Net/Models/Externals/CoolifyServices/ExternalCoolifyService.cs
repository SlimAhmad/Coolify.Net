// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.CoolifyServices
{
    public class ExternalCoolifyService
    {
        [JsonPropertyName("uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Uuid { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("docker_compose_raw")]
        public string DockerComposeRaw { get; set; }

        [JsonPropertyName("type")]
        public string ServiceType { get; set; }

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

        [JsonPropertyName("instant_deploy")]
        public bool? InstantDeploy { get; set; }

        [JsonPropertyName("connect_to_docker_network")]
        public bool? ConnectToDockerNetwork { get; set; }

        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Status { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
