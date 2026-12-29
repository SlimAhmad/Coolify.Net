// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Servers
{
    public class ExternalServerRegistryCollection
    {
        [JsonPropertyName("registries")]
        public IEnumerable<ExternalServerRegistry> Registries { get; set; }
    }
}
