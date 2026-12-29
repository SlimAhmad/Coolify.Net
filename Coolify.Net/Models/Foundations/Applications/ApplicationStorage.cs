// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace Coolify.Net.Models.Foundations.Applications
{
    public class ApplicationStorage
    {
        public string Uuid { get; set; }
        public string StorageType { get; set; }
        public string Name { get; set; }
        public string MountPath { get; set; }
        public string HostPath { get; set; }
        public string Content { get; set; }
        public bool? IsDirectory { get; set; }
        public string FsPath { get; set; }
        public bool? IsHostFile { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
