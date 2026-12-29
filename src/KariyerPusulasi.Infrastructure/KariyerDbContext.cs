using KariyerPusulasi.Domain;
using Microsoft.EntityFrameworkCore;

namespace KariyerPusulasi.Infrastructure;

public sealed class KariyerDbContext(DbContextOptions<KariyerDbContext> options) : DbContext(options)
{
    public DbSet<Kategori> Kategoriler => Set<Kategori>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var kategori = modelBuilder.Entity<Kategori>();
        kategori.ToTable("Kategoriler", table =>
        {
            // SQLite HasMaxLength değerini tek başına uygulamaz.
            table.HasCheckConstraint("CK_Kategori_Ad", "length(trim(Ad)) BETWEEN 1 AND 50");
            table.HasCheckConstraint("CK_Kategori_NormalizeAd", "length(NormalizeAd) BETWEEN 1 AND 50");
        });
        kategori.HasKey(x => x.Id);
        kategori.Property(x => x.Ad).IsRequired().HasMaxLength(Kategori.AdAzamiUzunluk);
        kategori.Property(x => x.NormalizeAd).IsRequired().HasMaxLength(Kategori.AdAzamiUzunluk);
        kategori.HasIndex(x => x.NormalizeAd).IsUnique();
    }
}
