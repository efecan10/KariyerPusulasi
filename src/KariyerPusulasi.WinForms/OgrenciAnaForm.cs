using DevExpress.XtraEditors;
using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;

namespace KariyerPusulasi.WinForms;

internal sealed partial class OgrenciAnaForm : XtraForm
{
    private readonly UygulamaServisleri _servis;
    private readonly bool _demo;
    private OgrenciOturumu? _oturum;
    private Ogrenci? _profil;
    private OgrenciPortalServisi? Portal => _oturum is null ? null : new(_servis.Fabrika, _oturum, _servis.Etkilesimler, _servis.Ogrenciler);
    private readonly Panel _icerik = new() { Dock = DockStyle.Fill, BackColor = OgrenciTema.Zemin, Padding = new Padding(28, 16, 20, 16) };
    private readonly Label _baslik = OgrenciTema.Etiket("Fırsatları keşfet", 21, stil: FontStyle.Bold);
    private readonly Label _hesapAdi = OgrenciTema.Etiket("Misafir", 10.5f, Color.White, FontStyle.Bold);
    private readonly Label _hesapAlt = OgrenciTema.Etiket("Kariyer yolculuğuna başla", 9, Color.FromArgb(166, 195, 195));
    private readonly Label _durum = OgrenciTema.Etiket("Hazır", 8.5f, OgrenciTema.Ikincil);
    private readonly SimpleButton _giris = OgrenciTema.Dugme("Giriş yap", true, 130);
    private readonly Dictionary<string, SimpleButton> _menu = [];
    private string _sayfa = "Keşfet";
    private bool _mesgul;
    private FirsatFiltresi _filtre = new(SayfaBoyutu: 12);
    private int _sayfaNo = 1;
    private IReadOnlyList<Kategori> _kategoriler = [];
    internal IReadOnlyList<FirsatSatiri> GosterilenFirsatlar { get; private set; } = [];
    internal bool Yukleniyor => _mesgul;

