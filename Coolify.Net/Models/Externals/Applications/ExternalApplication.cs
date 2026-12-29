// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Text.Json.Serialization;

namespace Coolify.Net.Models.Externals.Applications
{
    public class ExternalApplication
    {
        [JsonPropertyName("uuid")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Uuid { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("domains")]
        public string Domains { get; set; }

        [JsonPropertyName("redirect")]
        public string Redirect { get; set; }

        [JsonPropertyName("git_repository")]
        public string GitRepository { get; set; }

        [JsonPropertyName("git_branch")]
        public string GitBranch { get; set; }

        [JsonPropertyName("git_commit_sha")]
        public string GitCommitSha { get; set; }

        [JsonPropertyName("github_app_uuid")]
        public string GithubAppUuid { get; set; }

        [JsonPropertyName("private_key_uuid")]
        public string PrivateKeyUuid { get; set; }

        [JsonPropertyName("build_pack")]
        public string BuildPack { get; set; }

        [JsonPropertyName("install_command")]
        public string InstallCommand { get; set; }

        [JsonPropertyName("build_command")]
        public string BuildCommand { get; set; }

        [JsonPropertyName("start_command")]
        public string StartCommand { get; set; }

        [JsonPropertyName("base_directory")]
        public string BaseDirectory { get; set; }

        [JsonPropertyName("publish_directory")]
        public string PublishDirectory { get; set; }

        [JsonPropertyName("watch_paths")]
        public string WatchPaths { get; set; }

        [JsonPropertyName("dockerfile")]
        public string Dockerfile { get; set; }

        [JsonPropertyName("dockerfile_location")]
        public string DockerfileLocation { get; set; }

        [JsonPropertyName("dockerfile_target_build")]
        public string DockerfileTargetBuild { get; set; }

        [JsonPropertyName("docker_compose_location")]
        public string DockerComposeLocation { get; set; }

        [JsonPropertyName("docker_compose_raw")]
        public string DockerComposeRaw { get; set; }

        [JsonPropertyName("docker_registry_image_name")]
        public string DockerRegistryImageName { get; set; }

        [JsonPropertyName("docker_registry_image_tag")]
        public string DockerRegistryImageTag { get; set; }

        [JsonPropertyName("ports_exposes")]
        public string PortsExposes { get; set; }

        [JsonPropertyName("ports_mappings")]
        public string PortsMappings { get; set; }

        [JsonPropertyName("custom_network_aliases")]
        public string CustomNetworkAliases { get; set; }

        [JsonPropertyName("custom_labels")]
        public string CustomLabels { get; set; }

        [JsonPropertyName("custom_docker_run_options")]
        public string CustomDockerRunOptions { get; set; }

        [JsonPropertyName("pre_deployment_command")]
        public string PreDeploymentCommand { get; set; }

        [JsonPropertyName("pre_deployment_command_container")]
        public string PreDeploymentCommandContainer { get; set; }

        [JsonPropertyName("post_deployment_command")]
        public string PostDeploymentCommand { get; set; }

        [JsonPropertyName("post_deployment_command_container")]
        public string PostDeploymentCommandContainer { get; set; }

        [JsonPropertyName("health_check_enabled")]
        public bool? HealthCheckEnabled { get; set; }

        [JsonPropertyName("health_check_type")]
        public string HealthCheckType { get; set; }

        [JsonPropertyName("health_check_command")]
        public string HealthCheckCommand { get; set; }

        [JsonPropertyName("health_check_path")]
        public string HealthCheckPath { get; set; }

        [JsonPropertyName("health_check_port")]
        public int? HealthCheckPort { get; set; }

        [JsonPropertyName("health_check_host")]
        public string HealthCheckHost { get; set; }

        [JsonPropertyName("health_check_method")]
        public string HealthCheckMethod { get; set; }

        [JsonPropertyName("health_check_return_code")]
        public int? HealthCheckReturnCode { get; set; }

        [JsonPropertyName("health_check_scheme")]
        public string HealthCheckScheme { get; set; }

        [JsonPropertyName("health_check_response_text")]
        public string HealthCheckResponseText { get; set; }

        [JsonPropertyName("health_check_interval")]
        public int? HealthCheckInterval { get; set; }

        [JsonPropertyName("health_check_timeout")]
        public int? HealthCheckTimeout { get; set; }

        [JsonPropertyName("health_check_retries")]
        public int? HealthCheckRetries { get; set; }

        [JsonPropertyName("health_check_start_period")]
        public int? HealthCheckStartPeriod { get; set; }

        [JsonPropertyName("limits_memory")]
        public string LimitsMemory { get; set; }

        [JsonPropertyName("limits_memory_swap")]
        public string LimitsMemorySwap { get; set; }

        [JsonPropertyName("limits_memory_swappiness")]
        public int? LimitsMemorySwappiness { get; set; }

        [JsonPropertyName("limits_memory_reservation")]
        public string LimitsMemoryReservation { get; set; }

        [JsonPropertyName("limits_cpus")]
        public string LimitsCpus { get; set; }

        [JsonPropertyName("limits_cpuset")]
        public string LimitsCpuset { get; set; }

        [JsonPropertyName("limits_cpu_shares")]
        public int? LimitsCpuShares { get; set; }

        [JsonPropertyName("server_uuid")]
        public string ServerUuid { get; set; }

        [JsonPropertyName("project_uuid")]
        public string ProjectUuid { get; set; }

        [JsonPropertyName("environment_uuid")]
        public string EnvironmentUuid { get; set; }

        [JsonPropertyName("environment_name")]
        public string EnvironmentName { get; set; }

        [JsonPropertyName("destination_uuid")]
        public string DestinationUuid { get; set; }

        [JsonPropertyName("status")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Status { get; set; }

        [JsonPropertyName("instant_deploy")]
        public bool? InstantDeploy { get; set; }

        [JsonPropertyName("is_auto_deploy_enabled")]
        public bool? IsAutoDeployEnabled { get; set; }

        [JsonPropertyName("is_force_https_enabled")]
        public bool? IsForceHttpsEnabled { get; set; }

        [JsonPropertyName("is_static")]
        public bool? IsStatic { get; set; }

        [JsonPropertyName("is_spa")]
        public bool? IsSpa { get; set; }

        [JsonPropertyName("connect_to_docker_network")]
        public bool? ConnectToDockerNetwork { get; set; }

        [JsonPropertyName("force_domain_override")]
        public bool? ForceDomainOverride { get; set; }

        [JsonPropertyName("autogenerate_domain")]
        public bool? AutogenerateDomain { get; set; }

        [JsonPropertyName("created_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public DateTimeOffset? UpdatedAt { get; set; }

        [JsonPropertyName("fqdn")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public string Fqdn { get; set; }

        [JsonPropertyName("settings")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public ExternalApplicationSetting Settings { get; set; }
    }
}
