using DCService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DCService.Infrastructure.Data;

/// <summary>
/// Design-time DbContext (dotnet ef migrations). Windows: LocalDB; diğer: SQLite dosyası.
/// </summary>
public sealed class DcServiceDbContextFactory : IDesignTimeDbContextFactory<DcServiceDbContext>
{
    public DcServiceDbContext CreateDbContext(string[] args)
    {
        if (OperatingSystem.IsWindows())
        {
            var options = new DbContextOptionsBuilder<DcServiceDbContext>()
                .UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=DcServiceDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True")
                .Options;

            return new DcServiceDbContext(options);
        }

        var tempDir = Path.Combine(Path.GetTempPath(), "DcServiceEfDesign");
        Directory.CreateDirectory(tempDir);
        var sqlitePath = Path.Combine(tempDir, "design.db");

        var sqliteOptions = new DbContextOptionsBuilder<DcServiceDbContext>()
            .UseSqlite($"Data Source={sqlitePath}")
            .Options;

        return new DcServiceDbContext(sqliteOptions);
    }
}
