using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace Origami.Controllers.Web
{
	[ApiController]
	[Route("/about/")]
	public class ServerInfo : Controller
	{
		[HttpGet("server_info")]
		public string GetServerInfo()
		{
			return $"Hello origami @ {Request.Host}";
		}
	}
}