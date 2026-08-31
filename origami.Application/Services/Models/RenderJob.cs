using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Application.Services.Models
{
    public class RenderJob
    {
        public long? AssetId { get; init; }
        public long? UserId { get; init; }
        public ThumbnailCommandType Type { get; init; }
        public JobState State { get; set; } = JobState.Queued;
    }
}
