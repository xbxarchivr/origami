using origami.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public interface ITokenRepository
    {
        Task<Token?> GetTokenAsync(string roblosecurity);
        Task RemoveTokenAsync(string roblosecurity);
        Task AddTokenAsync(Token token);
        Task AddJoinTokenAsync(string tempToken, string ROBLOSECURITY, CancellationToken token = default);
        Task RemoveJoinTokenAsync(string tempToken);
        Task<Token?> GetJoinToken(string tempToken, CancellationToken token = default);
    }
}
