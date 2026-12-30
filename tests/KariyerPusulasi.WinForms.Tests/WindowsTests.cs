using System.Collections;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
using DevExpress.XtraTab;
using KariyerPusulasi.Infrastructure;
using KariyerPusulasi.WinForms;
using Microsoft.EntityFrameworkCore;
using KariyerPusulasi.Application;
using DevExpress.XtraEditors;
using System.Runtime.CompilerServices;

namespace KariyerPusulasi.WinForms.Tests;

public sealed class WindowsTests
{
    private static Task StaAsync(Func<Task> islem)
    {
        var sonuc = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            using var context = new ApplicationContext();
            using var timer = new System.Windows.Forms.Timer { Interval = 1 };
            timer.Tick += async (_, _) =>
            {
                timer.Stop();
                try { await islem(); sonuc.SetResult(); }
                catch (Exception ex) { sonuc.SetException(ex); }
                finally { context.ExitThread(); }
            };
            timer.Start();
            System.Windows.Forms.Application.Run(context);
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return sonuc.Task.WaitAsync(TimeSpan.FromSeconds(120));
    }

    [Fact]
    public Task Demo_ana_ekran_gercek_sqlite_verisine_baglanir() => StaAsync(async () =>
    {
        using var alan = new GeciciAlan();
        var options = SqliteBaglantisi.Secenekler(Path.Combine(alan.Dizin, "demo.db"));
        await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
        var servis = Program.ServisleriOlustur(options);
        await DemoVerisi.HazirlaAsync(servis);
        await DemoVerisi.HazirlaAsync(servis);
        using var form = new AnaForm(servis, demo: true);
        await form.YenileTumAsync();
        var tabs = Assert.Single(form.Controls.OfType<XtraTabControl>());
        Assert.Equal(7, tabs.TabPages.Count);
        Assert.Equal("Genel Bakış", tabs.SelectedTabPage.Text);
        Assert.Contains("8 fırsat", form.YonetimOzeti);
        form.Show();
        await BekleAsync(() => !form.YonetimYukleniyor);
        var menu = Assert.Single(form.Controls.OfType<FlowLayoutPanel>(), x => x.Name == "yonetim-menu");
        Assert.True(tabs.Left >= menu.Right, "Sol menü içerik alanını örtmemelidir.");
        Assert.Single(AltKontroller(form).OfType<SimpleButton>(), x => x.Text == "Fırsatlar").PerformClick();
        Assert.Equal("Fırsatlar", tabs.SelectedTabPage.Text);
        var firsatlar = Assert.Single(tabs.TabPages[0].Controls.OfType<ListePaneli>());
        Assert.Equal(8, Assert.IsAssignableFrom<IList>(firsatlar.Grid.DataSource).Count);
        Assert.False(firsatlar.Gorunum.Columns["Surum"].Visible);
        Assert.Equal(2, (await servis.Ogrenciler.ListeleAsync()).Count);
        Assert.Equal(4, (await servis.Kategoriler.ListeleAsync()).Count);
    });

    [Fact]
    public Task Yonetim_ozeti_ve_ogrenci_katalogu_ayni_veriyi_gosterir() => StaAsync(async () =>
    {
        using var alan = new GeciciAlan();
        var options = SqliteBaglantisi.Secenekler(Path.Combine(alan.Dizin, "ortak.db"));
        await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
        var yonetimServisi = Program.ServisleriOlustur(options);
        using var form = new AnaForm(yonetimServisi);
        await form.YenileTumAsync();
        Assert.Contains("0 fırsat", form.YonetimOzeti);
        var kategori = (await yonetimServisi.Kategoriler.ListeleAsync()).First();
        var kayit = await yonetimServisi.Firsatlar.EkleAsync(new(kategori.Id, "Ortak katalog ilanı", "Örnek kurum", "Uzaktan", "Yönetimden eklenen örnek",
            DateOnly.FromDateTime(DateTime.Today).AddDays(30), "https://example.org/ortak-katalog"));
        await form.YenileTumAsync();
        Assert.Contains("1 fırsat", form.YonetimOzeti);
        var ogrenciServisi = Program.ServisleriOlustur(options);
        Assert.Equal(kayit.Id, Assert.Single((await ogrenciServisi.Firsatlar.AraAsync(new())).Kayitlar).Id);
        await yonetimServisi.Firsatlar.GuncelleAsync(kayit.Id, kayit.Surum,
            new(kategori.Id, "Güncel ilan", "Örnek kurum", "Ankara", "Güncel açıklama", kayit.SonBasvuruTarihi, kayit.KaynakBaglantisi));
        Assert.Equal("Güncel ilan", (await ogrenciServisi.Firsatlar.GetirAsync(kayit.Id)).Baslik);
    });

