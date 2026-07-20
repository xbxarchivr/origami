using System;
using System.Collections.Generic;
using System.Text;
using origami.Domain.Entities;
using origami.Domain.Dto;

namespace origami.Application.Services
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(string username, string password);
        Task<bool> IsUsernameAvailableAsync(string username);
        Task<Token?> LoginAsync(string username, string password);
        Task<UserDto?> AuthenticateTokenAsync(string roblosecurity);
        Task<int> GetRobuxFromUserIdAsync(long userId);
        Task<long?> GetUserIdFromUsernameAsync(string username);
        Task<string> AddJoinTokenAsync(string ROBLOSECURITY);
        Task<string> GetRoblosecurityFromJoinTokenAsync(string tempToken);
        Task<string?> GetUsernameFromUserIdAsync(long userId);
    }
}
