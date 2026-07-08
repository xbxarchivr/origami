using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using origami.Domain.Entities;
using origami.Infrastructure.Repositories;

namespace origami.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;
        private readonly ITokenRepository _tokens;
        private const string AllowedChars = "ABCDEF0123456789";

        public UserService(IUserRepository users, ITokenRepository tokens)
        {
            _users = users;
            _tokens = tokens;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            if (!await IsUsernameAvailableAsync(username)) return false;

            await _users.AddUserAsync(new User
            {
                Username = username,
                Password = BCrypt.Net.BCrypt.HashPassword(password),
                JoinDate = DateTime.UtcNow
            });
            return true;
        }

        public async Task<bool> IsUsernameAvailableAsync(string username)
        {
            if (username.Length < 3) return false;
            return !await _users.UsernameExistsAsync(username);
        }

        public async Task<string?> LoginAsync(string username, string password)
        {
            var user = await _users.GetByUsernameAsync(username);
            if (user is null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return null;

            var roblosecurity = RandomNumberGenerator.GetString(AllowedChars, 584);
            await _users.AddTokenAsync(new Token
            {
                UserId = user.UserId,
                ROBLOSECURITY = roblosecurity
            });
            return roblosecurity;
        }
        public async Task<User?> AuthenticateTokenAsync(string token)
        {
            var tokenDb = await _tokens.GetTokenAsync(token);
            if (tokenDb is null) return null;
            return await _users.GetByUserIdAsync(tokenDb.UserId);
        }
    }
}
