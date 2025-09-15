using Microsoft.EntityFrameworkCore;
using OpenFinance_AuthTokenPersistenceApi.Models;

namespace OpenFinance_AuthTokenPersistenceApi.Data
{
    public class OpenFinance_AuthTokenPersistenceApiContext(DbContextOptions<OpenFinance_AuthTokenPersistenceApiContext> options) : DbContext(options)
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole())).EnableSensitiveDataLogging(false);
            optionsBuilder.EnableDetailedErrors(false);
        }

        public DbSet<PersistedGrant>? PersistedGrants { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PersistedGrant>().ToTable("SCAPersistedGrants");
            modelBuilder.Entity<PersistedGrant>().HasKey(x => x.Key);
        }
    }
}
