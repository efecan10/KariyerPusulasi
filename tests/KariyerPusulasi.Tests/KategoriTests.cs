using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;
using KariyerPusulasi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace KariyerPusulasi.Tests;

public sealed class KategoriTests : IDisposable
{
    private readonly string _dizin = Path.Combine(Path.GetTempPath(), "KariyerPusulasi-Tests", Guid.NewGuid().ToString("N"));
    private DbContextOptions<KariyerDbContext> Secenekler => SqliteBaglantisi.Secenekler(Path.Combine(_dizin, "test.db"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123456789012345678901234567890123456789012345678901")]
    public void Gecersiz_ad_reddedilir(string ad) => Assert.Throws<ArgumentException>(() => new Kategori(ad));

    [Fact]
    public void Null_ad_reddedilir() => Assert.Throws<ArgumentNullException>(() => new Kategori(null!));

    [Fact]
    public void Ad_temizlenir_ve_gecersiz_guncelleme_varligi_bozmaz()
    {
        var kategori = new Kategori("  Eğitim  ");
        Assert.Equal("Eğitim", kategori.Ad);
        Assert.NotEqual(Guid.Empty, kategori.Id);
        Assert.Throws<ArgumentException>(() => kategori.AdDegistir(" "));
        Assert.Equal("Eğitim", kategori.Ad);
        Assert.Equal(50, new Kategori(new string('a', 50)).Ad.Length);
    }

    [Fact]
    public async Task Kayit_yeni_baglantida_kalici_ve_migration_tekrarlanabilir()
    {
        await HazirlaAsync();
        var servis = new KategoriServisi(new SqliteKariyerOturumuFabrikasi(Secenekler));
        var eklenen = await servis.EkleAsync("Araştırma");
        await using (var db = new KariyerDbContext(Secenekler))
        {
            await db.Database.MigrateAsync();
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
        }
        var yenidenAcilan = new KategoriServisi(new SqliteKariyerOturumuFabrikasi(Secenekler));
        var tekKayit = Assert.Single(await yenidenAcilan.ListeleAsync(), x => x.Id == eklenen.Id);
        Assert.Equal(eklenen.Id, tekKayit.Id);
        Assert.Equal("Araştırma", tekKayit.Ad);
    }

    [Theory]
    [InlineData("Deneme Staj", " DENEME STAJ ")]
    [InlineData("Deneme İş", "deneme iş")]
    [InlineData("Deneme Eğitim", "DENEME EĞİTİM")]
    public async Task Tekrar_kayit_farkli_baglantida_da_engellenir(string ilk, string tekrar)
    {
        await HazirlaAsync();
        await new KategoriServisi(new SqliteKariyerOturumuFabrikasi(Secenekler)).EkleAsync(ilk);
        await Assert.ThrowsAsync<TekrarKayitException>(() =>
            new KategoriServisi(new SqliteKariyerOturumuFabrikasi(Secenekler)).EkleAsync(tekrar));
        Assert.Single(await new KategoriServisi(new SqliteKariyerOturumuFabrikasi(Secenekler)).ListeleAsync(), x => x.Ad == ilk);
    }

    [Fact]
    public async Task Veritabani_uzunluk_kuralini_dogrudan_sql_icin_de_uygular()
    {
        await HazirlaAsync();
        await using var db = new KariyerDbContext(Secenekler);
        var uzunAd = new string('a', 51);
        var hata = await Assert.ThrowsAsync<Microsoft.Data.Sqlite.SqliteException>(() =>
            db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO Kategoriler (Id, Ad, NormalizeAd, Surum) VALUES ({Guid.NewGuid()}, {uzunAd}, {uzunAd}, {Guid.NewGuid()})"));
        Assert.Equal(275, hata.SqliteExtendedErrorCode); // Gerçek CHECK ihlali; başka bir hata değil.
    }

    private async Task HazirlaAsync()
    {
        await using var db = new KariyerDbContext(Secenekler);
        await db.Database.MigrateAsync();
    }

    public void Dispose()
    {
        if (Directory.Exists(_dizin)) Directory.Delete(_dizin, recursive: true);
    }
}
