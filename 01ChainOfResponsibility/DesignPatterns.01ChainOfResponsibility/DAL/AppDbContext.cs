using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DesignPatterns._01ChainOfResponsibility.DAL
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var configuration = new ConfigurationBuilder()
                    .AddUserSecrets<AppDbContext>()
                    .Build();

                var connectionString = configuration.GetConnectionString("DefaultConnection");

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        public DbSet<MockTransactionGodEntity> MockTransactionGodEntities { get; set; }
    }
}
