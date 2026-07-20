using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using origami.Application.Services;
using origami.Domain.Entities;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace origami.Helpers
{
    public class RoblosecurityAuthenticationHandler
        : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "Roblosecurity";
        private const string CookieName = ".ROBLOSECURITY";

        private readonly IUserService _userService;

        public RoblosecurityAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, IUserService userService) : base(options, logger, encoder)
        {
            _userService = userService;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var token = ExtractToken();
            if (string.IsNullOrWhiteSpace(token))
                return AuthenticateResult.NoResult();


            var user = await _userService.AuthenticateTokenAsync(token);
            if (user is null)
                return AuthenticateResult.Fail("Invalid token");

            if (user.IsBanned)
                return AuthenticateResult.Fail("User is banned"); // to-do make it not fail in the future maybe? we need like banned messages and shit

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, user.Username),
            };

            Context.Items["CurrentUser"] = user;

            if (user.IsAdmin)
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));

            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }

        private string? ExtractToken()
        {
            if (Request.Cookies.TryGetValue(CookieName, out var cookie)
                && !string.IsNullOrWhiteSpace(cookie))
                return cookie;

            return null;
        }
    }
}
