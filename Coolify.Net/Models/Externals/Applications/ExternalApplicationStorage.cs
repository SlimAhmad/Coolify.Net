// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Applications
{
    public class ExternalApplicationStorage
    {
        [JsonPropertyName("uuid")]
        public string Uuid { get; set; }

        [JsonPropertyName("type")]
        public string StorageType { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("mount_path")]
        public string MountPath { get; set; }

        [JsonPropertyName("host_path")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string HostPath { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }

        [JsonPropertyName("is_directory")]
        public bool? IsDirectory { get; set; }

        [JsonPropertyName("fs_path")]
        public string FsPath { get; set; }

        [JsonPropertyName("is_host_file")]
        public bool? IsHostFile { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
