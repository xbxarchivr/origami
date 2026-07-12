using Microsoft.EntityFrameworkCore;
using origami.Domain.Entities;

namespace origami.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> users => Set<User>();
        public DbSet<Token> tokens => Set<Token>();
        public DbSet<JoinToken> joinTokens => Set<JoinToken>();
    }
}