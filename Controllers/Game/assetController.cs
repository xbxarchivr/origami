using Microsoft.AspNetCore.Mvc;
using origami.Application.Services;
using origami.Helpers;

namespace origami.Controllers.Game
{
    [ApiController]
    [Route("")]
    public class assetController : Controller
    {
        private readonly IUserService _dbHelper;

        public assetController(IUserService dbHelper)
        {
            _dbHelper = dbHelper;
        }

        [HttpGet("v1/asset")]
        [HttpGet("asset")]
        public async Task<dynamic> assetRedirect(long? id)
        {
            await _dbHelper.RegisterAsync("icscata", "test");
            if (await _dbHelper.LoginAsync("icscata", "test") is null)
            {
                return Ok("no");
            }
            return Ok("test");
        }

        [HttpGet("asset-thumbnail/json")]
        public async Task<dynamic> jsonThumbnail()
        {
            return new
            {
                Url = "https://03212016.xyz/example.png",
                Final = true,
                SubstitutionType = 0
            };
        }

        [HttpGet("Thumbs/GameIcon.ashx")]
        public async Task<dynamic> iconRedirect(long? id)
        {
            return Redirect("https://03212016.xyz/example.png");
        }
    }
}
