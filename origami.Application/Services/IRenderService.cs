using origami.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Application.Services
{
    public interface IRenderService
    {
        Task<Render?> GetUserRenderOrQueueAsync(long userId, string type);
        //Task RemoveRenderAsync(long assetId);
    }
}
