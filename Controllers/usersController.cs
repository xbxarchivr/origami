using Microsoft.AspNetCore.Mvc;

namespace origami.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class usersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public usersController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_db.users.ToList());
        }
    }
}