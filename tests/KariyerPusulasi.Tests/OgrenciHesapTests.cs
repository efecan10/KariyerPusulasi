using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;
using KariyerPusulasi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace KariyerPusulasi.Tests;

public sealed class OgrenciHesapTests : IAsyncLifetime
{
    private readonly string _kok = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "KariyerPusulasi-HesapTests"));
    private readonly string _dizin;
    private readonly TestSaati _saat = new();
    private DbContextOptions<KariyerDbContext> Options => SqliteBaglantisi.Secenekler(Path.Combine(_dizin, "test.db"));
    private SqliteKariyerOturumuFabrikasi Fabrika => new(Options);
    private OgrenciHesapServisi Hesaplar => new(Fabrika, new IdentityParolaDogrulayici(), _saat);
    private OgrenciPortalServisi Portal(OgrenciOturumu kimlik) => new(Fabrika, kimlik, new(Fabrika, _saat), new(Fabrika));
    private static string RastgeleParola() => Guid.NewGuid().ToString("N");
    public OgrenciHesapTests() => _dizin = Path.Combine(_kok, Guid.NewGuid().ToString("N"));
    public async Task InitializeAsync() { await using var db = new KariyerDbContext(Options); await db.Database.MigrateAsync(); }
    public Task DisposeAsync()
    {
        if (!Path.GetFullPath(_dizin).StartsWith(_kok + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
        Directory.Delete(_dizin, true);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Kayit_giris_parola_ozeti_ve_tekrar_kaydinda_atomiklik()
    {
        var parola = RastgeleParola();
        var kimlik = await Hesaplar.KayitOlAsync(new("TEST-01", "Örnek Öğrenci", "Yazılım", 2), parola);
        var giris = await Hesaplar.GirisAsync(" test-01 ", parola);
        Assert.Equal(kimlik.OgrenciId, giris.OgrenciId);
        await Assert.ThrowsAsync<TekrarKayitException>(() => Hesaplar.KayitOlAsync(new("TEST-01", "Başka", "Yazılım", 2), RastgeleParola()));
        await using var db = new KariyerDbContext(Options);
        Assert.Equal(1, await db.Ogrenciler.CountAsync());
        var hesap = Assert.Single(await db.OgrenciHesaplari.ToListAsync());
        Assert.NotEqual(parola, hesap.ParolaOzeti);
        Assert.Equal(ParolaSonucu.Dogru, new IdentityParolaDogrulayici().Dogrula(hesap.ParolaOzeti, parola));
    }

    [Fact]
    public async Task Hatali_giris_gecici_kilit_ve_sure_sonunda_giris()
    {
        var parola = RastgeleParola();
        await Hesaplar.KayitOlAsync(new("TEST-01", "Örnek", "Yazılım", 2), parola);
        for (var i = 0; i < 5; i++) await Assert.ThrowsAsync<GirisReddedildiException>(() => Hesaplar.GirisAsync("TEST-01", RastgeleParola()));
        await Assert.ThrowsAsync<GirisReddedildiException>(() => Hesaplar.GirisAsync("TEST-01", parola));
        _saat.Simdi = _saat.Simdi.AddMinutes(16);
        Assert.NotNull(await Hesaplar.GirisAsync("TEST-01", parola));
        await Assert.ThrowsAsync<GirisReddedildiException>(() => Hesaplar.GirisAsync("YOK", parola));
    }

    [Fact]
    public async Task Profil_ve_etkilesimler_yalnizca_oturum_sahibine_aittir()
    {
        var a = await Hesaplar.KayitOlAsync(new("TEST-A", "Örnek A", "Yazılım", 2), RastgeleParola());
        var b = await Hesaplar.KayitOlAsync(new("TEST-B", "Örnek B", "Tasarım", 3), RastgeleParola());
        var kategori = (await new KategoriServisi(Fabrika).ListeleAsync())[0];
        var firsat = await new FirsatServisi(Fabrika, _saat).EkleAsync(new(kategori.Id, "Örnek fırsat", "Örnek Kurum", "Uzaktan", "Açıklama", _saat.Bugun.AddDays(10), "https://example.org/test"));
        var favori = await Portal(a).FavoriEkleAsync(firsat.Id);
        var basvuru = await Portal(a).BasvuruEkleAsync(firsat.Id);
        Assert.Empty(await Portal(b).FavorilerAsync());
        await Assert.ThrowsAsync<KayitBulunamadiException>(() => Portal(b).FavoriSilAsync(favori.Id, favori.Surum));
        await Assert.ThrowsAsync<KayitBulunamadiException>(() => Portal(b).BasvuruGuncelleAsync(basvuru.Id, basvuru.Surum, BasvuruDurumu.Basvuruldu, _saat.Bugun, ""));
        await Assert.ThrowsAsync<KayitBulunamadiException>(() => Portal(b).BasvuruSilAsync(basvuru.Id, basvuru.Surum));
        var profil = await Portal(a).ProfilAsync();
        await Portal(a).ProfilGuncelleAsync(profil.Surum, new(profil.OgrenciNo, "Yeni Ad", profil.Bolum, 4));
        Assert.Equal("Örnek B", (await Portal(b).ProfilAsync()).AdSoyad);
        a.CikisYap();
        await Assert.ThrowsAsync<GirisReddedildiException>(() => Portal(a).FavorilerAsync());
    }

    [Fact]
    public async Task Parola_degistirme_ve_demo_girisi_kisitlari()
    {
        var eski = RastgeleParola();
        var yeni = RastgeleParola();
        var kimlik = await Hesaplar.KayitOlAsync(new("TEST", "Örnek", "Yazılım", 2), eski);
        await Hesaplar.ParolaDegistirAsync(kimlik, eski, yeni);
        await Assert.ThrowsAsync<GirisReddedildiException>(() => Hesaplar.GirisAsync("TEST", eski));
        Assert.NotNull(await Hesaplar.GirisAsync("TEST", yeni));
        await Assert.ThrowsAsync<GirisReddedildiException>(() => Hesaplar.DemoGirisiAsync());
        await Assert.ThrowsAsync<ArgumentException>(() => Hesaplar.KayitOlAsync(new("KISA", "Örnek", "Yazılım", 2), ""));
    }
}
