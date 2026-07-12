using origami.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using origami.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace origami.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<User?> GetByUsernameAsync(string username) =>
            _db.users
               .AsNoTracking()
               .FirstOrDefaultAsync(u => u.Username == username);

        public Task<bool> UsernameExistsAsync(string username) =>
            _db.users.AnyAsync(u => u.Username == username);

        public async Task AddUserAsync(User user)
        {
            _db.users.Add(user);
            await _db.SaveChangesAsync();
        }

        public async Task AddTokenAsync(Token token)
        {
            _db.tokens.Add(token);
            await _db.SaveChangesAsync();
        }

        public Task<User?> GetByUserIdAsync(long userId) =>
           _db.users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);

        public async Task AddJoinTokenAsync(JoinToken joinToken)
        {
            _db.joinTokens.Add(joinToken);
            await _db.SaveChangesAsync();
        }

        public async Task RemoveJoinTokenAsync(JoinToken joinToken)
        {
            _db.joinTokens.Remove(joinToken);
            await _db.SaveChangesAsync();
        }
        public Task<JoinToken?> GetJoinToken(string tempToken) =>
           _db.joinTokens
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.TempToken == tempToken);
    }
}
