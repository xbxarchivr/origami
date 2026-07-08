using origami.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public interface ITokenRepository
    {
        Task<Token?> GetTokenAsync(string roblosecurity);
    }
}
