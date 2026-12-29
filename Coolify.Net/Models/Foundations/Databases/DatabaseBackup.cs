// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace Coolify.Net.Models.Foundations.Databases
{
    public class DatabaseBackup
    {
        public string Uuid { get; set; }
        public string FrequencyExpression { get; set; }
        public bool? Enabled { get; set; }
        public bool? SaveS3 { get; set; }
        public string S3StorageUuid { get; set; }
        public string DatabasesToBackup { get; set; }
        public bool? DumpAll { get; set; }
        public bool? BackupNow { get; set; }
        public int? NumberOfBackupsLocally { get; set; }
        public int? RetentionDaysLocally { get; set; }
        public int? NumberOfBackupsOnS3 { get; set; }
        public int? RetentionDaysOnS3 { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
