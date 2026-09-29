using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using Microsoft.Extensions.Caching.Hybrid;
using origami.Domain.Dto;
using origami.Domain.Entities;
using origami.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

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

        private UserDto UserDto(User user)
        {
            return new UserDto
            {
                UserId = user.UserId,
                Username = user.Username,
                Description = user.Description,
                IsAdmin = user.IsAdmin == 1,
                JoinDate = user.JoinDate,
                IsBanned = user.IsBanned == 1,
                InJobId = user.InJobId,
                Robux = user.Robux,
                Status = user.Status,
                DarkMode = user.DarkMode == 1,
                LegacyUserId = user.LegacyUserId
            };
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

        public async Task<Token?> LoginAsync(string username, string password)
        {
            var user = await _users.GetByUsernameAsync(username);
            if (user is null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return null;

            var roblosecurity = RandomNumberGenerator.GetString(AllowedChars, 584);
            var token = new Token
            {
                UserId = user.UserId,
                ROBLOSECURITY = roblosecurity
            };
            await _tokens.AddTokenAsync(token);
            return token;
        }
        public async Task<UserDto?> AuthenticateTokenAsync(string token)
        {
            var tokenDb = await _tokens.GetTokenAsync(token);
            if (tokenDb is null) return null;
            var user = await _users.GetByUserIdAsync(tokenDb.UserId);
            if (user is null) return null;
            return UserDto(user);
        }

        public async Task<string> AddJoinTokenAsync(string ROBLOSECURITY)
        {
            var tempToken = RandomNumberGenerator.GetString(AllowedChars, 132);
            await _tokens.AddJoinTokenAsync(tempToken, ROBLOSECURITY);
            return tempToken;
        }
        public async Task<string> GetRoblosecurityFromJoinTokenAsync(string tempToken)
        {
            Token? token = await _tokens.GetJoinToken(tempToken);
            if (token is null) return "";
            string roblosecurity = token.ROBLOSECURITY;
            await _tokens.RemoveJoinTokenAsync(tempToken);
            return roblosecurity;
        }

        public async Task<UserDto?> GetUserFromUserIdAsync(long userId)
        {
            var user = await _users.GetByUserIdAsync(userId);
            if (user is null) return null;
            return UserDto(user);
        }

        public async Task RemoveTokenAsync(string ROBLOSECURITY) => await _tokens.RemoveTokenAsync(ROBLOSECURITY);
    }
}
