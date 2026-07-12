using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using origami.Domain.Entities;

namespace origami.Infrastructure.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> UsernameExistsAsync(string username);
        Task AddUserAsync(User user);
        Task AddTokenAsync(Token token);
        Task<User?> GetByUserIdAsync(long userId);
        Task AddJoinTokenAsync(JoinToken joinToken);
        Task RemoveJoinTokenAsync(JoinToken joinToken);
        Task<JoinToken?> GetJoinToken(string tempToken);
    }
}
