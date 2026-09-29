using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using origami.Domain.Entities;
using origami.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public class AssetRepository : IAssetRepository
    {
        private readonly AppDbContext _db;

        public AssetRepository(AppDbContext db, HybridCache cache)
        {
            _db = db;
        }

        public Task<Asset?> GetAssetFromAssetIdAsync(long assetId) =>
            _db.assets
               .AsNoTracking()
               .FirstOrDefaultAsync(u => u.AssetId == assetId);

        public Task<List<Asset>> GetAssetsFromAssetTypeAsync(int assetType) =>
            _db.assets
               .Where(r => r.Type == assetType)
               .ToListAsync();

        public async Task AddAssetAsync(Asset asset)
        {
            _db.assets.Add(asset);
            await _db.SaveChangesAsync();
        }

        public async Task RemoveAssetAsync(long assetId)
        {
            var asset = await _db.assets
                .FirstOrDefaultAsync(u => u.AssetId == assetId);

            if (asset != null)
            {
                _db.assets.Remove(asset);
                await _db.SaveChangesAsync();
            }
        }

        public async Task UpdateAssetAsync(Asset asset)
        {
            _db.assets.Update(asset);
            await _db.SaveChangesAsync();
        }
    }
}
