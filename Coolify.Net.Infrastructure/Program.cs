using Coolify.Net.Infrastructure.Services;

namespace Coolify.Net.Infrastructure
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var scriptGenerationService = new ScriptGenerationService();

            scriptGenerationService.GenerateBuildScript(
                branchName: "main",
                projectName: "Coolify.Net",
                dotNetVersion: "11.0.101");

            scriptGenerationService.GeneratePrLintScript(
                excludedAuthors: "SlimAhmad");
        }
    }
}
