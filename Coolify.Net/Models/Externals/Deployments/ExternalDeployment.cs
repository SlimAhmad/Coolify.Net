// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Deployments
{
    public class ExternalDeployment
    {
        [JsonPropertyName("deployment_uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Uuid { get; set; }

        [JsonPropertyName("resource_uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string ResourceUuid { get; set; }

        [JsonPropertyName("application_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string ApplicationId { get; set; }

        [JsonPropertyName("application_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string ApplicationName { get; set; }

        [JsonPropertyName("server_id")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string ServerId { get; set; }

        [JsonPropertyName("server_name")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string ServerName { get; set; }

        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Status { get; set; }

        [JsonPropertyName("message")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Message { get; set; }

        [JsonPropertyName("logs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Logs { get; set; }

        [JsonPropertyName("commit")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string CommitSha { get; set; }

        [JsonPropertyName("force_rebuild")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? ForceRebuild { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
