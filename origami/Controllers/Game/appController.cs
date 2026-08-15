using Microsoft.AspNetCore.Mvc;

namespace origami.Controllers.Game
{

    [Route("/")]
    [ApiController]
    public class AppController : Controller
    {
        [HttpPost("/device/initialize")]
        [HttpGet("/device/initialize")]
        public ActionResult<dynamic> InitDevice()
        {
            return new
            {
                browserTrackerId = 1234567890,
                appDeviceIdentifier = "",
            };
        }
    }
}
