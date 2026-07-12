using Microsoft.AspNetCore.Mvc;
using origami.Helpers;

namespace origami.Controllers.Game
{
    [ApiController]
    [Route("")]
    public class assetController : Controller
    {
        [HttpGet("v1/asset")]
        [HttpGet("asset")]
        public async Task<dynamic> assetRedirect(long? id)
        {
            return Redirect($"https://assetdelivery.roblox.com/v1/asset?id={id}");
        }

        [HttpGet("asset-thumbnail/json")]
        public async Task<dynamic> jsonThumbnail()
        {
            return new
            {
                Url = "https://09172019.xyz/example.png",
                Final = true,
                SubstitutionType = 0
            };
        }

        [HttpGet("Thumbs/GameIcon.ashx")]
        public async Task<dynamic> iconRedirect(long? id)
        {
            return Redirect("https://09172019.xyz/example.png");
        }
    }
}
