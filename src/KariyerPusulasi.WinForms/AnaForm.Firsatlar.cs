using System.Diagnostics;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed partial class AnaForm
{
    private readonly TextEdit _filtreMetin = new() { Width = 180 };
    private readonly LookUpEdit _filtreKategori = ArayuzAraclari.Secim([new(Guid.Empty, "Tüm kategoriler")]);
    private readonly TextEdit _filtreKurum = new() { Width = 125 };
    private readonly TextEdit _filtreSehir = new() { Width = 110 };
    private readonly ComboBoxEdit _filtreGorunum = new() { Width = 130 };
    private readonly DateEdit _filtreBaslangic = ArayuzAraclari.Tarih();
    private readonly DateEdit _filtreBitis = ArayuzAraclari.Tarih();
    private readonly CheckEdit _sadeceFavori = new() { Text = "Yalnızca favorilerim", Width = 160 };
    private readonly LabelControl _sayfaBilgisi = new() { Width = 390, Height = 30, AutoSizeMode = LabelAutoSizeMode.None };
    private FirsatFiltresi _uygulananFiltre = new();
    private int _sayfa = 1;
    private int _toplamFirsat;

    private void FirsatArayuzunuKur()
    {
        _filtreMetin.Properties.NullValuePrompt = "Başlık / açıklama";
        _filtreKurum.Properties.NullValuePrompt = "Kurum";
        _filtreSehir.Properties.NullValuePrompt = "Şehir";
        _filtreGorunum.Properties.Items.AddRange(new[] { "Aktif fırsatlar", "Tüm fırsatlar", "Süresi geçmiş" });
        _filtreGorunum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _filtreGorunum.SelectedIndex = 0;
        _firsatPanel.Araclar.Height = 160;
        var filtreSatiri = new FlowLayoutPanel { Width = 1250, Height = 38, WrapContents = false };
        filtreSatiri.Controls.AddRange([_filtreMetin, _filtreKategori, _filtreKurum, _filtreSehir, _filtreGorunum, _sadeceFavori]);
        _firsatPanel.Araclar.Controls.Add(filtreSatiri);
        _firsatPanel.Araclar.SetFlowBreak(filtreSatiri, true);
        var tarihSatiri = new FlowLayoutPanel { Width = 1250, Height = 38, WrapContents = false };
        tarihSatiri.Controls.Add(new LabelControl { Text = "Son başvuru aralığı:", Width = 130, Height = 28, AutoSizeMode = LabelAutoSizeMode.None });
        tarihSatiri.Controls.Add(_filtreBaslangic);
        tarihSatiri.Controls.Add(_filtreBitis);
        tarihSatiri.Controls.Add(ArayuzAraclari.Dugme("Uygula", async (_, _) => await CalistirAsync(async () => { _sayfa = 1; await FirsatYukleAsync(); })));
        tarihSatiri.Controls.Add(ArayuzAraclari.Dugme("Temizle", async (_, _) => await CalistirAsync(async () =>
        {
            _filtreMetin.Text = _filtreKurum.Text = _filtreSehir.Text = "";
            _filtreKategori.EditValue = Guid.Empty;
            _filtreBaslangic.EditValue = _filtreBitis.EditValue = null;
            _filtreGorunum.SelectedIndex = 0;
            _sadeceFavori.Checked = false;
            _sayfa = 1;
            await FirsatYukleAsync();
        })));
        tarihSatiri.Controls.Add(ArayuzAraclari.Dugme("Önceki", async (_, _) => await CalistirAsync(async () => { if (_sayfa > 1) _sayfa--; await FirsatYukleAsync(); })));
        tarihSatiri.Controls.Add(ArayuzAraclari.Dugme("Sonraki", async (_, _) => await CalistirAsync(async () => { if (_sayfa * 50 < _toplamFirsat) _sayfa++; await FirsatYukleAsync(); })));
        tarihSatiri.Controls.Add(_sayfaBilgisi);
        _firsatPanel.Araclar.Controls.Add(tarihSatiri);
        _firsatPanel.Araclar.SetFlowBreak(tarihSatiri, true);
        Eylem(_firsatPanel, "Fırsat ekle", () => FirsatDuzenleAsync(null));
        Eylem(_firsatPanel, "Ayrıntı / düzenle", () => FirsatDuzenleAsync(_firsatPanel.Secili<FirsatSatiri>()));
        Eylem(_firsatPanel, "Sil", async () =>
        {
            var kayit = _firsatPanel.Secili<FirsatSatiri>();
            if (!SilmeOnayi($"'{kayit.Baslik}' fırsatı silinsin mi?")) return;
            await _servis.Firsatlar.SilAsync(kayit.Id, kayit.Surum);
            await YenileTumAsync();
        });
        Eylem(_firsatPanel, "Favoriye ekle", async () =>
        {
            await _servis.Etkilesimler.FavoriEkleAsync(OgrenciSec(), _firsatPanel.Secili<FirsatSatiri>().Id);
            await YenileOgrenciBaglantilariAsync();
        });
        Eylem(_firsatPanel, "Başvuru takibi başlat", async () =>
        {
            await _servis.Etkilesimler.BasvuruEkleAsync(OgrenciSec(), _firsatPanel.Secili<FirsatSatiri>().Id);
            await YenileOgrenciBaglantilariAsync();
            XtraMessageBox.Show(this, "Takip kaydı oluşturuldu. Kurumun sitesinde başvurunuzu ayrıca tamamlayın.", "Başvuru takibi");
        });
        Eylem(_firsatPanel, "Kaynağı aç", () => { KaynakAc(_firsatPanel.Secili<FirsatSatiri>().KaynakBaglantisi); return Task.CompletedTask; });
        Eylem(_firsatPanel, "Filtreli sonuçları PDF yap", FirsatPdfAsync);
        _firsatPanel.Gorunum.DoubleClick += async (_, _) => await CalistirAsync(() => FirsatDuzenleAsync(_firsatPanel.Secili<FirsatSatiri>()));
    }

    private async Task FirsatYukleAsync()
    {
        var kategori = ArayuzAraclari.Kimlik(_filtreKategori);
        var gorunum = _filtreGorunum.SelectedIndex switch { 1 => FirsatGorunumu.Tum, 2 => FirsatGorunumu.SuresiGecmis, _ => FirsatGorunumu.Aktif };
        _uygulananFiltre = new(_filtreMetin.Text, kategori == Guid.Empty ? null : kategori, _filtreKurum.Text, _filtreSehir.Text,
            gorunum, ArayuzAraclari.TarihOku(_filtreBaslangic), ArayuzAraclari.TarihOku(_filtreBitis), AktifOgrenci,
            _sadeceFavori.Checked && AktifOgrenci.HasValue, _sayfa);
        var sonuc = await _servis.Firsatlar.AraAsync(_uygulananFiltre);
        if (sonuc.Toplam > 0 && sonuc.Kayitlar.Count == 0 && _sayfa > 1)
        {
            _sayfa = Math.Max(1, (int)Math.Ceiling(sonuc.Toplam / 50.0));
            _uygulananFiltre = _uygulananFiltre with { SayfaNo = _sayfa };
            sonuc = await _servis.Firsatlar.AraAsync(_uygulananFiltre);
        }
        _toplamFirsat = sonuc.Toplam;
        _firsatPanel.Yukle(sonuc.Kayitlar);
        _sayfaBilgisi.Text = $"{sonuc.Toplam} kayıt · Sayfa {_sayfa}/{Math.Max(1, (int)Math.Ceiling(sonuc.Toplam / 50.0))}";
    }

    private async Task FirsatDuzenleAsync(FirsatSatiri? kayit)
    {
        if (_kategoriler.Count == 0) throw new ArgumentException("Önce Kategoriler sekmesinden kategori ekleyin.");
        using var form = new DuzenlemeFormu(kayit is null ? "Fırsat ekle" : "Fırsat ayrıntıları / düzenle");
        form.ClientSize = new Size(740, 660);
        var kategori = form.Alan("Kategori", ArayuzAraclari.Secim(_kategoriler.Select(x => new Secenek(x.Id, x.Ad)), kayit?.KategoriId));
        var baslik = form.Metin("Başlık", kayit?.Baslik ?? "", 150);
        var kurum = form.Metin("Kurum", kayit?.Kurum ?? "", 150);
        var sehir = form.Metin("Şehir / Uzaktan", kayit?.Sehir ?? "", 100);
        var tarih = form.Alan("Son başvuru tarihi", ArayuzAraclari.Tarih(kayit?.SonBasvuruTarihi ?? DateOnly.FromDateTime(DateTime.Today).AddDays(30)));
        var kaynak = form.Metin("Kaynak bağlantısı", kayit?.KaynakBaglantisi ?? "https://", 2048);
        var aciklama = form.UzunMetin("Açıklama", kayit?.Aciklama ?? "", 5000, 180);
        form.Kaydet(async () =>
        {
            var sonTarih = ArayuzAraclari.TarihOku(tarih) ?? throw new ArgumentException("Son başvuru tarihini seçin.");
            var girdi = new FirsatGirdisi(ArayuzAraclari.Kimlik(kategori), baslik.Text, kurum.Text, sehir.Text, aciklama.Text, sonTarih, kaynak.Text);
            if (kayit is null) await _servis.Firsatlar.EkleAsync(girdi);
            else await _servis.Firsatlar.GuncelleAsync(kayit.Id, kayit.Surum, girdi);
        });
        if (form.ShowDialog(this) == DialogResult.OK) await YenileTumAsync();
    }

    private static void KaynakAc(string url)
    {
        var guvenli = KariyerPusulasi.Domain.Dogrulama.KaynakUrl(url);
        Process.Start(new ProcessStartInfo(guvenli) { UseShellExecute = true });
    }
}
