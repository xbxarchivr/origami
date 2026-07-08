using System;
using System.Collections.Generic;
using System.Text;
using origami.Domain.Entities;

namespace origami.Application.Services
{
    public interface IUserService
    {
        Task<bool> RegisterAsync(string username, string password);
        Task<bool> IsUsernameAvailableAsync(string username);
        Task<string?> LoginAsync(string username, string password);
        Task<User?> AuthenticateTokenAsync(string roblosecurity);
    }
}