    [Fact]
    public Task Ornek_firsatlar_normal_katalogda_tekrarlanmaz_ve_ogrenci_olusturmaz() => StaAsync(async () =>
    {
        using var alan = new GeciciAlan();
        var options = SqliteBaglantisi.Secenekler(Path.Combine(alan.Dizin, "ornekler.db"));
        await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
        var servis = Program.ServisleriOlustur(options);
        var kategori = (await servis.Kategoriler.ListeleAsync()).First();
        var mevcut = await servis.Firsatlar.EkleAsync(new(kategori.Id, "Korunacak ilan", "Yerel kurum", "Ankara", "Mevcut katalog kaydı",
            DateOnly.FromDateTime(DateTime.Today).AddDays(60), "https://example.org/mevcut"));
        Assert.Equal(8, (await DemoVerisi.FirsatlariEkleAsync(servis)).Count);
        Assert.Empty(await DemoVerisi.FirsatlariEkleAsync(servis));
        var sonuc = await servis.Firsatlar.AraAsync(new(Gorunum: FirsatGorunumu.Tum, SayfaBoyutu: 200));
        Assert.Equal(9, sonuc.Toplam);
        Assert.Contains(sonuc.Kayitlar, x => x.Id == mevcut.Id && x.Aciklama == "Mevcut katalog kaydı");
        Assert.All(sonuc.Kayitlar.Where(x => x.Id != mevcut.Id), x => Assert.Contains("Gerçek ilan değildir", x.Aciklama));
        Assert.Empty(await servis.Ogrenciler.ListeleAsync());
    });

    [Fact]
    public Task Bos_veritabaninda_ana_ekran_acilir() => StaAsync(async () =>
    {
        using var alan = new GeciciAlan();
        var options = SqliteBaglantisi.Secenekler(Path.Combine(alan.Dizin, "bos.db"));
        await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
        using var form = new AnaForm(Program.ServisleriOlustur(options));
        await form.YenileTumAsync();
        Assert.Empty(await Program.ServisleriOlustur(options).Ogrenciler.ListeleAsync());
    });

    [Fact]
    public Task Pdf_turkce_icerigi_ve_coklu_sayfalari_korur() => StaAsync(() =>
    {
        using var alan = new GeciciAlan();
        var dosya = Path.Combine(alan.Dizin, "rapor.pdf");
        var satirlar = Enumerable.Range(1, 90).Select(i => new FirsatRaporSatiri("Eğitim", $"Öğrenci için fırsat {i} - C# uygulama geliştirme atölyesi",
            "Örnek Öğrenme Merkezi", "Elazığ", "20.02.2027", "https://example.org/kariyer-demo/" + i)).ToList();
        PdfRaporu.Yaz(satirlar, "Türkçe kariyer raporu", dosya);
        using var pdf = PdfDocument.Open(dosya);
        Assert.True(pdf.NumberOfPages >= 2);
        var metin = string.Join("\n", pdf.GetPages().Select(page => ContentOrderTextExtractor.GetText(page)));
        Assert.Contains("Türkçe kariyer raporu", metin);
        Assert.Contains("Elazığ", metin);
        Assert.Contains("Öğrenci", metin);
        Assert.Contains("90", metin);
        var bosluksuz = string.Concat(metin.Where(c => !char.IsWhiteSpace(c)));
        Assert.Contains("Öğrenciiçinfırsat90-C#uygulamageliştirmeatölyesi", bosluksuz);
        Assert.Contains("https://example.org/kariyer-demo/90", bosluksuz);
        Assert.InRange((double)pdf.GetPage(1).Width, 840, 843); // A4 yatay
        // İsteğe bağlı: testten geçen sentetik raporu yerel teslim çıktısı olarak sakla.
        var ornekDosya = Environment.GetEnvironmentVariable("KARIYERPUSULASI_ORNEK_PDF");
        if (!string.IsNullOrWhiteSpace(ornekDosya)) File.Copy(dosya, Path.GetFullPath(ornekDosya), overwrite: true);
        return Task.CompletedTask;
    });