    public OgrenciAnaForm(UygulamaServisleri servis, OgrenciOturumu? oturum = null, bool demo = false)
    {
        _servis = servis; _oturum = oturum; _demo = demo;
        Text = "KariyerPusulasi · Öğrenci" + (demo ? " — Demo" : "");
        ClientSize = new Size(1420, 900);
        MinimumSize = new Size(1120, 820);
        Font = OgrenciTema.YaziTipi();
        BackColor = OgrenciTema.Zemin;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterScreen;
        var sol = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = OgrenciTema.Lacivert };
        var marka = OgrenciTema.Etiket("KP", 16, Color.White, FontStyle.Bold);
        marka.BackColor = OgrenciTema.Vurgu;
        marka.TextAlign = ContentAlignment.MiddleCenter;
        marka.SetBounds(26, 28, 56, 52);
        var isim = OgrenciTema.Etiket("KariyerPusulası", 14, Color.White, FontStyle.Bold);
        isim.SetBounds(26, 87, 202, 38);
        var alt = OgrenciTema.Etiket("BİR SONRAKİ ADIMIN", 8, Color.FromArgb(141, 176, 181), FontStyle.Bold);
        alt.SetBounds(27, 125, 195, 26);
        var gezinme = new FlowLayoutPanel { Location = new Point(18, 196), Size = new Size(200, 360), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        foreach (var ad in new[] { "Keşfet", "Favorilerim", "Başvurularım", "Bana Özel", "Pusula AI", "Profilim" })
        {
            var dugme = OgrenciTema.Dugme(ad, false, 194);
            dugme.Height = 46;
            dugme.Margin = new Padding(0, 0, 0, 9);
            dugme.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            dugme.Padding = new Padding(16, 0, 0, 0);
            _menu[ad] = dugme;
            dugme.Click += async (_, _) => await IslemAsync(async () => { _sayfaNo = 1; await SayfaGosterAsync(ad); });
            gezinme.Controls.Add(dugme);
        }
        var aiNot = OgrenciTema.Etiket("PUSULA AI\nKariyer danışmanın,\nbu bilgisayarda.", 10, Color.FromArgb(172, 211, 199));
        aiNot.SetBounds(28, 585, 180, 90);
        var hesap = new Panel { Dock = DockStyle.Bottom, Height = 112, Padding = new Padding(26, 12, 18, 12) };
        _hesapAdi.Dock = DockStyle.Top; _hesapAdi.Height = 32;
        _hesapAlt.Dock = DockStyle.Top; _hesapAlt.Height = 24;
        hesap.Controls.Add(_hesapAlt); hesap.Controls.Add(_hesapAdi);
        sol.Controls.AddRange([marka, isim, alt, gezinme, aiNot, hesap]);
        var govde = new Panel { Dock = DockStyle.Fill };
        var ust = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.White, Padding = new Padding(28, 12, 28, 10) };
        var yol = OgrenciTema.Etiket(demo ? "ÖĞRENCİ ALANI  /  DEMO VERİLERİ" : "ÖĞRENCİ ALANI", 8.5f, OgrenciTema.Ikincil, FontStyle.Bold);
        yol.SetBounds(28, 12, 600, 23);
        _baslik.SetBounds(28, 38, 740, 44);
        _baslik.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _baslik.AutoEllipsis = true;
        var hesapEylemi = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 166, Padding = new Padding(8, 14, 0, 0), WrapContents = false };
        _giris.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _giris.Size = new Size(130, 42);
        hesapEylemi.Controls.Add(_giris);
        _giris.Click += async (_, _) => await IslemAsync(GirisVeyaCikisAsync);
        ust.Controls.AddRange([yol, _baslik, hesapEylemi]);
        hesapEylemi.BringToFront();
        ust.Resize += (_, _) => _baslik.Width = Math.Max(200, hesapEylemi.Left - _baslik.Left - 16);
        _durum.Dock = DockStyle.Bottom; _durum.Height = 28; _durum.Padding = new Padding(28, 0, 0, 0);
        govde.Controls.Add(_icerik); govde.Controls.Add(_durum); govde.Controls.Add(ust);
        Controls.Add(govde); Controls.Add(sol);
        Shown += async (_, _) => await IslemAsync(YukleAsync);
        FormClosing += (_, e) => { if (_mesgul) e.Cancel = true; _asistanIptal?.Cancel(); };
    }

    internal async Task YukleAsync()
    {
        _kategoriler = await _servis.Kategoriler.ListeleAsync();
        if (Portal is { } portal) _profil = await portal.ProfilAsync();
        HesabiGoster();
        await SayfaGosterAsync(_sayfa);
    }
    private void HesabiGoster()
    {
        _hesapAdi.Text = _profil?.AdSoyad ?? "Misafir";
        _hesapAlt.Text = _profil?.Bolum ?? "Kariyer yolculuğuna başla";
        _giris.Text = _oturum is null ? "Giriş yap" : "Çıkış yap";
    }
    private async Task IslemAsync(Func<Task> islem)
    {
        if (_mesgul) return;
        _mesgul = true; _giris.Enabled = false;
        foreach (var dugme in _menu.Values) dugme.Enabled = false;
        _icerik.Enabled = false;
        _durum.Text = "Yükleniyor…";
        try { await islem(); _durum.Text = _demo ? "Demo modu · Görüntülenen ilanlar ve öğrenciler örnek verilerdir." : "Veriler bu bilgisayarda saklanır."; }
        catch (Exception ex) { _durum.Text = "İşlem tamamlanamadı."; ArayuzAraclari.HataGoster(this, ex); }
        finally
        {
            _mesgul = false; _giris.Enabled = true; _icerik.Enabled = true;
            foreach (var dugme in _menu.Values) dugme.Enabled = true;
        }
    }
    private async Task SayfaGosterAsync(string ad)
    {
        _asistanIptal?.Cancel();
        _sayfa = ad;
        _baslik.Text = ad switch { "Keşfet" => "Fırsatları keşfet", "Bana Özel" => "Senin için seçtiklerimiz", "Pusula AI" => "Pusula AI", _ => ad };
        foreach (var (isim, dugme) in _menu)
        {
            dugme.Appearance.BackColor = isim == ad ? Color.FromArgb(37, 78, 82) : OgrenciTema.Lacivert;
            dugme.Appearance.ForeColor = isim == ad ? Color.White : Color.FromArgb(182, 204, 209);
        }
        foreach (Control kontrol in _icerik.Controls.Cast<Control>().ToArray()) kontrol.Dispose();
        _icerik.Controls.Clear();
        GosterilenFirsatlar = [];
        if (ad == "Keşfet") await KesfetGosterAsync();
        else if (ad == "Pusula AI") await AsistanGosterAsync();
        else if (_oturum is null) GirisDavetiGoster();
        else if (ad == "Favorilerim") await FavorileriGosterAsync();
        else if (ad == "Başvurularım") await BasvurulariGosterAsync();
        else if (ad == "Bana Özel") await OnerileriGosterAsync();
        else await ProfiliGosterAsync();
    }
    private void GirisDavetiGoster()
    {
        var alan = new YuzeyPaneli { Dock = DockStyle.Top, Height = 250 };
        var baslik = OgrenciTema.Etiket("Kariyer yolculuğunu kişiselleştir", 20, stil: FontStyle.Bold);
        baslik.SetBounds(30, 28, 800, 50);
        var aciklama = OgrenciTema.Etiket("Fırsatlarını kaydetmek ve başvurularını takip etmek için öğrenci hesabınla giriş yap.", 11, OgrenciTema.Ikincil);
        aciklama.SetBounds(30, 87, 820, 45);
        var dugme = OgrenciTema.Dugme("Giriş yap / Hesap oluştur", true, 260); dugme.Location = new Point(30, 160);
        dugme.Click += async (_, _) => await IslemAsync(GirisVeyaCikisAsync);
        alan.Controls.AddRange([baslik, aciklama, dugme]); _icerik.Controls.Add(alan);
    }
    private async Task GirisVeyaCikisAsync()
    {
        if (_oturum is not null)
        {
            _oturum.CikisYap(); _oturum = null; _profil = null;
            _sohbetSurumu++; _sohbet.Clear(); _profilKullanilsin = false; AsistanIcinFirsat = null;
            if (_sohbetGorunumu is { IsDisposed: false }) _sohbetGorunumu.Clear();
            HesabiGoster(); await SayfaGosterAsync("Keşfet"); return;
        }
        using var form = new OgrenciGirisFormu(_servis.Hesaplar);
        if (form.ShowDialog(this) != DialogResult.OK || form.Oturum is null) return;
        _oturum = form.Oturum; _profil = await Portal!.ProfilAsync();
        HesabiGoster(); await SayfaGosterAsync(_sayfa);
    }
    private bool GirisGerekli()
    {
        if (_oturum is not null) return true;
        GirisDavetiGoster();
        return false;
    }
    private static void DemoAc()
    {
        var baslangic = new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!) { UseShellExecute = true };
        if (string.Equals(Path.GetFileNameWithoutExtension(Environment.ProcessPath), "dotnet", StringComparison.OrdinalIgnoreCase))
            baslangic.ArgumentList.Add(typeof(Program).Assembly.Location);
        baslangic.ArgumentList.Add("--demo");
        System.Diagnostics.Process.Start(baslangic);
    }
}
