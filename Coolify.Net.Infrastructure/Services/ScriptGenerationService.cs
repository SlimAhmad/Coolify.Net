using System;
using System.Collections.Generic;
using System.IO;
using ADotNet.Clients;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks;
using ADotNet.Models.Pipelines.GithubPipelines.DotNets.Tasks.SetupDotNetTaskV5s;

namespace Coolify.Net.Infrastructure.Services
{
    internal class ScriptGenerationService
    {
        private const string MergeCommit = "${{ github.event.pull_request.merge_commit_sha }}";
        private readonly ADotNetClient adotNetClient;

        public ScriptGenerationService() =>
            this.adotNetClient = new ADotNetClient();

        public void GenerateBuildScript(
            string branchName,
            string projectName,
            string dotNetVersion)
        {
            string projectPath = $"{projectName}/{projectName}.csproj";

            var githubPipeline = new GithubPipeline
            {
                Name = projectName,

                OnEvents = new Events
                {
                    Push = new PushEvent
                    {
                        Branches = [branchName]
                    },

                    // "closed" is what starts the release: without it, merging a pull request
                    // only raises the push event, which carries no pull request to look at.
                    PullRequest = new PullRequestEvent
                    {
                        Types = ["opened", "synchronize", "reopened", "closed"],
                        Branches = [branchName]
                    }
                },

                Jobs = new Dictionary<string, Job>
                {
                    ["build"] = CreateBuildJob(projectName, dotNetVersion),
                    ["add_tag"] = CreateTagJob(branchName, projectPath, dotNetVersion),
                    ["publish"] = CreatePublishJob(projectName, projectPath, dotNetVersion)
                }
            };

            WriteScript(githubPipeline, fileName: "build.yml");
        }

        public void GeneratePrLintScript(string excludedAuthors)
        {
            var githubPipeline = new GithubPipeline
            {
                Name = "PR Linter",

                OnEvents = new Events
                {
                    PullRequest = new PullRequestEvent
                    {
                        Types = ["opened", "edited", "synchronize", "reopened", "closed"]
                    }
                },

                Jobs = new Dictionary<string, Job>
                {
                    ["label"] = new LabelJobV3(runsOn: BuildMachines.UbuntuLatest)
                    {
                        Name = "Label"
                    },

                    ["requireIssueOrTask"] = new RequireIssueOrTaskJobV2(excludedAuthors)
                    {
                        Name = "Require Issue Or Task Association"
                    }
                }
            };

            WriteScript(githubPipeline, fileName: "prLinter.yml");
        }

        private static Job CreateBuildJob(string projectName, string dotNetVersion)
        {
            return new Job
            {
                Name = "Build & Test",
                RunsOn = BuildMachines.UbuntuLatest,

                Steps =
                [
                    new CheckoutTaskV5 { Name = "Check out" },
                    CreateSetupDotNetTask(dotNetVersion),
                    new RestoreTask { Name = "Restore" },
                    new DotNetBuildTask { Name = "Build" },

                    new TestTask
                    {
                        Name = "Test - Unit",
                        Run = $"dotnet test {projectName}.Tests.Unit --no-build --verbosity normal"
                    },

                    new TestTask
                    {
                        Name = "Test - Acceptance",
                        Run = $"dotnet test {projectName}.Tests.Acceptance --no-build --verbosity normal"
                    }
                ]
            };
        }

        private static Job CreateTagJob(
            string branchName,
            string projectPath,
            string dotNetVersion)
        {
            return new Job
            {
                Name = "Tag and Release",
                RunsOn = BuildMachines.UbuntuLatest,
                Needs = ["build"],

                If =
                    "needs.build.result == 'success' && " +
                    "github.event.pull_request.merged && " +
                    $"github.event.pull_request.base.ref == '{branchName}' && " +
                    "startsWith(github.event.pull_request.title, 'RELEASES:') && " +
                    "contains(github.event.pull_request.labels.*.name, 'RELEASES')",

                Permissions = new Dictionary<string, string>
                {
                    ["contents"] = "write"
                },

                Steps =
                [
                    CreateMergeCommitCheckoutTask(),
                    CreateSetupDotNetTask(dotNetVersion),

                    new GithubTask
                    {
                        Name = "Create GitHub Tag And Release",
                        Shell = "bash",

                        EnvironmentVariables = new Dictionary<string, string>
                        {
                            ["GH_TOKEN"] = "${{ secrets.GITHUB_TOKEN }}",
                            ["MERGE_COMMIT"] = MergeCommit
                        },

                        Run =
                            $"version=$(dotnet msbuild {projectPath} -getProperty:Version)\n" +
                            $"dotnet msbuild {projectPath} -getProperty:PackageReleaseNotes > release-notes.txt\n" +
                            "gh release create \"v$version\" --target \"$MERGE_COMMIT\" " +
                            "--title \"Release - v$version\" --notes-file release-notes.txt"
                    }
                ]
            };
        }

        private static Job CreatePublishJob(
            string projectName,
            string projectPath,
            string dotNetVersion)
        {
            return new Job
            {
                Name = "Publish to NuGet",
                RunsOn = BuildMachines.UbuntuLatest,
                Needs = ["add_tag"],
                If = "needs.add_tag.result == 'success'",

                Steps =
                [
                    CreateMergeCommitCheckoutTask(),
                    CreateSetupDotNetTask(dotNetVersion),
                    new RestoreTask { Name = "Restore" },

                    // The library packs itself on build, so there is no separate pack step.
                    new GithubTask
                    {
                        Name = "Build And Pack",
                        Run = $"dotnet build {projectPath} --no-restore --configuration Release"
                    },

                    new GithubTask
                    {
                        Name = "Push NuGet Package",

                        EnvironmentVariables = new Dictionary<string, string>
                        {
                            ["NUGET_ACCESS"] = "${{ secrets.NUGET_ACCESS }}"
                        },

                        Run =
                            $"dotnet nuget push \"{projectName}/bin/Release/*.nupkg\" " +
                            "--source https://api.nuget.org/v3/index.json " +
                            "--api-key \"$NUGET_ACCESS\" --skip-duplicate"
                    }
                ]
            };
        }

        private static GithubTask CreateMergeCommitCheckoutTask()
        {
            return new GithubTask
            {
                Name = "Check out",
                Uses = "actions/checkout@v5",

                With = new Dictionary<string, string>
                {
                    ["ref"] = MergeCommit
                }
            };
        }

        private static SetupDotNetTaskV5 CreateSetupDotNetTask(string dotNetVersion)
        {
            var targetDotNetVersion = new TargetDotNetVersionV5();
            targetDotNetVersion.DotNetVersion = dotNetVersion;

            return new SetupDotNetTaskV5
            {
                Name = "Setup .NET",
                With = targetDotNetVersion
            };
        }

        private void WriteScript(GithubPipeline githubPipeline, string fileName)
        {
            string workflowsPath = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, "../../../../.github/workflows"));

            Directory.CreateDirectory(workflowsPath);

            this.adotNetClient.SerializeAndWriteToFile(
                adoPipeline: githubPipeline,
                path: Path.Combine(workflowsPath, fileName));
        }
    }
}
