using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;

namespace KariyerPusulasi.WinForms;

internal sealed record UygulamaServisleri(KategoriServisi Kategoriler, OgrenciServisi Ogrenciler,
    FirsatServisi Firsatlar, EtkilesimServisi Etkilesimler, OneriServisi MlOnerileri, OneriServisi KuralOnerileri,
    IKariyerOturumuFabrikasi Fabrika, OgrenciHesapServisi Hesaplar, IKariyerAsistani Asistan);

internal sealed partial class AnaForm : XtraForm
{
    private readonly UygulamaServisleri _servis;
    private readonly XtraTabControl _sekmeler = new() { Dock = DockStyle.Fill };
    private readonly LabelControl _durum = new() { Dock = DockStyle.Bottom, Height = 36, Padding = new Padding(12, 4, 12, 4), Text = "Hazırlanıyor…" };
    private readonly LabelControl _ozet = new() { AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Fill };
    private readonly LookUpEdit _aktifOgrenci = ArayuzAraclari.Secim([]);
    private readonly ListePaneli _firsatPanel = new();
    private readonly ListePaneli _ogrenciPanel = new();
    private readonly ListePaneli _kategoriPanel = new();
    private readonly ListePaneli _favoriPanel = new();
    private readonly ListePaneli _basvuruPanel = new();
    private readonly ListePaneli _oneriPanel = new();
    private IReadOnlyList<Kategori> _kategoriler = [];
    private IReadOnlyList<Ogrenci> _ogrenciler = [];
    private IReadOnlyList<OneriSonucu> _oneriler = [];
    private bool _mesgul;
    private bool _secimYukleniyor;
    private Guid? AktifOgrenci => ArayuzAraclari.Kimlik(_aktifOgrenci) is var id && id != Guid.Empty ? id : null;
    private Guid OgrenciSec() => AktifOgrenci ?? throw new ArgumentException("Önce üst bölümden bir öğrenci seçin. Öğrenci yoksa Öğrenciler sekmesinden ekleyin.");

