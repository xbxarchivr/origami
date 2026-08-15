using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace origami.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MarketplaceController : ControllerBase
    {
        [HttpGet("productinfo")]
        public async Task<dynamic> GetAssetInfo(int assetId=1) // why did i default 1??
        {
            return new
            {
                TargetId = 1818,
                ProductType = "User Product",
                AssetId = 1818,
                ProductId = 1305046,
                Name = "Classic: Crossroads",
                Description = "The classic ROBLOX level is back!",
                AssetTypeId = 9,
                Creator = new
                {
                    Id = 1,
                    Name = "ROBLOX",
                    CreatorType = "User",
                    CreatorTargetId = 1
                },
                IconImageAssetId = 607948062,
                Created = DateTime.Parse("2007-05-01T01:07:04.78Z"),
                Updated = DateTime.Parse("2017-09-26T22:43:21.667Z"),
                PriceInRobux = (int?)null,
                PriceInTickets = (int?)null,
                Sales = 0,
                IsNew = false,
                IsForSale = false,
                IsPublicDomain = false,
                IsLimited = false,
                IsLimitedUnique = false,
                Remaining = (int?)null,
                MinimumMembershipLevel = 0,
                ContentRatingTypeId = 0
            };
        }
    }
}
