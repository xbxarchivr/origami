using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace origami.Controllers.Game
{
    [ApiController]
    [Route("v1")]
    public class CharController : Controller
    {
        [HttpGet("avatar-fetch")]
        public async Task<dynamic> CharacterFetch(long userId = 1)
        {
            // this endpoint returns JSON
            string resolvedAvatarType = "R6";

            var bodyColors = new
            {
                HeadColor = 194,
                LeftArmColor = 23,
                LeftLegColor = 194,
                RightArmColor = 194,
                RightLegColor = 102,
                TorsoColor = 102
            };

            var assetId = new
            {
                assetId = 48545806,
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
