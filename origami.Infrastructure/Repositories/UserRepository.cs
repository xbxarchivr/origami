using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using origami.Domain.Dto;
using origami.Domain.Entities;
using origami.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace origami.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        private HybridCache _cache;
        public UserRepository(AppDbContext db, HybridCache cache)
        {
            _db = db;
            _cache = cache;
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

        public Task<User?> GetByUserIdAsync(long userId) =>
           _db.users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);
    }
}
