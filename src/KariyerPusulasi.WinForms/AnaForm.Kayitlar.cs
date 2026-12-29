using DevExpress.XtraEditors;
using KariyerPusulasi.Domain;

namespace KariyerPusulasi.WinForms;

internal sealed partial class AnaForm
{
    private void KayitArayuzunuKur()
    {
        Eylem(_kategoriPanel, "Kategori ekle", () => KategoriDuzenleAsync(null));
        Eylem(_kategoriPanel, "Düzenle", () => KategoriDuzenleAsync(_kategoriPanel.Secili<Kategori>()));
        Eylem(_kategoriPanel, "Sil", async () =>
        {
            var kayit = _kategoriPanel.Secili<Kategori>();
            if (!SilmeOnayi($"'{kayit.Ad}' kategorisi silinsin mi?")) return;
            await _servis.Kategoriler.SilAsync(kayit.Id, kayit.Surum);
            await YenileTumAsync();
        });
        Eylem(_ogrenciPanel, "Öğrenci ekle", () => OgrenciDuzenleAsync(null));
        Eylem(_ogrenciPanel, "Düzenle", () => OgrenciDuzenleAsync(_ogrenciPanel.Secili<Ogrenci>()));
        Eylem(_ogrenciPanel, "Sil", async () =>
        {
            var kayit = _ogrenciPanel.Secili<Ogrenci>();
            if (!SilmeOnayi($"'{kayit.AdSoyad}' öğrenci kaydı silinsin mi?")) return;
            await _servis.Ogrenciler.SilAsync(kayit.Id, kayit.Surum);
            await YenileTumAsync();
        });
        Eylem(_ogrenciPanel, "Aktif öğrenci yap", () =>
        {
            _secimYukleniyor = true;
            try { _aktifOgrenci.EditValue = _ogrenciPanel.Secili<Ogrenci>().Id; }
            finally { _secimYukleniyor = false; }
            return YenileOgrenciBaglantilariAsync();
        });
        _kategoriPanel.Gorunum.DoubleClick += async (_, _) => await CalistirAsync(() => KategoriDuzenleAsync(_kategoriPanel.Secili<Kategori>()));
        _ogrenciPanel.Gorunum.DoubleClick += async (_, _) => await CalistirAsync(() => OgrenciDuzenleAsync(_ogrenciPanel.Secili<Ogrenci>()));
    }

    private async Task KategoriDuzenleAsync(Kategori? kayit)
    {
        using var form = new DuzenlemeFormu(kayit is null ? "Kategori ekle" : "Kategori düzenle");
        form.MinimumSize = new Size(500, 180);
        form.ClientSize = new Size(600, 190);
        var ad = form.Metin("Kategori adı", kayit?.Ad ?? "", 50);
        form.Kaydet(async () =>
        {
            if (kayit is null) await _servis.Kategoriler.EkleAsync(ad.Text);
            else await _servis.Kategoriler.GuncelleAsync(kayit.Id, kayit.Surum, ad.Text);
        });
        if (form.ShowDialog(this) == DialogResult.OK) await YenileTumAsync();
    }

    private async Task OgrenciDuzenleAsync(Ogrenci? kayit)
    {
        using var form = new DuzenlemeFormu(kayit is null ? "Öğrenci ekle" : "Öğrenci düzenle");
        var no = form.Metin("Öğrenci numarası", kayit?.OgrenciNo ?? "", 30);
        var ad = form.Metin("Ad soyad", kayit?.AdSoyad ?? "", 100);
        var bolum = form.Metin("Bölüm", kayit?.Bolum ?? "", 100);
        var sinif = form.Alan("Sınıf", new SpinEdit { Value = kayit?.Sinif ?? 1, Properties = { IsFloatValue = false, MinValue = 1, MaxValue = 6 } });
        var eposta = form.Metin("E-posta (isteğe bağlı)", kayit?.Eposta ?? "", 254);
        var sehir = form.Metin("Tercih edilen şehir", kayit?.TercihSehir ?? "", 100);
        var ilgi = form.UzunMetin("İlgi alanları", kayit?.IlgiAlanlari ?? "", 1000);
        form.Kaydet(async () =>
        {
            var girdi = new KariyerPusulasi.Application.OgrenciGirdisi(no.Text, ad.Text, bolum.Text, (int)sinif.Value, eposta.Text, ilgi.Text, sehir.Text);
            if (kayit is null) await _servis.Ogrenciler.EkleAsync(girdi);
            else await _servis.Ogrenciler.GuncelleAsync(kayit.Id, kayit.Surum, girdi);
        });
        if (form.ShowDialog(this) == DialogResult.OK) await YenileTumAsync();
    }
}
