using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Application.Services
{
    public interface IAssetService
    {
        Task<string?> GetAssetFromId(long id, CancellationToken token = default);
    }
}
