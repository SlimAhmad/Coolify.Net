// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Servers
{
    public class ExternalServerDomain
    {
        [JsonPropertyName("ip")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Ip { get; set; }

        [JsonPropertyName("domains")]
        public IEnumerable<string> Domains { get; set; }
    }
}
