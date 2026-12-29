// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using Coolify.Net.Models.Foundations.Applications;
using Coolify.Net.Models.Foundations.CoolifyServices;
using Coolify.Net.Models.Foundations.Databases;
namespace Coolify.Net.Models.Foundations.Projects
{
    public class CoolifyEnvironment
    {
        public string Uuid { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTimeOffset? CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }

        /// <summary>
        /// The applications in the environment. Filled in only when a single environment is retrieved.
        /// </summary>
        public IEnumerable<Application> Applications { get; set; }

        /// <summary>
        /// The databases in the environment. Filled in only when a single environment is retrieved. Coolify leaves
        /// ClickHouse, Dragonfly and KeyDB databases out of this answer.
        /// </summary>
        public IEnumerable<Database> Databases { get; set; }

        /// <summary>
        /// The services in the environment. Filled in only when a single environment is retrieved.
        /// </summary>
        public IEnumerable<CoolifyService> Services { get; set; }
    }
}
