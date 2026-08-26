using origami.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public interface IRenderRepository
    {
        Task<Render?> GetUserRenderAsync(long userId, string type);
        Task<Render?> GetAssetRenderAsync(long assetId, string type);
        Task AddRenderAsync(Render render);
        Task RemoveAssetRenderAsync(long assetId);
        Task RemoveUserRenderAsync(long assetId);
    }
}
