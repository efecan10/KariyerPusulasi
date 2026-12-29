using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;
using KariyerPusulasi.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace KariyerPusulasi.Tests;

public sealed class TestSaati : TimeProvider
{
    public DateTimeOffset Simdi { get; set; } = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Simdi;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    public DateOnly Bugun => DateOnly.FromDateTime(Simdi.DateTime);
}

public sealed class KariyerTests : IDisposable
{
    private readonly string _kok = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "KariyerPusulasi-Tests"));
    private readonly string _dizin;
    private readonly TestSaati _saat = new();
    private DbContextOptions<KariyerDbContext> Secenekler => SqliteBaglantisi.Secenekler(Path.Combine(_dizin, "test.db"));
    private SqliteKariyerOturumuFabrikasi Fabrika => new(Secenekler);
    private KategoriServisi Kategoriler => new(Fabrika);
    private OgrenciServisi Ogrenciler => new(Fabrika);
    private FirsatServisi Firsatlar => new(Fabrika, _saat);
    private EtkilesimServisi Etkilesimler => new(Fabrika, _saat);

    public KariyerTests() => _dizin = Path.Combine(_kok, Guid.NewGuid().ToString("N"));

    private async Task HazirlaAsync()
    {
        await using var db = new KariyerDbContext(Secenekler);
        await db.Database.MigrateAsync();
    }
    private async Task<Ogrenci> OgrenciEkleAsync(string no = "TEST-001") =>
        await Ogrenciler.EkleAsync(new(no, "Örnek Öğrenci", "Yazılım", 2, "", "C# SQLite", "Elazığ"));
    private async Task<FirsatGirdisi> GirdiAsync(string adres = "https://example.org/staj", string baslik = "Yazılım stajı") =>
        new((await Kategoriler.ListeleAsync()).First(x => x.Ad == "Staj").Id, baslik, "Örnek Kurum", "Elazığ",
            "C# SQLite yazılım geliştirme", _saat.Bugun.AddDays(30), adres);

    [Fact]
    public async Task Dort_kategori_olusur_ve_migration_idempotenttir()
    {
        await HazirlaAsync();
        await HazirlaAsync();
        Assert.Equal(4, (await Kategoriler.ListeleAsync()).Count);
        Assert.All(await Kategoriler.ListeleAsync(), x => Assert.NotEqual(Guid.Empty, x.Surum));
    }

    [Fact]
    public async Task Ilk_ornekten_yukseltme_kullanicinin_kategorisini_korur()
    {
        var eskiId = Guid.NewGuid();
        await using (var db = new KariyerDbContext(Secenekler))
        {
            await db.GetService<IMigrator>().MigrateAsync("20261229153455_IlkKategori");
            await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO Kategoriler (Id, Ad, NormalizeAd) VALUES ({eskiId}, {"Staj"}, {"STAJ"})");
            await db.Database.MigrateAsync();
        }
        var kategoriler = await Kategoriler.ListeleAsync();
        Assert.Equal(4, kategoriler.Count);
        Assert.Equal(eskiId, Assert.Single(kategoriler, x => x.Ad == "Staj").Id);
    }

    [Fact]
    public async Task Kategori_guncelle_sil_ve_eski_surumu_reddet()
    {
        await HazirlaAsync();
        var kategori = await Kategoriler.EkleAsync("Deneme");
        await Kategoriler.GuncelleAsync(kategori.Id, kategori.Surum, "Araştırma");
        await Assert.ThrowsAsync<EszamanlilikException>(() => Kategoriler.SilAsync(kategori.Id, kategori.Surum));
        var yeni = Assert.Single(await Kategoriler.ListeleAsync(), x => x.Id == kategori.Id);
        Assert.Equal("Araştırma", yeni.Ad);
        await Kategoriler.SilAsync(yeni.Id, yeni.Surum);
        Assert.DoesNotContain(await Kategoriler.ListeleAsync(), x => x.Id == yeni.Id);
        await Assert.ThrowsAsync<KayitBulunamadiException>(() => Kategoriler.SilAsync(yeni.Id, yeni.Surum));
    }

    [Fact]
    public async Task Kategori_guncellemede_tekrar_hatasi_eski_veriyi_korur()
    {
        await HazirlaAsync();
        var kategori = await Kategoriler.EkleAsync("Deneme");
        await Assert.ThrowsAsync<TekrarKayitException>(() => Kategoriler.GuncelleAsync(kategori.Id, kategori.Surum, " staj "));
        Assert.Equal("Deneme", Assert.Single(await Kategoriler.ListeleAsync(), x => x.Id == kategori.Id).Ad);
    }

    [Fact]
    public async Task Ogrenci_crud_ve_numara_benzersizligi()
    {
        await HazirlaAsync();
        var ogrenci = await OgrenciEkleAsync();
        await Assert.ThrowsAsync<TekrarKayitException>(() => OgrenciEkleAsync(" test-001 "));
        await Ogrenciler.GuncelleAsync(ogrenci.Id, ogrenci.Surum, new("TEST-002", "Deneme Öğrenci", "Bilgisayar", 3));
        var yeni = Assert.Single(await Ogrenciler.ListeleAsync());
        Assert.Equal(3, yeni.Sinif);
        await Assert.ThrowsAsync<EszamanlilikException>(() => Ogrenciler.SilAsync(ogrenci.Id, ogrenci.Surum));
        await Ogrenciler.SilAsync(yeni.Id, yeni.Surum);
        Assert.Empty(await Ogrenciler.ListeleAsync());
    }

    [Theory]
    [InlineData(0, "")]
    [InlineData(7, "")]
    [InlineData(2, "gecersiz-adres")]
    public void Gecersiz_ogrenci_kurallari(int sinif, string mail) =>
        Assert.Throws<ArgumentException>(() => new Ogrenci("TEST", "Örnek", "Yazılım", sinif, mail));

    [Fact]
    public void Hatali_guncelleme_domain_nesnesini_yarim_degistirmez()
    {
        var ogrenci = new Ogrenci("TEST", "Örnek", "Yazılım", 2);
        var surum = ogrenci.Surum;
        Assert.Throws<ArgumentException>(() => ogrenci.Guncelle("YENİ", "Yeni ad", "Bölüm", 0, "", "", ""));
        Assert.Equal("TEST", ogrenci.OgrenciNo);
        Assert.Equal(surum, ogrenci.Surum);
    }

    [Fact]
    public async Task Firsat_crud_ve_url_tekrar_kontrolu()
    {
        await HazirlaAsync();
        var girdi = await GirdiAsync("https://EXAMPLE.org:443/staj#ilk");
        var firsat = await Firsatlar.EkleAsync(girdi);
        await Assert.ThrowsAsync<TekrarKayitException>(() => Firsatlar.EkleAsync(girdi with { KaynakBaglantisi = "https://example.org/staj#ikinci" }));
        await Firsatlar.GuncelleAsync(firsat.Id, firsat.Surum, girdi with { Baslik = "Yeni başlık" });
        var satir = Assert.Single((await Firsatlar.AraAsync(new())).Kayitlar);
        Assert.Equal("Yeni başlık", satir.Baslik);
        await Firsatlar.SilAsync(satir.Id, satir.Surum);
        Assert.Empty((await Firsatlar.AraAsync(new())).Kayitlar);
    }

    [Theory]
    [InlineData("javascript:alert(1)")]
    [InlineData("file:///c:/dosya")]
    [InlineData("https://kullanici:parola@example.org/")]
    public async Task Guvensiz_kaynak_baglantilari_reddedilir(string url)
    {
        await HazirlaAsync();
        var girdi = await GirdiAsync(url);
        await Assert.ThrowsAsync<ArgumentException>(() => Firsatlar.EkleAsync(girdi));
    }

    [Fact]
    public async Task Gecmis_tarih_ve_olmayan_kategori_reddedilir()
    {
        await HazirlaAsync();
        var girdi = await GirdiAsync();
        await Assert.ThrowsAsync<ArgumentException>(() => Firsatlar.EkleAsync(girdi with { SonBasvuruTarihi = _saat.Bugun.AddDays(-1) }));
        await Assert.ThrowsAsync<KayitBulunamadiException>(() => Firsatlar.EkleAsync(girdi with { KategoriId = Guid.NewGuid() }));
    }

    [Fact]
    public async Task Suresi_gecen_kayit_okunur_ve_ayni_tarihle_duzenlenir()
    {
        await HazirlaAsync();
        var girdi = await GirdiAsync();
        var firsat = await Firsatlar.EkleAsync(girdi);
        _saat.Simdi = _saat.Simdi.AddDays(31);
        Assert.Empty((await Firsatlar.AraAsync(new())).Kayitlar);
        await Firsatlar.GuncelleAsync(firsat.Id, firsat.Surum, girdi with { Aciklama = "Düzeltilmiş açıklama" });
        Assert.Single((await Firsatlar.AraAsync(new(Gorunum: FirsatGorunumu.SuresiGecmis))).Kayitlar);
        var ogrenci = await OgrenciEkleAsync();
        await Assert.ThrowsAsync<ArgumentException>(() => Etkilesimler.BasvuruEkleAsync(ogrenci.Id, firsat.Id));
    }

    [Fact]
    public async Task Turkce_birlesik_filtre_ve_sayfalama()
    {
        await HazirlaAsync();
        var girdi = await GirdiAsync();
        for (var index = 0; index < 3; index++)
            await Firsatlar.EkleAsync(girdi with { Baslik = "İş eğitimi " + index, KaynakBaglantisi = $"https://example.org/{index}" });
        var filtre = new FirsatFiltresi("iş EĞİTİMİ", girdi.KategoriId, "örnek", "ELAZIĞ", EnErken: _saat.Bugun, EnGec: _saat.Bugun.AddDays(40), SayfaBoyutu: 2);
        var ilk = await Firsatlar.AraAsync(filtre);
        var ikinci = await Firsatlar.AraAsync(filtre with { SayfaNo = 2 });
        Assert.Equal(3, ilk.Toplam);
        Assert.Equal(2, ilk.Kayitlar.Count);
        Assert.Single(ikinci.Kayitlar);
        Assert.Empty(ilk.Kayitlar.Select(x => x.Id).Intersect(ikinci.Kayitlar.Select(x => x.Id)));
        await Assert.ThrowsAsync<ArgumentException>(() => Firsatlar.AraAsync(filtre with { SayfaNo = 0 }));
    }

    [Fact]
    public async Task Favori_iliski_tekrar_filtre_ve_bagli_silme_kurallari()
    {
        await HazirlaAsync();
        var ogrenci = await OgrenciEkleAsync();
        var firsat = await Firsatlar.EkleAsync(await GirdiAsync());
        var favori = await Etkilesimler.FavoriEkleAsync(ogrenci.Id, firsat.Id);
        await Assert.ThrowsAsync<TekrarKayitException>(() => Etkilesimler.FavoriEkleAsync(ogrenci.Id, firsat.Id));
        await Assert.ThrowsAsync<BagliKayitException>(() => Ogrenciler.SilAsync(ogrenci.Id, ogrenci.Surum));
        await Assert.ThrowsAsync<BagliKayitException>(() => Firsatlar.SilAsync(firsat.Id, firsat.Surum));
        var filtre = new FirsatFiltresi(OgrenciId: ogrenci.Id, SadeceFavoriler: true);
        Assert.True(Assert.Single((await Firsatlar.AraAsync(filtre)).Kayitlar).FavoriMi);
        Assert.Single(await Etkilesimler.FavorilerAsync(ogrenci.Id));
        await Etkilesimler.FavoriSilAsync(favori.Id, favori.Surum);
        Assert.Empty((await Firsatlar.AraAsync(filtre)).Kayitlar);
        await Firsatlar.SilAsync(firsat.Id, firsat.Surum);
        await Ogrenciler.SilAsync(ogrenci.Id, ogrenci.Surum);
    }

    [Fact]
    public async Task Iliskili_firsati_olan_kategori_silinemez()
    {
        await HazirlaAsync();
        var girdi = await GirdiAsync();
        await Firsatlar.EkleAsync(girdi);
        var kategori = Assert.Single(await Kategoriler.ListeleAsync(), x => x.Id == girdi.KategoriId);
        await Assert.ThrowsAsync<BagliKayitException>(() => Kategoriler.SilAsync(kategori.Id, kategori.Surum));
    }

    [Fact]
    public async Task Basvuru_crud_tekrar_ve_durum_gecisleri()
    {
        await HazirlaAsync();
        var ogrenci = await OgrenciEkleAsync();
        var firsat = await Firsatlar.EkleAsync(await GirdiAsync());
        var basvuru = await Etkilesimler.BasvuruEkleAsync(ogrenci.Id, firsat.Id);
        await Assert.ThrowsAsync<TekrarKayitException>(() => Etkilesimler.BasvuruEkleAsync(ogrenci.Id, firsat.Id));
        await Assert.ThrowsAsync<ArgumentException>(() => Etkilesimler.BasvuruGuncelleAsync(basvuru.Id, basvuru.Surum, BasvuruDurumu.Kabul, _saat.Bugun, ""));
        await Assert.ThrowsAsync<ArgumentException>(() => Etkilesimler.BasvuruGuncelleAsync(basvuru.Id, basvuru.Surum, BasvuruDurumu.Basvuruldu, null, ""));
        await Etkilesimler.BasvuruGuncelleAsync(basvuru.Id, basvuru.Surum, BasvuruDurumu.Basvuruldu, _saat.Bugun, "Başvuru gönderildi");
        var yeni = Assert.Single(await Etkilesimler.BasvurularAsync(ogrenci.Id));
        await Etkilesimler.BasvuruGuncelleAsync(yeni.Id, yeni.Surum, BasvuruDurumu.Kabul, _saat.Bugun, "Kabul edildi");
        yeni = Assert.Single(await Etkilesimler.BasvurularAsync(ogrenci.Id));
        Assert.Equal(BasvuruDurumu.Kabul, yeni.Durum);
        await Assert.ThrowsAsync<BagliKayitException>(() => Ogrenciler.SilAsync(ogrenci.Id, ogrenci.Surum));
        await Etkilesimler.BasvuruSilAsync(yeni.Id, yeni.Surum);
        Assert.Empty(await Etkilesimler.BasvurularAsync(ogrenci.Id));
    }

    [Fact]
    public async Task Iki_oturumun_ayni_kaydi_ezmesi_engellenir()
    {
        await HazirlaAsync();
        var kategori = await Kategoriler.EkleAsync("Ortak");
        await using var bir = Fabrika.Ac();
        await using var iki = Fabrika.Ac();
        var a = (await bir.BulAsync<Kategori>(kategori.Id))!;
        var b = (await iki.BulAsync<Kategori>(kategori.Id))!;
        a.AdDegistir("Birinci");
        b.AdDegistir("İkinci");
        await bir.KaydetAsync();
        await Assert.ThrowsAsync<EszamanlilikException>(() => iki.KaydetAsync());
        Assert.Equal("Birinci", Assert.Single(await Kategoriler.ListeleAsync(), x => x.Id == kategori.Id).Ad);
    }

    [Fact]
    public async Task Firsat_detayi_tam_icerigi_ve_yalnizca_secilen_ogrencinin_bayraklarini_verir()
    {
        await HazirlaAsync();
        var ogrenci = await OgrenciEkleAsync();
        var girdi = await GirdiAsync();
        var firsat = await Firsatlar.EkleAsync(girdi);
        await Etkilesimler.FavoriEkleAsync(ogrenci.Id, firsat.Id);
        var kendi = await Firsatlar.GetirAsync(firsat.Id, ogrenci.Id);
        var misafir = await Firsatlar.GetirAsync(firsat.Id);
        Assert.True(kendi.FavoriMi);
        Assert.False(misafir.FavoriMi);
        Assert.Equal(girdi.Aciklama, kendi.Aciklama);
        Assert.Equal(girdi.KaynakBaglantisi, kendi.KaynakBaglantisi);
        await Assert.ThrowsAsync<KayitBulunamadiException>(() => Firsatlar.GetirAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task Veritabani_dogrudan_gecersiz_yabanci_anahtari_reddeder()
    {
        await HazirlaAsync();
        await using var oturum = Fabrika.Ac();
        oturum.Ekle(new Favori(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow));
        await Assert.ThrowsAsync<BagliKayitException>(() => oturum.KaydetAsync());
    }

    public void Dispose()
    {
        var tamYol = Path.GetFullPath(_dizin);
        if (!tamYol.StartsWith(_kok + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Test klasörü sınırı aşıldı.");
        if (Directory.Exists(tamYol)) Directory.Delete(tamYol, recursive: true);
    }
}
