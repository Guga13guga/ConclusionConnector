using ConclusionConnector.Models;
using Microsoft.EntityFrameworkCore;

namespace ConclusionConnector.Database;

public class ConclusionDbContext : DbContext
{
    public ConclusionDbContext()
    {
        
    }

    public DbSet<Auctions> Auctions { get; set; }

    public DbSet<Car> Cars { get; set; }

    public DbSet<Transport> Transports { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Conclusion;Trusted_Connection=true;TrustServerCertificate=true;");
    }
}
