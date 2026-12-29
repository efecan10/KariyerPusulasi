using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;

namespace KariyerPusulasi.WinForms;

internal sealed record OneriSatiri(Guid Id, string Baslik, string Kategori, string Kurum, string Sehir,
    DateOnly SonBasvuruTarihi, float Puan, string Gerekce, string Yontem);

internal sealed partial class AnaForm
{
    private readonly ComboBoxEdit _oneriYontemi = new() { Width = 240 };

    private void EtkilesimArayuzunuKur()
    {
        Eylem(_favoriPanel, "Favoriden kaldır", async () =>
        {
            var kayit = _favoriPanel.Secili<FavoriSatiri>();
            if (!SilmeOnayi($"'{kayit.Baslik}' favorilerden kaldırılsın mı?")) return;
            await _servis.Etkilesimler.FavoriSilAsync(kayit.Id, kayit.Surum);
            await YenileOgrenciBaglantilariAsync();
        });
        Eylem(_favoriPanel, "Başvuru takibi başlat", async () =>
        {
            await _servis.Etkilesimler.BasvuruEkleAsync(OgrenciSec(), _favoriPanel.Secili<FavoriSatiri>().FirsatId);
            await YenileOgrenciBaglantilariAsync();
        });
        Eylem(_basvuruPanel, "Durum / not düzenle", () => BasvuruDuzenleAsync(_basvuruPanel.Secili<BasvuruSatiri>()));
        Eylem(_basvuruPanel, "Takip kaydını sil", async () =>
        {
            var kayit = _basvuruPanel.Secili<BasvuruSatiri>();
            if (!SilmeOnayi($"'{kayit.Baslik}' başvuru takip kaydı silinsin mi? Kurumdaki gerçek başvurunuz iptal edilmez.")) return;
            await _servis.Etkilesimler.BasvuruSilAsync(kayit.Id, kayit.Surum);
            await YenileOgrenciBaglantilariAsync();
        });
        Eylem(_basvuruPanel, "Başvuruları PDF yap", BasvuruPdfAsync);
        _basvuruPanel.Gorunum.DoubleClick += async (_, _) => await CalistirAsync(() => BasvuruDuzenleAsync(_basvuruPanel.Secili<BasvuruSatiri>()));
        _oneriYontemi.Properties.Items.AddRange(new[] { "ML.NET içerik benzerliği", "Kural tabanlı referans" });
        _oneriYontemi.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _oneriYontemi.SelectedIndex = 0;
        _oneriPanel.Araclar.Controls.Add(_oneriYontemi);
        Eylem(_oneriPanel, "Önerileri getir", async () =>
        {
            var motor = _oneriYontemi.SelectedIndex == 1 ? _servis.KuralOnerileri : _servis.MlOnerileri;
            _oneriler = await motor.GetirAsync(OgrenciSec(), 20);
            _oneriPanel.Yukle(_oneriler.Select(x => new OneriSatiri(x.Firsat.Id, x.Firsat.Baslik, x.Firsat.Kategori,
                x.Firsat.Kurum, x.Firsat.Sehir, x.Firsat.SonBasvuruTarihi, x.Puan, x.Gerekce, x.Yontem)));
        });
        Eylem(_oneriPanel, "Favoriye ekle", async () =>
        {
            var kayit = _oneriPanel.Secili<OneriSatiri>();
            await _servis.Etkilesimler.FavoriEkleAsync(OgrenciSec(), kayit.Id);
            await YenileOgrenciBaglantilariAsync();
        });
        Eylem(_oneriPanel, "Fırsatı incele", () =>
        {
            var kayit = _oneriPanel.Secili<OneriSatiri>();
            return FirsatDuzenleAsync(_oneriler.First(x => x.Firsat.Id == kayit.Id).Firsat);
        });
        var aciklama = new LabelControl { Text = "Puan içerik uyumunu gösterir; kabul olasılığı değildir. Süresi geçmiş ve takibe alınmış fırsatlar önerilmez.", Dock = DockStyle.Bottom, Height = 36 };
        _oneriPanel.Controls.Add(aciklama);
        aciklama.BringToFront();
    }

    private async Task BasvuruDuzenleAsync(BasvuruSatiri kayit)
    {
        using var form = new DuzenlemeFormu("Başvuru durumu / notları");
        form.ClientSize = new Size(720, 500);
        var baslik = form.Metin("Fırsat", kayit.Baslik, 150);
        baslik.Properties.ReadOnly = true;
        var durum = form.Alan("Durum", new ComboBoxEdit());
        durum.Properties.Items.AddRange(Enum.GetValues<BasvuruDurumu>().Select(x => ArayuzAraclari.DurumAdi(x)).ToArray());
        durum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        durum.SelectedIndex = (int)kayit.Durum;
        var tarih = form.Alan("Başvuru tarihi", ArayuzAraclari.Tarih(kayit.BasvuruTarihi));
        var notlar = form.UzunMetin("Notlar", kayit.Notlar, 2000, 140);
        form.Alan("Durum akışı", new LabelControl { Text = "Hazırlanıyor → Başvuruldu → Görüşme / Kabul / Ret\nGeri çekilme desteklenir. Son durumdan geriye dönülmez.", AutoSizeMode = LabelAutoSizeMode.None }, 58);
        form.Kaydet(() => _servis.Etkilesimler.BasvuruGuncelleAsync(kayit.Id, kayit.Surum,
            (BasvuruDurumu)durum.SelectedIndex, ArayuzAraclari.TarihOku(tarih), notlar.Text));
        if (form.ShowDialog(this) == DialogResult.OK) await YenileOgrenciBaglantilariAsync();
    }
}
