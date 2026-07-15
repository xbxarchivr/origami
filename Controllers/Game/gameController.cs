using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;
using origami.Application.Services;
using origami.Helpers;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;

namespace origami.Controllers.Game
{
    [Route("/")]
    [ApiController]
    public class gameController : ControllerBase
    {
        private readonly IUserService _userService;

        public gameController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("game/GetCurrentUser.ashx")]
        [Authorize]
        public IActionResult getCurrentUser()
        {
            return Ok(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        [HttpPost("game/validate-machine")]
        public IActionResult validate()
        {
            return Ok("true");
        }

        [HttpGet("generate-join-ticket")]
        [Authorize]
        public async Task<dynamic> joinTicket()
        {
            string? cookie = Request.Cookies[".ROBLOSECURITY"];
            if (cookie == null) return "";
            var userid = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            string tempToken = await _userService.AddJoinTokenAsync(cookie, userid);
            return tempToken;
        }

        [HttpPost("Login/Negotiate.ashx")]
        [HttpGet("Login/Negotiate.ashx")]
        public async Task<dynamic> negotiate(string suggest)
        {
            string roblosecurity = await _userService.GetRoblosecurityFromJoinTokenAsync(suggest);
            if (roblosecurity == "") roblosecurity = suggest;
            Response.Cookies.Append(
                ".ROBLOSECURITY",
                roblosecurity,
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Domain = ".09172019.xyz"
                });
            return Ok("");
        }

        [HttpGet("Game/PlaceLauncher.ashx")]
        [HttpPost("Game/PlaceLauncher.ashx")]
        [Authorize]
        public async Task<dynamic> placeLauncher()
        {
            long userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var placeLauncher = new
            {
                jobId = "00000000-0000-0000-0000-000000000000",
                status = 2,
                joinScriptUrl = $"https://09172019.xyz/Game/Join.ashx",
                authenticationUrl = "https://09172019.xyz/Login/Negotiate.ashx",
                authenticationTicket = "bogusbinted", // generate random one in future, we dont want roblosecurity here -- dont forget !!!!!!!!!!
                message = "bugusbinted"
            };

            return placeLauncher;
        }

        [HttpGet("Game/Join.ashx")]
        [HttpPost("Game/Join.ashx")]
        [Authorize]
        public async Task<dynamic> join()
        {
            long userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            string username = User.FindFirstValue(ClaimTypes.Name);
            string clientTicket = ClientTicket.GenerateClientTicket(userId, username, "00000000-0000-0000-0000-000000000000");
            var join = new
            {
                ClientPort = 0,
                MachineAddress = "57.129.106.133",
                ServerPort = 3459,
                PingUrl = "",
                PingInterval = 120,
                UserName = username,
                SeleniumTestMode = false,
                UserId = userId,
                RobloxLocale = "en_us",
                GameLocale = "en_us",
                SuperSafeChat = true,
                CharacterAppearence = $"https://09172019.xyz/v1/avatar-fetch/?userId={userId}",
                ClientTicket = clientTicket,
                NewClientTicket = clientTicket,
                GameId = "00000000-0000-0000-0000-000000000000",
                PlaceId = 1818,
                MeasurementUrl = "",
                WaitingForCharacterGuid = "be4c6b4b-ca6b-42aa-85a6-30ef66f506c7",
                BaseUrl = "http://09172019.xyz",
                ChatStyle = "Classic",
                VendorId = 0,
                ScreenShotInfo = "",
                VideoInfo = "<?xml version=\"1.0\"?><entry xmlns=\"http://www.w3.org/2005/Atom\" xmlns:media=\"http://search.yahoo.com/mrss/\" xmlns:yt=\"http://gdata.youtube.com/schemas/2007\"><media:group><media:title type=\"plain\"><![CDATA[ROBLOX Place]]></media:title><media:description type=\"plain\"><![CDATA[ For more games visit http://www.roblox.com]]></media:description><media:category scheme=\"http://gdata.youtube.com/schemas/2007/categories.cat\">Games</media:category><media:keywords>ROBLOX, video, free game, online virtual world</media:keywords></media:group></entry>",
                CreatorId = 0,
                CreatorTypeEnum = "User",
                MembershipType = "None",
                AccountAge = 0,
                CookieStoreFirstTimePlayKey = "rbx_evt_ftp",
                CookieStoreFiveMinutePlayKey = "rbx_evt_fmp",
                CookieStoreEnabled = true,
                IsRobloxPlace = false,
                GenerateTeleportJoin = false,
                IsUnknownOrUnder13 = false,
                SessionId = "",
                AnalyticsSessionId = "864b8164-fada-41e1-a4ed-9d398f38b63a",
                DataCenterId = 0,
                UniverseId = 0,
                BrowserTrackerId = 44392724813L,
                UsePortraitMode = false,
                FollowUserId = userId,
                characterAppearanceId = 0,
                CountryCode = "US"

            };

            return Content(
                Signing.SignJson(join),
                "text/plain"
            );
        }

        [HttpGet("universes/validate-place-join")]
        public async Task<dynamic> returnbogus()
        {
            return Ok("true");
        }

        [HttpPost("presence/register-game-presence")]
        public async Task<dynamic> returnbogus2()
        {
            return Ok("");
        }

        [HttpGet("v1.1/game-start-info/")]
        public async Task<dynamic> returnInfo()
        {
            return new
            {
                gameAvatarType = "UserChoice",
                allowCustomAnimations = "True",
                universeAvatarCollisionType = "OuterBox",
                universeAvatarBodyType = "Standard",
                jointPositioningType = "ArtistIntent",
                message = "",
                universeAvatarMinScales = new
                {
                    height = 0.9,
                    width = 0.7,
                    head = 0.95,
                    depth = 0,
                    proportion = 0,
                    bodyType = 0
                },
                universeAvatarMaxScales = new
                {
                    height = 1.05,
                    width = 1,
                    head = 1,
                    depth = 0,
                    proportion = 0,
                    bodyType = 0
                },
                universeAvatarAssetOverrides = new object[] { },
                moderationStatus = (object)null
            };
        }

        [HttpGet("game/players/{id}")]
        public async Task<dynamic> whitelistChat()
        {
            return new
            {
                ChatFilter = "whitelist"
            };
        }
    }
}
