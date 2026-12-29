using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KariyerPusulasi.Infrastructure;

public static class SqliteBaglantisi
{
    public static string VarsayilanDosya => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "KariyerPusulasi", "kariyer.db");

    public static DbContextOptions<KariyerDbContext> Secenekler(string dosya)
    {
        var tamYol = Path.GetFullPath(dosya);
        Directory.CreateDirectory(Path.GetDirectoryName(tamYol)!);
        var baglanti = new SqliteConnectionStringBuilder
        {
            DataSource = tamYol,
            ForeignKeys = true,
            Pooling = false
        };
        return new DbContextOptionsBuilder<KariyerDbContext>()
            .UseSqlite(baglanti.ToString()).Options;
    }
}

public sealed class KariyerDbContextFactory : IDesignTimeDbContextFactory<KariyerDbContext>
{
    public KariyerDbContext CreateDbContext(string[] args) =>
        new(SqliteBaglantisi.Secenekler(SqliteBaglantisi.VarsayilanDosya));
}
