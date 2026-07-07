using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace origami.Controllers.Game
{
    [ApiController]
    [Route("v1")]
    public class charController : Controller
    {
        [HttpGet("avatar-fetch")]
        [Authorize()]
        public async Task<dynamic> characterFetch()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // this endpoint returns JSON
            string resolvedAvatarType = "R6";

            var bodyColors = new
            {
                headColorId = 194,
                leftArmColorId = 23,
                leftLegColorId = 194,
                rightArmColorId = 194,
                rightLegColorId = 102,
                torsoColorId = 102
            };

            var assetId = new
            {
                assetId = 138932314,
                assetTypeId = 8
            };

            var assetId2 = new
            {
                assetId = 74750362130070,
                assetTypeId = 17
            };

            var assetAndAssetTypeIds = new List<dynamic>(); // rn no asset shit
            assetAndAssetTypeIds.Add(assetId);
            var equippedGearVersionIds = new List<long>();
            var backpackGearVersionIds = new List<long>();
            var animationAssetIds = new List<long>();

            var scales = new
            {
                height = 1,
                width = 1,
                head = 1,
                depth = 1,
                proportion = 0,
                bodyType = 0
            };

            var emotes = new List<long>();

            return new
            {
                resolvedAvatarType, 
                assetAndAssetTypeIds,
                equippedGearVersionIds,
                backpackGearVersionIds,
                animationAssetIds,
                bodyColors,
                scales,
                emotes
            };
        }
    }
}
