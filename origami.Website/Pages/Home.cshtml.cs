using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using origami.Domain.Dto;
using System.Security.Claims;

namespace origami.Pages
{
    public class HomeModel : PageModel
    {
        public bool Theme { get; set; }
        public IActionResult OnGet()
        {
            if (User.Identity?.IsAuthenticated == false)
            {
                return Redirect("/");
            }
            long userId = long.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            return Page();
        }
    }
}
