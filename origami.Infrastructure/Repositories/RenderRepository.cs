using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using origami.Domain.Entities;
using origami.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public class RenderRepository : IRenderRepository
    {
        private readonly AppDbContext _db;
        private HybridCache _cache;

        public RenderRepository(AppDbContext db, HybridCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public Task<Render?> GetAssetRenderAsync(long assetId, string type) =>
           _db.renders
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.AssetId == assetId && u.Type == type);

        public Task<Render?> GetUserRenderAsync(long userId, string type) =>
           _db.renders
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId && u.Type == type);

        public async Task AddRenderAsync(Render render)
        {
            _db.renders.Add(render);
            await _db.SaveChangesAsync();
        }

        public async Task RemoveAssetRenderAsync(long assetId)
        {
            var renders = await _db.renders
                .Where(u => u.AssetId == assetId)
                .ToListAsync();
            if (renders.Any())
            {
                _db.renders.RemoveRange(renders);
                await _db.SaveChangesAsync();
            }
        }
        public async Task RemoveUserRenderAsync(long userId)
        {
            var renders = await _db.renders
                .Where(u => u.UserId == userId)
                .ToListAsync();
            if (renders.Any())
            {
                _db.renders.RemoveRange(renders);
                await _db.SaveChangesAsync();
            }
        }
    }
}
