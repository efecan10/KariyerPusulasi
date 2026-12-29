using KariyerPusulasi.Application;
using KariyerPusulasi.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace KariyerPusulasi.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        try
        {
            var options = SqliteBaglantisi.Secenekler(SqliteBaglantisi.VarsayilanDosya);
            using (var db = new KariyerDbContext(options))
                db.Database.Migrate();
            var servis = new KategoriServisi(new SqliteKariyerOturumuFabrikasi(options));
            System.Windows.Forms.Application.Run(new KategoriForm(servis));
        }
        catch (Exception)
        {
            MessageBox.Show("Uygulama başlatılamadı. Yerel veri klasörünün yazılabilir olduğunu ve veritabanının kullanılabilir olduğunu kontrol edin.",
                "KariyerPusulasi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }    
}
