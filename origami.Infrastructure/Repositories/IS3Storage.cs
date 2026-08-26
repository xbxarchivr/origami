using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public interface IS3Storage
    {
        Task<string> AddFileToBucketAsync(MemoryStream fileStream);
    }
}
