using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using origami.Domain.Entities;
using origami.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly AppDbContext _db;
        private HybridCache _cache;

        public TokenRepository(AppDbContext db, HybridCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public Task<Token?> GetTokenAsync(string roblosecurity) =>
            _db.tokens
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.ROBLOSECURITY == roblosecurity);

        public async Task AddTokenAsync(Token token)
        {
            _db.tokens.Add(token);
            await _db.SaveChangesAsync();
        }

        public async Task RemoveTokenAsync(string roblosecurity)
        {
            var token = await _db.tokens
                .FirstOrDefaultAsync(u => u.ROBLOSECURITY == roblosecurity);
            if (token != null)
            {
                _db.tokens.Remove(token);
                await _db.SaveChangesAsync();
            }
        }

        public async Task AddJoinTokenAsync(string tempToken, string roblosecurity, CancellationToken token)
        {
            await _cache.SetAsync(
                tempToken,
                await GetTokenAsync(roblosecurity),
                cancellationToken: token
            );
        }

        public async Task RemoveJoinTokenAsync(string tempToken)
        {
            await _cache.RemoveAsync(tempToken);
        }

        public async Task<Token?> GetJoinToken(string tempToken, CancellationToken token)
        {
            var security = await _cache.GetOrCreateAsync(
               tempToken,
               async cancel => await Task.FromResult<Token>(null!),
               cancellationToken: token
            );
            return security;
        }
    }
}
