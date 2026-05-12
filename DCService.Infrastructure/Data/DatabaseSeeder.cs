using DCService.Application.Abstractions;
using DCService.Domain.Entities;
using DCService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace DCService.Infrastructure.Data;

/// <summary>
/// EF üzerinden idempotent seed. Tablo boşsa örnek kullanıcılar eklenir (domain entity kullanılır).
/// </summary>
public sealed class DatabaseSeeder : IDatabaseSeeder
{
    private readonly DcServiceDbContext _dbContext;

    public DatabaseSeeder(DcServiceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _dbContext.Users.AnyAsync(cancellationToken))
            return;

        var utc = DateTime.UtcNow;
        var password = HashPassword("Seed123!");

        var users = new User[]
        {
            new()
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                FirtName = "Seed",
                LastName = "Admin",
                Email = "admin@seed.local",
                PasswordHash = password,
                CreatedAt = utc
            },
            new()
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                FirtName = "Seed",
                LastName = "Demo",
                Email = "demo@seed.local",
                PasswordHash = password,
                CreatedAt = utc
            }
        };

        await _dbContext.Users.AddRangeAsync(users, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>CreateUserCommandHandler ile aynı PBKDF2 formatı.</summary>
    private static string HashPassword(string password, int iterations = 100_000)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[16];
        rng.GetBytes(salt);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);

        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
}
