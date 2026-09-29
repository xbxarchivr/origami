using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using origami.Domain.Entities;

namespace origami.Infrastructure.Repositories
{
    public interface IAssetRepository
    {
        Task<Asset?> GetAssetFromAssetIdAsync(long assetId);
        Task<List<Asset>> GetAssetsFromAssetTypeAsync(int assetType);
        Task AddAssetAsync(Asset asset);
        Task RemoveAssetAsync(long assetId);
        Task UpdateAssetAsync(Asset asset);
    }
}
