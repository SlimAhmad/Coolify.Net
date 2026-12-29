// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Databases
{
    public class ExternalDatabaseBackup
    {
        [JsonPropertyName("uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Uuid { get; set; }

        [JsonPropertyName("frequency")]
        public string FrequencyExpression { get; set; }

        [JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        [JsonPropertyName("save_s3")]
        public bool? SaveS3 { get; set; }

        [JsonPropertyName("s3_storage_uuid")]
        public string S3StorageUuid { get; set; }

        [JsonPropertyName("databases_to_backup")]
        public string DatabasesToBackup { get; set; }

        [JsonPropertyName("dump_all")]
        public bool? DumpAll { get; set; }

        [JsonPropertyName("backup_now")]
        public bool? BackupNow { get; set; }

        [JsonPropertyName("database_backup_retention_amount_locally")]
        public int? NumberOfBackupsLocally { get; set; }

        [JsonPropertyName("database_backup_retention_days_locally")]
        public int? RetentionDaysLocally { get; set; }

        [JsonPropertyName("database_backup_retention_amount_s3")]
        public int? NumberOfBackupsOnS3 { get; set; }

        [JsonPropertyName("database_backup_retention_days_s3")]
        public int? RetentionDaysOnS3 { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
