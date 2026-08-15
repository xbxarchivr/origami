using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace origami.Controllers.Game
{
    [Route("v1/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        [HttpGet("application")]
        public IActionResult GetClientFastFlags()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Json", "application.json");
            string json = System.IO.File.ReadAllText(path);

            return Content(json, "application/json");
        }
    }
}
