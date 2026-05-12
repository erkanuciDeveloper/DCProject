using DCService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DCService.Infrastructure.Data;

/// <summary>
/// Design-time DbContext (dotnet ef migrations). Çalışma zamanı appsettings kullanır.
/// </summary>
public sealed class DcServiceDbContextFactory : IDesignTimeDbContextFactory<DcServiceDbContext>
{
    public DcServiceDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DcServiceDbContext>()
            .UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=DcServiceDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True")
            .Options;

        return new DcServiceDbContext(options);
    }
}
