using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace origami.Models
{
    public class LoginRequest
    {
        public string? cvalue { get; set; }
        public string? ctype { get; set; }
        public string? username { get; set; }
        public string? password { get; set; }
    }
}