    public AnaForm(UygulamaServisleri servis, bool demo = false)
    {
        _servis = servis;
        Text = "KariyerPusulası · Yönetim Paneli" + (demo ? " — Demo" : "");
        ClientSize = new Size(1380, 860);
        MinimumSize = new Size(1080, 700);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        Font = OgrenciTema.YaziTipi();
        var baslik = new Panel { Dock = DockStyle.Top, Height = 126, Padding = new Padding(14), BackColor = Color.FromArgb(24, 43, 67) };
        var marka = new LabelControl { Text = "KariyerPusulası  /  Yönetim Paneli", Dock = DockStyle.Top, Height = 44, AutoSizeMode = LabelAutoSizeMode.None };
        marka.Appearance.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        marka.Appearance.ForeColor = Color.White;
        var ustSatir = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, WrapContents = false };
        var ogrenciEtiket = new LabelControl { Text = "Aktif öğrenci", Width = 92, Height = 32, AutoSizeMode = LabelAutoSizeMode.None };
        ogrenciEtiket.Appearance.ForeColor = Color.White;
        _aktifOgrenci.Width = 300;
        _aktifOgrenci.AccessibleName = "Aktif öğrenci";
        _aktifOgrenci.Margin = new Padding(4, 5, 12, 4);
        ustSatir.Controls.Add(ogrenciEtiket);
        ustSatir.Controls.Add(_aktifOgrenci);
        ustSatir.Controls.Add(ArayuzAraclari.Dugme("Yenile (Ctrl+R)", async (_, _) => await CalistirAsync(YenileTumAsync)));
        if (!demo) ustSatir.Controls.Add(ArayuzAraclari.Dugme("Demo aç", (_, _) =>
        {
            var baslangic = new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = true };
            if (string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase))
                baslangic.ArgumentList.Add(typeof(Program).Assembly.Location);
            baslangic.ArgumentList.Add("--demo");
            baslangic.ArgumentList.Add("--yonetim");
            System.Diagnostics.Process.Start(baslangic);
        }));
        ustSatir.Controls.Add(ArayuzAraclari.Dugme("Hakkında", (_, _) => XtraMessageBox.Show(this,
            "KariyerPusulası Yönetim 1.2\nYerel kariyer kataloğu yönetimi.\n\nGeliştirme: Efecan Ön al ile OpenAI Codex (AI yardımı).\n\nÖğrenci uygulamasıyla aynı yerel veritabanını kullanır.\nWindows dosya izinlerine dayanır; sunucu yönetici girişi değildir.", "Hakkında")));
        _ozet.Width = 450;
        _ozet.Height = 32;
        _ozet.Appearance.ForeColor = Color.FromArgb(206, 220, 234);
        ustSatir.Controls.Add(_ozet);
        baslik.Controls.Add(marka);
        baslik.Controls.Add(ustSatir);
        EkleSekme("Fırsatlar", _firsatPanel);
        EkleSekme("Öğrenciler", _ogrenciPanel);
        EkleSekme("Kategoriler", _kategoriPanel);
        EkleSekme("Favoriler", _favoriPanel);
        EkleSekme("Başvurular", _basvuruPanel);
        EkleSekme("Öneriler", _oneriPanel);
        Controls.Add(_sekmeler);
        Controls.Add(baslik);
        Controls.Add(_durum);
        FirsatArayuzunuKur();
        KayitArayuzunuKur();
        EtkilesimArayuzunuKur();
        YonetimOzetiniKur();
        _aktifOgrenci.EditValueChanged += async (_, _) =>
        {
            if (!_secimYukleniyor) await CalistirAsync(YenileOgrenciBaglantilariAsync);
        };
        Shown += async (_, _) => await CalistirAsync(YenileTumAsync);
        KeyDown += async (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.R) { e.SuppressKeyPress = true; await CalistirAsync(YenileTumAsync); }
        };
        FormClosing += (_, e) => { if (_mesgul) e.Cancel = true; };
    }

    private void EkleSekme(string yazi, Control kontrol)
    {
        var sekme = new XtraTabPage { Text = yazi, Padding = new Padding(8) };
        sekme.Controls.Add(kontrol);
        _sekmeler.TabPages.Add(sekme);
    }

    private void Eylem(ListePaneli panel, string yazi, Func<Task> islem) =>
        panel.Araclar.Controls.Add(ArayuzAraclari.Dugme(yazi, async (_, _) => await CalistirAsync(islem)));

    private async Task CalistirAsync(Func<Task> islem)
    {
        if (_mesgul) return;
        _mesgul = true;
        _sekmeler.Enabled = _aktifOgrenci.Enabled = false;
        _durum.Text = "İşlem yürütülüyor…";
        try
        {
            await islem();
            _durum.Text = _ogrenciler.Count == 0
                ? "Başlamak için Öğrenciler sekmesinden bir öğrenci ekleyin. Örnekleri görmek için Demo aç düğmesini kullanabilirsiniz."
                : "Hazır · Değişiklikler bu bilgisayarda kalıcı olarak saklanır.";
        }
        catch (Exception ex) { _durum.Text = "İşlem tamamlanamadı."; ArayuzAraclari.HataGoster(this, ex); }
        finally { _mesgul = false; _sekmeler.Enabled = _aktifOgrenci.Enabled = true; }
    }

    internal async Task YenileTumAsync()
    {
        var onceki = AktifOgrenci;
        _kategoriler = await _servis.Kategoriler.ListeleAsync();
        _ogrenciler = await _servis.Ogrenciler.ListeleAsync();
        _kategoriPanel.Yukle(_kategoriler);
        _ogrenciPanel.Yukle(_ogrenciler);
        _secimYukleniyor = true;
        try
        {
            ArayuzAraclari.SecenekleriYukle(_aktifOgrenci, _ogrenciler.Select(x => new Secenek(x.Id, $"{x.AdSoyad} · {x.OgrenciNo}")), onceki);
            var kategoriId = ArayuzAraclari.Kimlik(_filtreKategori);
            ArayuzAraclari.SecenekleriYukle(_filtreKategori,
                new[] { new Secenek(Guid.Empty, "Tüm kategoriler") }.Concat(_kategoriler.Select(x => new Secenek(x.Id, x.Ad))), kategoriId);
        }
        finally { _secimYukleniyor = false; }
        await YenileOgrenciBaglantilariAsync();
        await YonetimOzetiniYenileAsync();
        _ozet.Text = $"{_ogrenciler.Count} öğrenci · {_kategoriler.Count} kategori";
        if (_ogrenciler.Count == 0) _durum.Text = "Başlamak için Öğrenciler sekmesinden bir öğrenci ekleyin.";
    }

    private async Task YenileOgrenciBaglantilariAsync()
    {
        await FirsatYukleAsync();
        if (AktifOgrenci is { } ogrenci)
        {
            _favoriPanel.Yukle(await _servis.Etkilesimler.FavorilerAsync(ogrenci));
            _basvuruPanel.Yukle(await _servis.Etkilesimler.BasvurularAsync(ogrenci));
        }
        else { _favoriPanel.Yukle(Array.Empty<FavoriSatiri>()); _basvuruPanel.Yukle(Array.Empty<BasvuruSatiri>()); }
        _oneriler = [];
        _oneriPanel.Yukle(Array.Empty<OneriSatiri>());
    }

    private bool SilmeOnayi(string aciklama) => XtraMessageBox.Show(this, aciklama + "\nBu işlem geri alınamaz.",
        "Silmeyi onayla", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
