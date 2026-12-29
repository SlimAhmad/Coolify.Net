// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Deployments
{
    public class ExternalDeploymentPage
    {
        [JsonPropertyName("deployments")]
        public IEnumerable<ExternalDeployment> Deployments { get; set; }
    }
}
