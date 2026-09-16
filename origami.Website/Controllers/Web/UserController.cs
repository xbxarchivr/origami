using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using origami.Application.Services;
using origami.Domain.Dto;
using origami.Domain.Entities;
using origami.Helpers;
using origami.Models;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text.Json;
using System.Web;

namespace origami.Controllers.Web
{
    [ApiController]
    [Route("/")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpGet("navigation/userdata")]
        [Authorize]
        public async Task<dynamic> GetUserdata()
        {
            var userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = (UserDto)HttpContext.Items["CurrentUser"]!;
            long robux = user.Robux;
            string formated = FormatNumbers.FormatNumber(robux); // k,m,b etc
            string formated2 = robux.ToString("N0", CultureInfo.InvariantCulture); // , and shit
            var userdata = new
            {
                FriendUserDataModel = new
                {
                    TotalCount = 0,
                    DiaplayCount = "",
                    Url = "https://www.origami.fyi/users/friends"
                },
                MessageUserDataModel = new
                {
                    TotalCount = 0,
                    DiaplayCount = "0",
                    Url = "https://www.origami.fyi/my/messages/#!/inbox"
                },
                CurrencyBalancesDisplay = new
                {
                    RobuxTitle = formated,
                    RobuxText = formated,
                    HasError = false,
                    ErrorMessage = (string?)null,
                    RobuxMessage = $"{formated2} Paper"
                }
            };

            return userdata;
        }


        [HttpPost("v2/login")]
        [HttpPost("v1/login")]
        public async Task<dynamic> LoginHandler([FromBody] LoginRequest data)
        {
            string? username = data.cvalue ?? data.username;
            string? password = data.password;

            if (username is null || password is null)
            {
                return Forbid();
            }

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
                    Secure = false,
                    SameSite = SameSiteMode.Lax,
                    Domain = ".origami.fyi"
                });

            long userid = token.UserId;

            return new
            {
                membershipType = 4,
                username,
                name = username,
                isUnder13 = false,
                countryCode = "US",
                userId = userid,
                id = userid,
                displayName = username,
                user = new
                {
                    id = userid,
                    name = username,
                    displayName = username
                },
                isBanned = false
            };
        }

        [HttpGet("v1/usernames/validate")]
        public async Task<dynamic> ValidateUsername(string username)
        {
            bool isUsernameAvailable = await _userService.IsUsernameAvailableAsync(username);
            if (isUsernameAvailable)
            {
                return new
                {
                    code = 0,
                    message = "Username is valid"
                };
            }
            else
            {
                return new
                {
                    code = 1,
                    message = "Username is taken"
                };
            }
        }

        [HttpPost("v2/signup")]
        public async Task<dynamic> SignupHandler([FromBody] SignupRequest data)
        {
            string? username = data.username;
            string? password = data.password;
            if (username is null || password is null)
            {
                return Forbid();
            }
            if (data.birthday != "06 Apr 1988")
            {
                return Forbid();
            }
            bool registered = await _userService.RegisterAsync(username, password);
            if (!registered)
            {
                return Forbid();
            }
            Token token = await _userService.LoginAsync(username, password);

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
            return Ok("");
        }

        [HttpPost("v2/logout")]
        public async Task Logout()
        {
            string? cookie = Request.Cookies[".ROBLOSECURITY"];
            if (cookie is not null)
            {
                await _userService.RemoveTokenAsync(cookie);
            }
        }

        [HttpGet("login/RequestAuth.ashx")]
        [Authorize]
        public ActionResult<dynamic?> StudioRequestAuth()
        {
            string? cookie = Request.Cookies[".ROBLOSECURITY"];
            return Ok($"https://origami.fyi/Login/Negotiate.ashx?suggest={cookie}");
        }

        [HttpGet("Users/{id}")]
        public async Task<dynamic> GetInfoUser(long id)
        {
            var user = await _userService.GetUserFromUserIdAsync(id);
            if (user is null) { return null; }
            return new
            {
                Id = $"{id}",
                Username = user.Username,
                AvatarUri = "",
                AvatarFinal = false,
                IsOnline = user.Status == 1
            };
        }

        [HttpGet("/v1/users/{id}/friends")]
        public async Task<dynamic> GetFriendsList(long id)
        {
            return new
            {
                data = new { }
            };
        }

        [HttpGet("users/account-info")]
        [HttpPost("users/account-info")]
        [Authorize]
        public async Task<dynamic> AccountInfo()
        {
            var user = (UserDto)HttpContext.Items["CurrentUser"]!;
            return new
            {
                UserId = user.UserId,
                Username = user.Username,
                HasPasswordSet = true,
                Email = "origami@origami.ltd",
                MembershipType = 3, // to do make this not hardcoded for ios
                RobuxBalance = user.Robux,
                AgeBracket = 0,
                Roles = new string[] { },
                EmailNotificationEnabled = false,
                PasswordNotifcationEnabled = false,
            };
        }

        [HttpGet("v1/locales/user-localization-locus-supported-locales")]
        public IActionResult GetClientLocales()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Json", "locale.json");
            string json = System.IO.File.ReadAllText(path);

            return Content(json, "application/json");
        }
    }
}
