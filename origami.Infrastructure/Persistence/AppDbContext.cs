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
        public DbSet<Render> renders => Set<Render>();
        public DbSet<Asset> assets => Set<Asset>();
        public DbSet<AssetVersion> assets_versions => Set<AssetVersion>();
    }
}