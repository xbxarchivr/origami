using Microsoft.AspNetCore.Mvc;
using origami.Application.Services;
using origami.Domain.Entities;

namespace origami.Controllers.Game
{
    [Route("/")]
    [ApiController]
    public class LiveController : ControllerBase
    {
        private readonly IUserService _userService;

        public LiveController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("xboxlive/has-linked-account")]
        public IActionResult HasLinkedAccount()
        {
            return Ok(new
            {
                hasLinkedAccount = false
            });
        }

        [HttpPost("xboxlive/link-existing-user")]
        public IActionResult LinkUser(string username, string password)
        {
            HttpContext.Session.SetString("XboxUsername", username); //to do insecure please recode when windurango is mostly done
            HttpContext.Session.SetString("XboxPassword", password);
            return Ok(0);
        }

        [HttpPost("xboxlive/Login")]
        public async Task<IActionResult> GetUserToken()
        {
            var username = HttpContext.Session.GetString("XboxUsername");
            var password = HttpContext.Session.GetString("XboxPassword");
            Token? token = await _userService.LoginAsync(username, password);
            if (token is null)
            {
                return Forbid();
            }
            Response.Cookies.Append(
                ".ROBLOSECURITY",
                token.ROBLOSECURITY,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Domain = ".origami.fyi"
                });
            return Ok();
        }
    }
}