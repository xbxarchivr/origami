using origami.Application.Services.Models;
using origami.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Application.Services
{
    public interface IRenderService
    {
        IReadOnlyDictionary<string, RenderJob> Jobs { get; }
        Task<Render?> GetUserRenderOrQueueAsync(long userId, ThumbnailCommandType type);
        Task AddUserRenderAsync(long userId, string type, string base64);
        bool TryRemoveRenderFromQueue(string jobId);
        bool TryUpdateRender(string jobId, RenderJob newDetails, RenderJob oldDetails);
        //Task RemoveRenderAsync(long assetId);
    }
}
