// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.EnvironmentVariables
{
    public class ExternalEnvironmentVariableBulk
    {
        [JsonPropertyName("data")]
        public IEnumerable<ExternalEnvironmentVariable> Data { get; set; }
    }
}
