// ---------------------------------------------------------------
// Copyright (c) Coolify.Net Contributors
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace Coolify.Net.Models.Foundations.Servers
{
    public class ServerRegistry
    {
        public string Registry { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool? LoggedIn { get; set; }
        public string Source { get; set; }
    }
}
