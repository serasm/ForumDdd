using Forum.Domain.User;
using Forum.Infrastructure.Processing.ExternalServicesCommands;
using Forum.Infrastructure.Processing.InternalCommands;
using Microsoft.EntityFrameworkCore;

namespace Forum.Infrastructure.Database
{
    public class UsersContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<InternalCommand> InternalCommands { get; set; }
        public DbSet<ExternalServicesMessage> ExternalServicesMessages { get; set; }

        public UsersContext() : base() {}

        public UsersContext(DbContextOptions<UsersContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UsersContext).Assembly);
        }
    }
}
