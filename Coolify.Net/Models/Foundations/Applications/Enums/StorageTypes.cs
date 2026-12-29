// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace Coolify.Net.Models.Foundations.Applications.Enums
{
    /// <summary>The kinds of storage that an application can have.</summary>
    public static class StorageTypes
    {
        /// <summary>A named Docker volume. Needs a name and a mount path.</summary>
        public const string Persistent = "persistent";

        /// <summary>A file with content, or a directory on the server. Needs a mount path and takes no name.</summary>
        public const string File = "file";
    }
}
