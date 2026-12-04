using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Gympro.Persistence;

public class GymProDbContextFactory : IDesignTimeDbContextFactory<GymProDbContext>
{
    public GymProDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GymProDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=GymPro;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new GymProDbContext(options);
    }
}