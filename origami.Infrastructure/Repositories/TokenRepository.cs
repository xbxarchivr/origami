using System;
using System.Collections.Generic;
using System.Text;
using origami.Domain.Entities;
using origami.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace origami.Infrastructure.Repositories
{
    public class TokenRepository : ITokenRepository
    {
        private readonly AppDbContext _db;

        public TokenRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Token?> GetTokenAsync(string roblosecurity) =>
            _db.tokens
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.ROBLOSECURITY == roblosecurity);
    }
}
