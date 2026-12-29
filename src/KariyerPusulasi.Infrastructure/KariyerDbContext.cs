using KariyerPusulasi.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KariyerPusulasi.Infrastructure;

public sealed class KariyerDbContext(DbContextOptions<KariyerDbContext> options) : DbContext(options)
{
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<Firsat> Firsatlar => Set<Firsat>();
    public DbSet<Favori> Favoriler => Set<Favori>();
    public DbSet<BasvuruTakibi> Basvurular => Set<BasvuruTakibi>();
    public DbSet<OgrenciHesabi> OgrenciHesaplari => Set<OgrenciHesabi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var hesap = Temel<OgrenciHesabi>(modelBuilder, "OgrenciHesaplari");
        hesap.Property(x => x.ParolaOzeti).IsRequired().HasMaxLength(1000);
        hesap.HasIndex(x => x.OgrenciId).IsUnique();
        hesap.HasOne<Ogrenci>().WithMany().HasForeignKey(x => x.OgrenciId).OnDelete(DeleteBehavior.Restrict);
        hesap.ToTable("OgrenciHesaplari", table => table.HasCheckConstraint("CK_Hesap_Alanlar", "length(ParolaOzeti) BETWEEN 1 AND 1000 AND HataliGirisSayisi >= 0"));

        var kategori = Temel<Kategori>(modelBuilder, "Kategoriler");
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

        var ogrenci = Temel<Ogrenci>(modelBuilder, "Ogrenciler");
        ogrenci.Property(x => x.OgrenciNo).IsRequired().HasMaxLength(30);
        ogrenci.Property(x => x.NormalizeOgrenciNo).IsRequired().HasMaxLength(30);
        ogrenci.Property(x => x.AdSoyad).IsRequired().HasMaxLength(100);
        ogrenci.Property(x => x.Bolum).IsRequired().HasMaxLength(100);
        ogrenci.Property(x => x.Eposta).IsRequired().HasMaxLength(254);
        ogrenci.Property(x => x.IlgiAlanlari).IsRequired().HasMaxLength(1000);
        ogrenci.Property(x => x.TercihSehir).IsRequired().HasMaxLength(100);
        ogrenci.HasIndex(x => x.NormalizeOgrenciNo).IsUnique();
        ogrenci.ToTable("Ogrenciler", table =>
        {
            table.HasCheckConstraint("CK_Ogrenci_Alanlar", "length(trim(OgrenciNo)) BETWEEN 1 AND 30 AND length(trim(AdSoyad)) BETWEEN 1 AND 100 AND length(trim(Bolum)) BETWEEN 1 AND 100 AND length(Eposta) <= 254 AND length(IlgiAlanlari) <= 1000 AND length(TercihSehir) <= 100");
            table.HasCheckConstraint("CK_Ogrenci_Sinif", "Sinif BETWEEN 1 AND 6");
        });

        var firsat = Temel<Firsat>(modelBuilder, "Firsatlar");
        firsat.Property(x => x.Baslik).IsRequired().HasMaxLength(150);
        firsat.Property(x => x.Kurum).IsRequired().HasMaxLength(150);
        firsat.Property(x => x.Sehir).IsRequired().HasMaxLength(100);
        firsat.Property(x => x.Aciklama).IsRequired().HasMaxLength(5000);
        firsat.Property(x => x.KaynakBaglantisi).IsRequired().HasMaxLength(2048);
        firsat.Property(x => x.AramaMetni).IsRequired();
        firsat.Property(x => x.NormalizeKurum).IsRequired();
        firsat.Property(x => x.NormalizeSehir).IsRequired();
        firsat.HasIndex(x => x.KaynakBaglantisi).IsUnique();
        firsat.HasIndex(x => new { x.KategoriId, x.SonBasvuruTarihi });
        firsat.HasIndex(x => x.SonBasvuruTarihi);
        firsat.HasOne<Kategori>().WithMany().HasForeignKey(x => x.KategoriId).OnDelete(DeleteBehavior.Restrict);
        firsat.ToTable("Firsatlar", table => table.HasCheckConstraint("CK_Firsat_Alanlar",
            "length(trim(Baslik)) BETWEEN 1 AND 150 AND length(trim(Kurum)) BETWEEN 1 AND 150 AND length(trim(Sehir)) BETWEEN 1 AND 100 AND length(trim(Aciklama)) BETWEEN 1 AND 5000 AND length(KaynakBaglantisi) BETWEEN 1 AND 2048"));

        var favori = Temel<Favori>(modelBuilder, "Favoriler");
        favori.HasIndex(x => new { x.OgrenciId, x.FirsatId }).IsUnique();
        favori.HasOne<Ogrenci>().WithMany().HasForeignKey(x => x.OgrenciId).OnDelete(DeleteBehavior.Restrict);
        favori.HasOne<Firsat>().WithMany().HasForeignKey(x => x.FirsatId).OnDelete(DeleteBehavior.Restrict);

        var basvuru = Temel<BasvuruTakibi>(modelBuilder, "Basvurular");
        basvuru.Property(x => x.Notlar).IsRequired().HasMaxLength(2000);
        basvuru.HasIndex(x => new { x.OgrenciId, x.FirsatId }).IsUnique();
        basvuru.HasOne<Ogrenci>().WithMany().HasForeignKey(x => x.OgrenciId).OnDelete(DeleteBehavior.Restrict);
        basvuru.HasOne<Firsat>().WithMany().HasForeignKey(x => x.FirsatId).OnDelete(DeleteBehavior.Restrict);
        basvuru.ToTable("Basvurular", table =>
        {
            table.HasCheckConstraint("CK_Basvuru_Durum", "Durum BETWEEN 0 AND 5");
            table.HasCheckConstraint("CK_Basvuru_Not", "length(Notlar) <= 2000");
            table.HasCheckConstraint("CK_Basvuru_Tarih", "Durum NOT IN (1,2,3,4) OR BasvuruTarihi IS NOT NULL");
        });
    }

    private static EntityTypeBuilder<T> Temel<T>(ModelBuilder modelBuilder, string tablo) where T : Kayit
    {
        var entity = modelBuilder.Entity<T>();
        entity.HasBaseType((Type?)null);
        entity.ToTable(tablo);
        entity.HasKey(x => x.Id);
        entity.Property(x => x.Surum).IsConcurrencyToken();
        return entity;
    }
}
