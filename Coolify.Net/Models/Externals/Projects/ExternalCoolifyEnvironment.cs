// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Externals.Applications;
using Coolify.Net.Models.Externals.CoolifyServices;
using Coolify.Net.Models.Externals.Databases;
using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Projects
{
    public class ExternalCoolifyEnvironment
    {
        [JsonPropertyName("uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Uuid { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Description { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }

        [JsonPropertyName("applications")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public IEnumerable<ExternalApplication> Applications { get; set; }

        [JsonPropertyName("postgresqls")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public IEnumerable<ExternalDatabase> Postgresqls { get; set; }

        [JsonPropertyName("redis")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public IEnumerable<ExternalDatabase> Redis { get; set; }

        [JsonPropertyName("mongodbs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public IEnumerable<ExternalDatabase> Mongodbs { get; set; }

        [JsonPropertyName("mysqls")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public IEnumerable<ExternalDatabase> Mysqls { get; set; }

        [JsonPropertyName("mariadbs")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public IEnumerable<ExternalDatabase> Mariadbs { get; set; }

        [JsonPropertyName("services")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public IEnumerable<ExternalCoolifyService> Services { get; set; }
    }
}
