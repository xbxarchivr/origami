using Microsoft.EntityFrameworkCore;
using origami.Models;

namespace origami.Helpers
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> users => Set<User>();
    }
}