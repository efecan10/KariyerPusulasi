using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;
using KariyerPusulasi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace KariyerPusulasi.Tests;

public sealed class OneriTests
{
    private static FirsatSatiri Aday(string metin, string sehir = "Ankara", int gun = 10) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Eğitim", metin, "Örnek Kurum", sehir,
            metin, new DateOnly(2027, 1, 10).AddDays(gun), "https://example.org/" + Guid.NewGuid(), false, false);

    [Theory]
    [InlineData("Yazılım", "csharp sqlite yazılım", "csharp sqlite yazılım geliştirme", "müzik piyano solfej")]
    [InlineData("Tasarım", "grafik tipografi illüstrasyon", "grafik tipografi illüstrasyon atölyesi", "makine motor mekanik")]
    [InlineData("Muhasebe", "muhasebe finans bilanço", "muhasebe finans bilanço eğitimi", "spor voleybol antrenman")]
    public void Sentetik_uc_senaryoda_ilgili_firsat_ilk_sirada(string bolum, string profil, string ilgili, string ilgisiz)
    {
        var ogrenci = new Ogrenci("TEST", "Örnek Öğrenci", bolum, 2, ilgiAlanlari: profil);
        var dogru = Aday(ilgili);
        var adaylar = new[] { Aday(ilgisiz), dogru, Aday("genel gönüllülük fırsatı") };
        foreach (IOneriMotoru motor in new IOneriMotoru[] { new MlNetOneriMotoru(), new KuralTabanliOneriMotoru() })
        {
            var sonuc = motor.Sirala(ogrenci, adaylar, 3);
            Assert.Equal(dogru.Id, sonuc[0].Firsat.Id);
            Assert.All(sonuc, x => Assert.InRange(x.Puan, 0, 100));
        }
    }

    [Fact]
    public void Bos_aday_ve_ilgi_alani_olmayan_profil_hatasi_yok()
    {
        var ogrenci = new Ogrenci("TEST", "Örnek", "Bölüm", 1);
        var motor = new MlNetOneriMotoru();
        Assert.Empty(motor.Sirala(ogrenci, [], 10));
        Assert.Single(motor.Sirala(ogrenci, [Aday("burs desteği")], 10));
    }

    [Fact]
    public async Task Oneriler_suresi_gecmis_ve_basvurulmus_kayitlari_icermez()
    {
        var kok = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "KariyerPusulasi-OneriTests"));
        var dizin = Path.GetFullPath(Path.Combine(kok, Guid.NewGuid().ToString("N")));
        try
        {
            var options = SqliteBaglantisi.Secenekler(Path.Combine(dizin, "test.db"));
            await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
            var fabrika = new SqliteKariyerOturumuFabrikasi(options);
            var saat = new TestSaati();
            var ogrenci = await new OgrenciServisi(fabrika).EkleAsync(new("TEST", "Örnek", "Yazılım", 2, IlgiAlanlari: "sqlite csharp"));
            var kategori = (await new KategoriServisi(fabrika).ListeleAsync())[0];
            var servis = new FirsatServisi(fabrika, saat);
            var girdi = new FirsatGirdisi(kategori.Id, "SQLite csharp", "Örnek", "Uzaktan", "SQLite csharp eğitimi", saat.Bugun.AddDays(5), "https://example.org/1");
            await servis.EkleAsync(girdi);
            var basvurulmus = await servis.EkleAsync(girdi with { KaynakBaglantisi = "https://example.org/2", SonBasvuruTarihi = saat.Bugun.AddDays(40) });
            var beklenen = await servis.EkleAsync(girdi with { KaynakBaglantisi = "https://example.org/3", SonBasvuruTarihi = saat.Bugun.AddDays(40) });
            await new EtkilesimServisi(fabrika, saat).BasvuruEkleAsync(ogrenci.Id, basvurulmus.Id);
            saat.Simdi = saat.Simdi.AddDays(6);
            var oneriler = await new OneriServisi(fabrika, new MlNetOneriMotoru(), saat).GetirAsync(ogrenci.Id);
            Assert.Equal(beklenen.Id, Assert.Single(oneriler).Firsat.Id);
        }
        finally
        {
            if (!dizin.StartsWith(kok + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
            if (Directory.Exists(dizin)) Directory.Delete(dizin, true);
        }
    }
}
