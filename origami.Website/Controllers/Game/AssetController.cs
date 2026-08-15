using Microsoft.AspNetCore.Mvc;
using origami.Application.Services;
using origami.Helpers;

namespace origami.Controllers.Game
{
    [ApiController]
    [Route("")]
    public class AssetController : Controller
    {
        private readonly IAssetService _assetService;

        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }
        [HttpGet("v1/asset")]
        [HttpGet("asset")]
        public async Task<dynamic> AssetRedirect(long id)
        {
            string? url = await _assetService.GetAssetFromId(id);
            if (url is null) return NotFound();
            return Redirect(url);
        }

        [HttpGet("asset-thumbnail/json")]
        public async Task<dynamic> JsonThumbnail()
        {
            return new
            {
                Url = "https://09172019.xyz/example.png",
                Final = true,
                SubstitutionType = 0
            };
        }

        [HttpGet("Thumbs/GameIcon.ashx")]
        public async Task<dynamic> IconRedirect(long? id)
        {
            return Redirect("https://09172019.xyz/example.png");
        }
    }
}
