using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed partial class OgrenciAnaForm
{
    private string? PdfDosyasiSec(string baslik)
    {
        var dizin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KariyerPusulasiRaporlari");
        Directory.CreateDirectory(dizin);
        using var dialog = new SaveFileDialog { Title = baslik, Filter = "PDF raporu|*.pdf", DefaultExt = "pdf", AddExtension = true, OverwritePrompt = true, InitialDirectory = dizin, FileName = "KariyerPusulasi-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".pdf" };
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }
    private async Task FirsatListesiPdfAsync()
    {
        var filtre = _filtre with { OgrenciId = _oturum?.OgrenciId, SayfaNo = 1, SayfaBoyutu = 200 };
        var ilk = await _servis.Firsatlar.AraAsync(filtre);
        if (ilk.Toplam == 0) throw new ArgumentException("Raporlanacak fırsat bulunamadı.");
        if (ilk.Toplam > 10000) throw new ArgumentException("Rapor için filtrelerini daralt. En çok 10000 fırsat aktarılabilir.");
        var dosya = PdfDosyasiSec("Fırsat listesini kaydet"); if (dosya is null) return;
        var firsatlar = ilk.Kayitlar.ToList();
        for (var no = 2; firsatlar.Count < ilk.Toplam; no++)
        {
            var devam = await _servis.Firsatlar.AraAsync(filtre with { SayfaNo = no });
            if (devam.Kayitlar.Count == 0) break;
            firsatlar.AddRange(devam.Kayitlar);
        }
        PdfRaporu.Yaz(firsatlar.Select(x => new FirsatRaporSatiri(x.Kategori, x.Baslik, x.Kurum, x.Sehir, x.SonBasvuruTarihi.ToString("dd.MM.yyyy"), x.KaynakBaglantisi)).ToList(), "Kariyer fırsatları", dosya);
    }
    private async Task BasvurularimPdfAsync()
    {
        var basvurular = await Portal!.BasvurularAsync();
        if (basvurular.Count == 0) throw new ArgumentException("Raporlanacak başvuru takibin yok.");
        var dosya = PdfDosyasiSec("Başvurularımı kaydet"); if (dosya is null) return;
        PdfRaporu.Yaz(basvurular.Select(x => new BasvuruRaporSatiri(x.Baslik, x.Kurum, ArayuzAraclari.DurumAdi(x.Durum), x.BasvuruTarihi?.ToString("dd.MM.yyyy") ?? "—", x.Notlar)).ToList(), "Başvurularım", dosya);
    }
}
