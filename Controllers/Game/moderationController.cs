using Microsoft.AspNetCore.Mvc;

namespace origami.Controllers.Game
{
    [Route("[controller]")]
    [ApiController]
    public class moderationController : ControllerBase
    {
        [HttpPost("v2/filtertext")]
        public async Task<dynamic> filterText([FromForm] IFormCollection form)
        {
            string text = form["text"].ToString();
            return new
            {
                success = true,
                message = text,
                data = new
                {
                    AgeUnder13 = text,
                    Age13OrOver = text
                }
            };
        }
    }
}
