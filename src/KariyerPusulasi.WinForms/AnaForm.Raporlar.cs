using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed record FirsatRaporSatiri(string Kategori, string Fırsat, string Kurum, string Şehir, string SonBaşvuru, string Kaynak);
internal sealed record BasvuruRaporSatiri(string Fırsat, string Kurum, string Durum, string BaşvuruTarihi, string Notlar);

internal sealed partial class AnaForm
{
    private string? RaporDosyasi(string ad)
    {
        var dizin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KariyerPusulasiRaporlari");
        Directory.CreateDirectory(dizin);
        using var dialog = new SaveFileDialog
        {
            Title = "PDF raporunu kaydet", Filter = "PDF raporu (*.pdf)|*.pdf", DefaultExt = "pdf", AddExtension = true,
            OverwritePrompt = true, InitialDirectory = dizin, FileName = ad + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".pdf"
        };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    private async Task FirsatPdfAsync()
    {
        var sonuc = await _servis.Firsatlar.AraAsync(_uygulananFiltre with { SayfaNo = 1, SayfaBoyutu = 200 });
        if (sonuc.Toplam == 0) throw new ArgumentException("Raporlanacak fırsat yok.");
        if (sonuc.Toplam > 10000) throw new ArgumentException("Rapor için filtreleri daraltın. Bir raporda en çok 10000 fırsat olabilir.");
        var dosya = RaporDosyasi("firsatlar");
        if (dosya is null) return;
        var satirlar = sonuc.Kayitlar.ToList();
        for (var sayfa = 2; satirlar.Count < sonuc.Toplam; sayfa++)
        {
            var devam = await _servis.Firsatlar.AraAsync(_uygulananFiltre with { SayfaNo = sayfa, SayfaBoyutu = 200 });
            if (devam.Kayitlar.Count == 0) break;
            satirlar.AddRange(devam.Kayitlar);
        }
        var rapor = satirlar.Select(x => new FirsatRaporSatiri(x.Kategori, x.Baslik, x.Kurum, x.Sehir,
            x.SonBasvuruTarihi.ToString("dd.MM.yyyy"), x.KaynakBaglantisi)).ToList();
        PdfRaporu.Yaz(rapor, "Filtrelenmiş fırsatlar", dosya);
    }

    private async Task BasvuruPdfAsync()
    {
        var basvurular = await _servis.Etkilesimler.BasvurularAsync(OgrenciSec());
        if (basvurular.Count == 0) throw new ArgumentException("Seçili öğrencinin raporlanacak başvurusu yok.");
        var dosya = RaporDosyasi("basvurular");
        if (dosya is null) return;
        // Öğrenci numarası ve e-posta rapora eklenmez; başvuru notlarını kullanıcı gözden geçirmelidir.
        var rapor = basvurular.Select(x => new BasvuruRaporSatiri(x.Baslik, x.Kurum, ArayuzAraclari.DurumAdi(x.Durum),
            x.BasvuruTarihi?.ToString("dd.MM.yyyy") ?? "—", x.Notlar)).ToList();
        PdfRaporu.Yaz(rapor, "Seçili öğrencinin başvuru takibi", dosya);
    }
}
