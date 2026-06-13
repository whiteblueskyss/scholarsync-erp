using Microsoft.EntityFrameworkCore;

namespace ScholarSync.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<DbTestConnection> TestConnections { get; set; }
    }

    // Temporary class just to test the database initialization
    public class DbTestConnection
    {
        public int Id { get; set; }
        public string Status { get; set; } = "Connected Successfully!";
    }
}