    [Fact]
    public Task Duzenleme_formu_kaydet_dugmesi_servise_ulastirir() => StaAsync(async () =>
    {
        using var alan = new GeciciAlan();
        var options = SqliteBaglantisi.Secenekler(Path.Combine(alan.Dizin, "duzenleme.db"));
        await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
        var servis = Program.ServisleriOlustur(options);
        using var form = new DuzenlemeFormu("Test kategori ekle");
        var ad = form.Metin("Kategori adı", "", 50);
        form.Kaydet(async () => { await servis.Kategoriler.EkleAsync(ad.Text); });
        var kapandi = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        form.FormClosed += (_, _) => kapandi.TrySetResult();
        form.Show();
        ad.Text = "Gönüllülük";
        var dugme = form.Controls.OfType<FlowLayoutPanel>().SelectMany(x => x.Controls.OfType<DevExpress.XtraEditors.SimpleButton>()).Single(x => x.Text == "Kaydet");
        dugme.PerformClick();
        await kapandi.Task.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.Contains(await servis.Kategoriler.ListeleAsync(), x => x.Ad == "Gönüllülük");
    });

    [Fact]
    public Task Ogrenci_kartlari_arama_ve_kendi_favorileri_calismali() => StaAsync(async () =>
    {
        using var alan = new GeciciAlan();
        var options = SqliteBaglantisi.Secenekler(Path.Combine(alan.Dizin, "ogrenci.db"));
        await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
        var servis = Program.ServisleriOlustur(options, demo: true);
        await DemoVerisi.HazirlaAsync(servis);
        var oturum = await servis.Hesaplar.DemoGirisiAsync();
        using var form = new OgrenciAnaForm(servis, oturum, true);
        form.Show();
        await BekleAsync(() => !form.Yukleniyor && form.GosterilenFirsatlar.Count == 8);
        var hesapDugmesi = Assert.Single(AltKontroller(form).OfType<SimpleButton>(), x => x.Text == "Çıkış yap");
        Assert.True(hesapDugmesi.Height >= 30 && hesapDugmesi.Bottom <= hesapDugmesi.Parent!.ClientSize.Height,
            "Hesap düğmesi başlık alanında tam görünmelidir.");
        var ekranBasligi = Assert.Single(AltKontroller(form).OfType<Label>(), x => x.Text == "Fırsatları keşfet");
        Assert.True(ekranBasligi.Right <= hesapDugmesi.Parent!.Left, "Başlık hesap düğmesinin üzerine taşmamalıdır.");
        Assert.DoesNotContain(AltKontroller(form).OfType<SimpleButton>(), x => x.Text is "Öğrenci ekle" or "Fırsat ekle" or "Kategori ekle");
        var arama = Assert.Single(AltKontroller(form).OfType<TextEdit>(), x => x.Name == "kesfet-arama");
        arama.Text = "csharp";
        Assert.Single(AltKontroller(form).OfType<SimpleButton>(), x => x.Text == "Fırsat ara").PerformClick();
        await BekleAsync(() => !form.Yukleniyor && form.GosterilenFirsatlar.Count == 3);
        Assert.Single(AltKontroller(form).OfType<SimpleButton>(), x => x.Text == "Favorilerim").PerformClick();
        await BekleAsync(() => !form.Yukleniyor && form.GosterilenFirsatlar.Count == 1);
        Assert.True(form.GosterilenFirsatlar[0].FavoriMi);
        form.Close();
    });

