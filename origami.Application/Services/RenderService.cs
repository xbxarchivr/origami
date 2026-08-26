// CANCER ALERT CANCER ALERT
// please refactor this code as soon as possible this is total shit

using Microsoft.Extensions.DependencyInjection;
using origami.Domain.Entities;
using origami.Infrastructure.Repositories;
using Roblox.Grid.Rcc;
using Roblox.RccServiceArbiter; // this is total trash please we need to like idk make this better
using System.Collections.Concurrent;
using System.ServiceModel;

namespace origami.Application.Services
{
    public class RenderService : IRenderService
    {
        private readonly IRenderRepository _renders;
        private readonly IArbiter _arbiter;
        private readonly IS3Storage _storage;
        private readonly IServiceScopeFactory _scopeFactory;

        private static readonly ConcurrentDictionary<(long userId, string type), byte> _inFlight = new();

        public RenderService(IRenderRepository renders, IS3Storage storage, IServiceScopeFactory scopeFactory)
        {
            _renders = renders;
            _storage = storage;
            _scopeFactory = scopeFactory;
            var binding = new BasicHttpBinding{};

            var endpoint = new EndpointAddress("http://localhost:64989/"); // PLEASE PLEASE REFACTOR THIS, THIS IS ONLY TEMPORARY
            var factory = new ChannelFactory<IArbiter>(binding, endpoint);

            _arbiter = factory.CreateChannel();
        }
        private async Task StartUserRender(long userId, string type, IRenderRepository renders)
        {
            var job = new Job
            {
                id = Guid.NewGuid().ToString(),
                category = 0,
                expirationInSeconds = 60
            };

            var script = new ScriptExecution
            {
                name = "Hello",
                script = "{\"Mode\":\"Thumbnail\",\"Settings\":{\"Type\":\"Closeup\",\"Arguments\":[\"https://origami.fyi\",\"https://origami.fyi/v1/avatar-fetch\",\"PNG\",250,250,true,30,100,0,0]},\"Arguments\":{}}"
            };

            LuaValue[] result = _arbiter.BatchJobEx(job, script);
            if (result != null && result.Length > 0)
            {
                var value = result[0];
                var imageBytes = Convert.FromBase64String(value.value);
                var ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                string location = await _storage.AddFileToBucketAsync(ms);
                var render = new Render
                {
                    UserId = userId,
                    Type = type,
                    Url = location
                };
                await renders.AddRenderAsync(render);
            }

        }
        public async Task<Render?> GetUserRenderOrQueueAsync(long userId, string type)
        {
            Render? render = await _renders.GetUserRenderAsync(userId, type);
            if (render is null)
            {
                var key = (userId, type);
                if (_inFlight.TryAdd(key, 0))
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            using var scope = _scopeFactory.CreateScope();

                            var repository = scope.ServiceProvider
                                .GetRequiredService<IRenderRepository>();

                            await StartUserRender(userId, type, repository);
                        }
                        finally
                        {
                            _inFlight.TryRemove(key, out _);
                        }
                    });
                }
            }
            return render;
        }
    }
}
