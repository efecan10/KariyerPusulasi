using KariyerPusulasi.Application;
using KariyerPusulasi.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace KariyerPusulasi.WinForms;

static class Program
{
    private static readonly HttpClient OllamaHttp = new() { BaseAddress = new Uri("http://127.0.0.1:11434/"), Timeout = Timeout.InfiniteTimeSpan };
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    internal static int Main(string[] args)
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("tr-TR");
        ApplicationConfiguration.Initialize();
        try
        {
            var demo = args.Contains("--demo", StringComparer.OrdinalIgnoreCase);
            var dosya = demo ? Path.Combine(Path.GetDirectoryName(SqliteBaglantisi.VarsayilanDosya)!, "demo.db") : SqliteBaglantisi.VarsayilanDosya;
            var options = SqliteBaglantisi.Secenekler(dosya);
            using (var db = new KariyerDbContext(options))
                db.Database.Migrate();
            var servisler = ServisleriOlustur(options, demo);
            if (args.Contains("--ornekleri-ekle", StringComparer.OrdinalIgnoreCase))
                DemoVerisi.FirsatlariEkleAsync(servisler).GetAwaiter().GetResult();
            if (args.Contains("--hazirla-ve-cik", StringComparer.OrdinalIgnoreCase)) return 0;
            if (demo) DemoVerisi.HazirlaAsync(servisler).GetAwaiter().GetResult();
            if (args.Contains("--yonetim", StringComparer.OrdinalIgnoreCase))
                System.Windows.Forms.Application.Run(new AnaForm(servisler, demo));
            else
            {
                var oturum = demo ? servisler.Hesaplar.DemoGirisiAsync().GetAwaiter().GetResult() : null;
                System.Windows.Forms.Application.Run(new OgrenciAnaForm(servisler, oturum, demo));
            }
            return 0;
        }
        catch (Exception)
        {
            MessageBox.Show("Uygulama başlatılamadı. DevExpress 26.2 bileşenlerini, yerel veri klasörünün yazma iznini ve veritabanının kullanılabilirliğini kontrol edin.",
                "KariyerPusulasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        }
    }    

    internal static UygulamaServisleri ServisleriOlustur(DbContextOptions<KariyerDbContext> options, bool demo = false)
    {
        var fabrika = new SqliteKariyerOturumuFabrikasi(options);
        return new(new(fabrika), new(fabrika), new(fabrika), new(fabrika),
            new(fabrika, new MlNetOneriMotoru()), new(fabrika, new KuralTabanliOneriMotoru()), fabrika,
            new(fabrika, new IdentityParolaDogrulayici(), demo: demo), new KariyerPusulasi.Infrastructure.OllamaKariyerAsistani(OllamaHttp));
    }
}
