using Microsoft.Extensions.DependencyInjection;
using origami.Application.Services.Models;
using origami.Domain.Entities;
using origami.Infrastructure.Repositories;
using System.Collections.Concurrent;
using System.ServiceModel;
using System.Text.Json;

namespace origami.Application.Services
{
    public class RenderService : IRenderService
    {
        private readonly IRenderRepository _renders;
        private readonly IS3Storage _storage;

        private static readonly ConcurrentDictionary<string, RenderJob> _jobs = new();
        public IReadOnlyDictionary<string, RenderJob> Jobs => _jobs;

        public RenderService(IRenderRepository renders, IS3Storage storage)
        {
            _renders = renders;
            _storage = storage;
        }
        public async Task<Render?> GetUserRenderOrQueueAsync(long userId, ThumbnailCommandType type)
        {
            Render? render = await _renders.GetUserRenderAsync(userId, type.ToString());
            if (render is null)
            {
                bool exists = _jobs.Values.Any(x =>
                    x.UserId == userId &&
                    x.Type == type);
                if (exists) return render;
                string jobId = Guid.NewGuid().ToString();
                var key = new RenderJob { UserId = userId, Type = type };
                _jobs.TryAdd(jobId, key);
            }
            return render;
        }

        public async Task AddUserRenderAsync(long userId, string type, string base64)
        {
            var imageBytes = Convert.FromBase64String(base64);
            var ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            string location = await _storage.AddFileToBucketAsync(ms);
            var render = new Render {
                UserId = userId,
                Type = type,
                Url = location
            };
            await _renders.AddRenderAsync(render);
        }

        public bool TryRemoveRenderFromQueue(string jobId)
        {
            return _jobs.TryRemove(jobId, out _);
        }

        public bool TryUpdateRender(string jobId, RenderJob newDetails, RenderJob oldDetails)
        {
            return _jobs.TryUpdate(jobId, newDetails, oldDetails);
        }
    }
}
