using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace origami.Controllers.Game
{
    [Route("")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        [HttpGet("v1/[controller]/application")]
        [HttpGet("v2/[controller]/secured-settings/ThumbnailArbiter")]
        public IActionResult GetClientFastFlags()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Json", "application.json");
            string json = System.IO.File.ReadAllText(path);

            return Content(json, "application/json");
        }
    }
}
