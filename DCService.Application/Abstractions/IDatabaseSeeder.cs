namespace DCService.Application.Abstractions;

/// <summary>
/// Veritabanı başlangıç verisini yükler. Uygulama katmanı portu; uygulama Infrastructure’daki implementasyonu bilmez.
/// </summary>
public interface IDatabaseSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
