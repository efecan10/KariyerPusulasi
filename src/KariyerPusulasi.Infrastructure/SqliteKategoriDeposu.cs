using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KariyerPusulasi.Infrastructure;

public sealed class SqliteKategoriDeposu(DbContextOptions<KariyerDbContext> options) : IKategoriDeposu
{
    public async Task<IReadOnlyList<Kategori>> ListeleAsync(CancellationToken cancellationToken = default)
    {
        await using var db = new KariyerDbContext(options);
        return await db.Kategoriler.AsNoTracking().OrderBy(x => x.Ad).ToListAsync(cancellationToken);
    }

    public async Task EkleAsync(Kategori kategori, CancellationToken cancellationToken = default)
    {
        await using var db = new KariyerDbContext(options);
        db.Kategoriler.Add(kategori);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // Önce sorgulamak eşzamanlı iki kaydı engellemez; unique indeks son güvencedir.
            throw new TekrarKayitException();
        }
    }
}
