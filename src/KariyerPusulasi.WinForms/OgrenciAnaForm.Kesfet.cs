using DevExpress.XtraEditors;
using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed partial class OgrenciAnaForm
{
    private TextEdit? _arama;
    private TextEdit? _sehir;
    private TextEdit? _kurum;
    private DateEdit? _ilkTarih;
    private DateEdit? _sonTarih;
    private CheckEdit? _gecmis;
    private bool _gelismisFiltreler;

    private FirsatFiltresi FiltreyiOku() => _filtre with
    {
        Metin = _arama?.Text ?? _filtre.Metin, Sehir = _sehir?.Text ?? _filtre.Sehir,
        Kurum = _kurum?.Text ?? _filtre.Kurum,
        EnErken = _ilkTarih is null ? _filtre.EnErken : ArayuzAraclari.TarihOku(_ilkTarih),
        EnGec = _sonTarih is null ? _filtre.EnGec : ArayuzAraclari.TarihOku(_sonTarih),
        Gorunum = _gecmis?.Checked == true ? FirsatGorunumu.Tum : FirsatGorunumu.Aktif,
        OgrenciId = _oturum?.OgrenciId, SayfaNo = _sayfaNo, SayfaBoyutu = 12
    };

    private async Task KesfetGosterAsync()
    {
        var sayfa = new Panel { Dock = DockStyle.Fill, BackColor = OgrenciTema.Zemin };
        var hero = new YuzeyPaneli { Dock = DockStyle.Top, Height = 190, Padding = new Padding(24), Margin = new Padding(0, 0, 0, 16) };
        var baslik = OgrenciTema.Etiket("Bir sonraki adımını keşfet.", 23, stil: FontStyle.Bold);
        baslik.SetBounds(24, 16, 820, 46);
        var alt = OgrenciTema.Etiket("Staj, burs, iş ve eğitim fırsatları. Sana uygun olanı bul, geleceğine yön ver.", 11, OgrenciTema.Ikincil);
        alt.SetBounds(24, 65, 900, 34);
        _arama = OgrenciTema.Girdi("Pozisyon, beceri veya kurum ara");
        _arama.Name = "kesfet-arama"; _arama.Text = _filtre.Metin;
        _arama.SetBounds(24, 119, 650, 46);
        var ara = OgrenciTema.Dugme("Fırsat ara", true, 140); ara.SetBounds(690, 119, 140, 46);
        hero.Resize += (_, _) => { _arama.Width = Math.Max(250, hero.ClientSize.Width - 200); ara.Left = hero.ClientSize.Width - 164; };
        async Task UygulaAsync()
        {
            _sayfaNo = 1; _filtre = FiltreyiOku() with { SayfaNo = 1 };
            await SayfaGosterAsync("Keşfet");
        }
        ara.Click += async (_, _) => await IslemAsync(UygulaAsync);
        _arama.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await IslemAsync(UygulaAsync); } };
        hero.Controls.AddRange([baslik, alt, _arama, ara]);
        var kategoriler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 68, Padding = new Padding(0, 18, 0, 8), WrapContents = false };
        var kategoriSirasi = new[] { "Staj", "Burs", "İş", "Eğitim" };
        var siraliKategoriler = _kategoriler.OrderBy(x => Array.IndexOf(kategoriSirasi, x.Ad) is var i && i >= 0 ? i : 100).ThenBy(x => x.Ad);
        foreach (var secenek in new[] { new Secenek(Guid.Empty, "Tümü") }.Concat(siraliKategoriler.Select(x => new Secenek(x.Id, x.Ad))))
        {
            var secili = _filtre.KategoriId == secenek.Id || (_filtre.KategoriId is null && secenek.Id == Guid.Empty);
            var dugme = OgrenciTema.Dugme(secenek.Ad, secili, 102); dugme.Height = 38;
            dugme.Click += async (_, _) => await IslemAsync(async () =>
            {
                _filtre = FiltreyiOku() with { KategoriId = secenek.Id == Guid.Empty ? null : secenek.Id, SayfaNo = 1 };
                _sayfaNo = 1; await SayfaGosterAsync("Keşfet");
            });
            kategoriler.Controls.Add(dugme);
        }
        var filtreAc = OgrenciTema.Dugme(_gelismisFiltreler ? "Filtreleri gizle" : "Filtreler", false, 138); filtreAc.Height = 38;
        filtreAc.Click += async (_, _) => await IslemAsync(async () =>
        {
            _filtre = FiltreyiOku(); _gelismisFiltreler = !_gelismisFiltreler; await SayfaGosterAsync("Keşfet");
        });
        kategoriler.Controls.Add(filtreAc);
        var filtreler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 98, Visible = _gelismisFiltreler, Padding = new Padding(0, 4, 0, 6), AutoScroll = true, WrapContents = true };
        _sehir = OgrenciTema.Girdi("Şehir veya Uzaktan"); _sehir.Width = 160; _sehir.Text = _filtre.Sehir;
        _kurum = OgrenciTema.Girdi("Kurum"); _kurum.Width = 180; _kurum.Text = _filtre.Kurum;
        _ilkTarih = ArayuzAraclari.Tarih(_filtre.EnErken); _ilkTarih.Properties.AutoHeight = false; _ilkTarih.Height = 44;
        _ilkTarih.AccessibleName = "Son başvuru başlangıcı"; _ilkTarih.Properties.NullText = "Başlangıç tarihi";
        _sonTarih = ArayuzAraclari.Tarih(_filtre.EnGec); _sonTarih.Properties.AutoHeight = false; _sonTarih.Height = 44;
        _sonTarih.AccessibleName = "Son başvuru bitişi"; _sonTarih.Properties.NullText = "Bitiş tarihi";
        _gecmis = new CheckEdit { Text = "Süresi dolanları da göster", Checked = _filtre.Gorunum == FirsatGorunumu.Tum, Width = 220, Height = 40 };
        var uygula = OgrenciTema.Dugme("Uygula", false, 92); uygula.Click += async (_, _) => await IslemAsync(UygulaAsync);
        var temizle = OgrenciTema.Dugme("Sıfırla", false, 92);
        temizle.Click += async (_, _) => await IslemAsync(async () => { _filtre = new(SayfaBoyutu: 12); _sayfaNo = 1; await SayfaGosterAsync("Keşfet"); });
        filtreler.Controls.AddRange([_sehir, _kurum, _ilkTarih, _sonTarih, uygula, temizle, _gecmis]);
        _filtre = _filtre with { OgrenciId = _oturum?.OgrenciId, SayfaNo = _sayfaNo };
        var sonuc = await _servis.Firsatlar.AraAsync(_filtre);
        GosterilenFirsatlar = sonuc.Kayitlar;
        var sonucSatiri = new Panel { Dock = DockStyle.Top, Height = 45 };
        var sayi = OgrenciTema.Etiket($"{sonuc.Toplam} fırsat bulundu", 11, stil: FontStyle.Bold); sayi.Dock = DockStyle.Left; sayi.Width = 300;
        var pdf = OgrenciTema.Dugme("Listeyi PDF kaydet", false, 160); pdf.Dock = DockStyle.Right; pdf.Height = 34;
        pdf.Click += async (_, _) => await IslemAsync(FirsatListesiPdfAsync);
        sonucSatiri.Controls.Add(sayi); sonucSatiri.Controls.Add(pdf);
        var kartlar = KartAlani(sonuc.Kayitlar);
        if (sonuc.Kayitlar.Count == 0)
            BosListeGoster(kartlar, sonuc.Toplam == 0 && string.IsNullOrWhiteSpace(_filtre.Metin) ? "Henüz gösterilecek fırsat yok" : "Aramana uygun fırsat bulunamadı",
                "Filtrelerini değiştirebilir veya demo modunda örnek fırsatları inceleyebilirsin.", true);
        sayfa.Controls.Add(kartlar);
        sayfa.Controls.Add(Sayfalama(sonuc.Toplam, () => SayfaGosterAsync("Keşfet")));
        sayfa.Controls.Add(sonucSatiri); sayfa.Controls.Add(filtreler); sayfa.Controls.Add(kategoriler); sayfa.Controls.Add(hero);
        _icerik.Controls.Add(sayfa);
    }

    private FlowLayoutPanel KartAlani(IReadOnlyList<FirsatSatiri> firsatlar, IReadOnlyDictionary<Guid, string>? nedenler = null)
    {
        var alan = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = OgrenciTema.Zemin, WrapContents = true, Padding = new Padding(0, 8, 0, 0) };
        foreach (var firsat in firsatlar)
        {
            var kart = new FirsatKarti(firsat, nedenler is not null && nedenler.TryGetValue(firsat.Id, out var neden) ? neden : null);
            kart.DetayIstendi += async (_, _) => await IslemAsync(() => FirsatDetayiAsync(firsat));
            kart.KaydetIstendi += async (_, _) => await IslemAsync(() => FavoriIslemiAsync(firsat));
            alan.Controls.Add(kart);
        }
        void Boyutlandir()
        {
            var sutun = alan.ClientSize.Width >= 860 ? 2 : 1;
            var genislik = Math.Max(340, (alan.ClientSize.Width - 30) / sutun - 18);
            alan.SuspendLayout();
            foreach (Control kontrol in alan.Controls) kontrol.Width = kontrol is FirsatKarti ? genislik : Math.Max(340, alan.ClientSize.Width - 28);
            alan.ResumeLayout();
        }
        alan.Resize += (_, _) => Boyutlandir();
        return alan;
    }

    private Control Sayfalama(int toplam, Func<Task> yenile)
    {
        var alan = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, Padding = new Padding(0, 8, 0, 0) };
        var onceki = OgrenciTema.Dugme("Önceki", false, 100); onceki.Enabled = _sayfaNo > 1;
        var sonraki = OgrenciTema.Dugme("Sonraki", false, 100); sonraki.Enabled = _sayfaNo * 12 < toplam;
        onceki.Click += async (_, _) => await IslemAsync(async () => { _sayfaNo--; await yenile(); });
        sonraki.Click += async (_, _) => await IslemAsync(async () => { _sayfaNo++; await yenile(); });
        var bilgi = OgrenciTema.Etiket($"Sayfa {_sayfaNo} / {Math.Max(1, (int)Math.Ceiling(toplam / 12.0))}", 9, OgrenciTema.Ikincil); bilgi.Size = new Size(180, 40);
        alan.Controls.AddRange([onceki, sonraki, bilgi]); return alan;
    }

    private void BosListeGoster(FlowLayoutPanel alan, string baslik, string metin, bool demoDugmesi = false)
    {
        var yuzey = new YuzeyPaneli { Width = 900, Height = 230 };
        var ust = OgrenciTema.Etiket(baslik, 19, stil: FontStyle.Bold); ust.SetBounds(28, 28, 800, 46);
        var alt = OgrenciTema.Etiket(metin, 10.5f, OgrenciTema.Ikincil); alt.SetBounds(28, 83, 800, 52); alt.AutoEllipsis = true;
        yuzey.Controls.AddRange([ust, alt]);
        if (demoDugmesi && !_demo)
        {
            var dugme = OgrenciTema.Dugme("Örnek fırsatları incele", true, 230); dugme.Location = new Point(28, 158); dugme.Click += (_, _) => DemoAc(); yuzey.Controls.Add(dugme);
        }
        alan.Controls.Add(yuzey);
    }

    private async Task FavorileriGosterAsync()
    {
        var sonuc = await _servis.Firsatlar.AraAsync(new(Gorunum: FirsatGorunumu.Tum, OgrenciId: _oturum!.OgrenciId, SadeceFavoriler: true, SayfaNo: _sayfaNo, SayfaBoyutu: 12));
        GosterilenFirsatlar = sonuc.Kayitlar;
        var sayfa = new Panel { Dock = DockStyle.Fill };
        var kartlar = KartAlani(sonuc.Kayitlar);
        if (sonuc.Toplam == 0) BosListeGoster(kartlar, "İlk fırsatını kaydet", "Keşfet ekranında ilgini çeken fırsatları kaydet; hepsi burada bir arada dursun.");
        sayfa.Controls.Add(kartlar); sayfa.Controls.Add(Sayfalama(sonuc.Toplam, () => SayfaGosterAsync("Favorilerim"))); _icerik.Controls.Add(sayfa);
    }

    private async Task FavoriIslemiAsync(FirsatSatiri firsat)
    {
        if (_oturum is null) { await GirisVeyaCikisAsync(); if (_oturum is null) return; }
        if (firsat.FavoriMi)
        {
            if (_sayfa != "Favorilerim") { await SayfaGosterAsync("Favorilerim"); return; }
            if (XtraMessageBox.Show(this, "Bu fırsat kaydedilenlerden kaldırılsın mı?", "Favorilerim", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var favori = (await Portal!.FavorilerAsync()).Single(x => x.FirsatId == firsat.Id);
            await Portal.FavoriSilAsync(favori.Id, favori.Surum);
        }
        else await Portal!.FavoriEkleAsync(firsat.Id);
        await SayfaGosterAsync(_sayfa);
    }

    private async Task FirsatDetayiAsync(FirsatSatiri firsat)
    {
        var yeni = await _servis.Firsatlar.GetirAsync(firsat.Id, _oturum?.OgrenciId);
        using var form = new FirsatDetayFormu(yeni, async () =>
        {
            if (Portal is null) throw new ArgumentException("Kaydetmek için önce sağ üstteki Giriş yap düğmesini kullanın.");
            await Portal.FavoriEkleAsync(yeni.Id);
        }, async () =>
        {
            if (Portal is null) throw new ArgumentException("Başvurunu takip etmek için önce giriş yap.");
            await Portal.BasvuruEkleAsync(yeni.Id);
        }, () => { AsistanIcinFirsat = yeni; });
        form.ShowDialog(this);
        if (form.AsistanaGit) await SayfaGosterAsync("Pusula AI");
        else await SayfaGosterAsync(_sayfa);
    }
}
