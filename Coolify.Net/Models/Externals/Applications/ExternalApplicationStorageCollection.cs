// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Applications
{
    public class ExternalApplicationStorageCollection
    {
        [JsonPropertyName("persistent_storages")]
        public IEnumerable<ExternalApplicationStorage> PersistentStorages { get; set; }

        [JsonPropertyName("file_storages")]
        public IEnumerable<ExternalApplicationStorage> FileStorages { get; set; }
    }
}
