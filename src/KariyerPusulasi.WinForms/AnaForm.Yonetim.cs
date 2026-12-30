using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed partial class AnaForm
{
    private readonly Label _yonetimSayilari = OgrenciTema.Etiket("Katalog hazırlanıyor…", 21, stil: FontStyle.Bold);
    private readonly Dictionary<string, DevExpress.XtraEditors.SimpleButton> _yonetimMenu = [];
    internal string YonetimOzeti => _yonetimSayilari.Text;
    internal bool YonetimYukleniyor => _mesgul;

    private void YonetimOzetiniKur()
    {
        var ozet = new Panel { Dock = DockStyle.Fill, BackColor = OgrenciTema.Zemin, Padding = new Padding(28) };
        var aciklama = OgrenciTema.Etiket("Fırsat kataloğunu ve öğrenci kayıtlarını buradan yönet.", 12, OgrenciTema.Ikincil);
        aciklama.Dock = DockStyle.Top; aciklama.Height = 64;
        _yonetimSayilari.Dock = DockStyle.Top; _yonetimSayilari.Height = 145;
        _yonetimSayilari.AutoEllipsis = true;
        var hizli = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 120, AutoScroll = true, Padding = new Padding(0, 14, 0, 0) };
        void Ekle(string yazi, Func<Task> islem)
        {
            var dugme = OgrenciTema.Dugme(yazi, true, 185);
            dugme.Click += async (_, _) => await CalistirAsync(islem);
            hizli.Controls.Add(dugme);
        }
        Ekle("Yeni fırsat", () => FirsatDuzenleAsync(null));
        Ekle("Yeni kategori", () => KategoriDuzenleAsync(null));
        Ekle("Yeni öğrenci", () => OgrenciDuzenleAsync(null));
        Ekle("Örnek fırsatları ekle", async () => { await DemoVerisi.FirsatlariEkleAsync(_servis); await YenileTumAsync(); });
        var bilgi = OgrenciTema.Etiket("Fırsatlar: ilan ekleme, düzenleme, silme ve PDF raporu.\nÖğrenciler ve kategoriler: kayıt bakımı.\nFavoriler, başvurular ve öneriler: üstten seçilen öğrenciye bağlı işlemler.\n\nÖğrenci uygulamasındaki Yenile/Keşfet işlemi güncel kataloğu gösterir.\nYerel yönetim ekranı Windows dosya izinlerine dayanır.", 12, OgrenciTema.Ikincil);
        bilgi.Dock = DockStyle.Fill;
        ozet.Controls.Add(bilgi); ozet.Controls.Add(hizli); ozet.Controls.Add(_yonetimSayilari); ozet.Controls.Add(aciklama);
        EkleSekme("Genel Bakış", ozet);
        var menu = new FlowLayoutPanel { Name = "yonetim-menu", Dock = DockStyle.Left, Width = 192, Padding = new Padding(10, 18, 8, 12), BackColor = OgrenciTema.Lacivert, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        foreach (var sayfa in new[] { 6, 0, 1, 2, 3, 4, 5 })
        {
            var ad = _sekmeler.TabPages[sayfa].Text;
            var dugme = OgrenciTema.Dugme(ad, false, 170); dugme.Margin = new Padding(0, 0, 0, 12);
            dugme.Click += (_, _) => { if (!_mesgul) _sekmeler.SelectedTabPageIndex = sayfa; };
            _yonetimMenu[ad] = dugme;
            menu.Controls.Add(dugme);
        }
        void SecimiGoster()
        {
            foreach (var (ad, dugme) in _yonetimMenu)
            {
                dugme.Appearance.BackColor = ad == _sekmeler.SelectedTabPage?.Text ? OgrenciTema.Vurgu : OgrenciTema.Lacivert;
                dugme.Appearance.ForeColor = Color.White;
            }
        }
        _sekmeler.ShowTabHeader = DevExpress.Utils.DefaultBoolean.False;
        _sekmeler.SelectedPageChanged += (_, _) => SecimiGoster();
        Controls.Add(menu); menu.SendToBack();
        _sekmeler.SelectedTabPageIndex = 6; SecimiGoster();
    }

    private async Task YonetimOzetiniYenileAsync()
    {
        var tum = await _servis.Firsatlar.AraAsync(new(Gorunum: FirsatGorunumu.Tum, SayfaBoyutu: 1));
        var aktif = await _servis.Firsatlar.AraAsync(new(SayfaBoyutu: 1));
        _yonetimSayilari.Text = $"{tum.Toplam} fırsat    /    {aktif.Toplam} aktif\n{_ogrenciler.Count} öğrenci    /    {_kategoriler.Count} kategori";
    }
}
