using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using origami.Application.Services;
using origami.Application.Services.Models;
using origami.Models;
using System.Buffers.Text;
using System.Collections.Concurrent;
using static System.Reflection.Metadata.BlobBuilder;

namespace origami.Website.Controllers
{
    [ApiController]
    [Route("/v1.0/RCC")]
    public class ThumbnailController : Controller
    {
        private readonly IRenderService _renderService;
        private readonly IConfiguration _config;
        private readonly string _apiKey;
        public ThumbnailController(IRenderService renderService, IConfiguration config)
        {
            _renderService = renderService;
            _config = config;
            _apiKey = _config["Relay:ApiKey"];
        }

        [HttpGet("GetRelayConfiguration")]
        public IActionResult GetRelayConfiguration(string apiKey)
        {
            if (apiKey != _apiKey) return Forbid();
            string path = Path.Combine(AppContext.BaseDirectory, "Json", "thumbnail.json");
            string json = System.IO.File.ReadAllText(path);

            return Content(json, "application/json");
        }

        [HttpPost("RequestWork")]
        public async Task<dynamic> RequestWork(string apiKey)
        {
            if (apiKey != _apiKey) return Forbid();
            foreach (var job in _renderService.Jobs)
            {
                if (job.Value.State != JobState.Queued) continue;
                var processing = new RenderJob
                {
                    AssetId = job.Value.AssetId,
                    UserId = job.Value.UserId,
                    Type = job.Value.Type,
                    State = JobState.Processing
                };
                if (_renderService.TryUpdateRender(job.Key, processing, job.Value)) //claimed it
                {
                    return new
                    {
                        Id = job.Key,
                        Arguments = processing.Type.GetArgument((long)(processing.AssetId ?? processing.UserId)),
                        CommandType = processing.Type,
                        RccJobLeaseDurationPerThumbnailType = TimeSpan.FromSeconds(30)
                    };
                }
            }
            return Ok();
        }

        [HttpPost("SubmitWork")]
        public async Task<dynamic> SubmitWork([FromBody] SubmitWorkRequest data, string apiKey)
        {
            if (apiKey != _apiKey) return Forbid();
            if (!_renderService.Jobs.TryGetValue(data.Id, out var job)) return Ok();
            if (job.State != JobState.Processing) return Ok();
            await _renderService.AddUserRenderAsync(
                job.UserId!.Value,
                job.Type.ToString(),
                data.Base64EncodedThumbnailData);

            _renderService.TryRemoveRenderFromQueue(data.Id);
            return Ok();
        }

        [HttpGet("SubmitRelayState")]
        [HttpPost("SubmitRelayState")]
        public IActionResult SubmitRelayState()
        {
            return Ok(); 
        }

        [HttpGet("bogusbinted")]
        public async Task<IActionResult> bogusbinted()
        {
            for (int i = 1; i <= 100; i++) await _renderService.GetUserRenderOrQueueAsync(i, ThumbnailCommandType.Closeup);
            return Ok();
        }
    }
}
