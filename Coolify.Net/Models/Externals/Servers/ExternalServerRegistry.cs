// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Servers
{
    public class ExternalServerRegistry
    {
        [JsonPropertyName("registry")]
        public string Registry { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; }

        [JsonPropertyName("password")]
        public string Password { get; set; }

        [JsonPropertyName("logged_in")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public bool? LoggedIn { get; set; }

        [JsonPropertyName("source")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Source { get; set; }
    }
}