    [Fact]
    public Task Pusula_ai_ekrani_yanit_akisini_gosterir() => StaAsync(async () =>
    {
        using var alan = new GeciciAlan();
        var options = SqliteBaglantisi.Secenekler(Path.Combine(alan.Dizin, "ai.db"));
        await using (var db = new KariyerDbContext(options)) await db.Database.MigrateAsync();
        var servis = Program.ServisleriOlustur(options) with { Asistan = new TestAsistani() };
        using var form = new OgrenciAnaForm(servis);
        form.Show();
        await BekleAsync(() => !form.Yukleniyor && AltKontroller(form).Any(x => x.Name == "kesfet-arama"));
        Assert.Single(AltKontroller(form).OfType<SimpleButton>(), x => x.Text == "Pusula AI").PerformClick();
        await BekleAsync(() => !form.Yukleniyor && AltKontroller(form).Any(x => x.Name == "pusula-ai-soru"));
        Assert.Single(AltKontroller(form).OfType<MemoEdit>(), x => x.Name == "pusula-ai-soru").Text = "Staj planı hazırla";
        Assert.Single(AltKontroller(form).OfType<SimpleButton>(), x => x.Text == "Gönder").PerformClick();
        await BekleAsync(() => AltKontroller(form).OfType<RichTextBox>().Any(x => x.Text.Contains("Örnek kariyer yanıtı.")));
        form.Close();
    });

    private static IEnumerable<Control> AltKontroller(Control kontrol)
    {
        foreach (Control alt in kontrol.Controls)
        {
            yield return alt;
            foreach (var cocuk in AltKontroller(alt)) yield return cocuk;
        }
    }
    private static async Task BekleAsync(Func<bool> kosul)
    {
        for (var deneme = 0; deneme < 800; deneme++) { if (kosul()) return; await Task.Delay(25); }
        Assert.True(kosul(), "Beklenen öğrenci ekranı durumu oluşmadı.");
    }
    private sealed class TestAsistani : IKariyerAsistani
    {
        public Task<IReadOnlyList<YerelModel>> ModellerAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<YerelModel>>([new("test-local")]);
        public async IAsyncEnumerable<string> YanitlaAsync(string model, IReadOnlyList<SohbetMesaji> mesajlar, AsistanBaglami? baglam = null, [EnumeratorCancellation] CancellationToken ct = default)
        {
            await Task.Delay(1, ct); yield return "Örnek kariyer yanıtı.";
        }
    }

    [Fact]
    public Task Pdf_bos_sonucu_ve_yanlis_uzantiyi_reddeder() => StaAsync(() =>
    {
        using var alan = new GeciciAlan();
        Assert.Throws<ArgumentException>(() => PdfRaporu.Yaz(Array.Empty<FirsatRaporSatiri>(), "Boş", Path.Combine(alan.Dizin, "bos.pdf")));
        Assert.Throws<ArgumentException>(() => PdfRaporu.Yaz(new[] { new FirsatRaporSatiri("A", "B", "C", "D", "E", "F") }, "Örnek", Path.Combine(alan.Dizin, "yanlis.txt")));
        return Task.CompletedTask;
    });

    private sealed class GeciciAlan : IDisposable
    {
        private readonly string _kok = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "KariyerPusulasi-WindowsTests"));
        public string Dizin { get; }
        public GeciciAlan()
        {
            Dizin = Path.Combine(_kok, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Dizin);
        }
        public void Dispose()
        {
            if (!Path.GetFullPath(Dizin).StartsWith(_kok + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
            Directory.Delete(Dizin, true);
        }
    }
}
