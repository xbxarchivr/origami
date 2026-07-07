using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using origami.Models;
using System.Security.Cryptography;
using System.Runtime.InteropServices.Marshalling;

namespace origami.Helpers
{
    public class DbHelper
    {
        private readonly AppDbContext _db;
        const string allowedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";

        public DbHelper(AppDbContext db)
        {
            _db = db;
        }

        public async Task<dynamic> AddUser(string username, string password)
        {
            if (!await CheckUsername(username)) return false;
            string roblosecurity = RandomNumberGenerator.GetString(allowedChars, 25);
            string hashed = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Username = username,
                Password = hashed,
                ROBLOSECURITY = roblosecurity
            };

            _db.users.Add(newUser);
            await _db.SaveChangesAsync();

            return true;
        }

        public async Task<dynamic> CheckUsername(string username)
        {
            if (username.Length < 3) return false;

            return !await _db.users.AnyAsync(u => u.Username == username);
        }

        public async Task<dynamic> Login(string username, string password)
        {
            string hashed = BCrypt.Net.BCrypt.HashPassword(password);
            var user = await _db.users
               .AsNoTracking()
               .FirstOrDefaultAsync(u => u.Username == username && u.Password == hashed);
            if (user is null) return null;
            return user.ROBLOSECURITY;
        }
    }
}
