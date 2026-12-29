using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;

namespace KariyerPusulasi.WinForms;

internal sealed partial class OgrenciAnaForm
{
    private async Task OnerileriGosterAsync()
    {
        var sonuclar = await _servis.MlOnerileri.GetirAsync(_oturum!.OgrenciId, 20);
        GosterilenFirsatlar = sonuclar.Select(x => x.Firsat).ToList();
        var sayfa = new Panel { Dock = DockStyle.Fill };
        var bilgi = OgrenciTema.Etiket("Bölümün, ilgi alanların ve şehir tercihinle eşleşen fırsatlar. Puan, kabul olasılığı değildir.", 10.5f, OgrenciTema.Ikincil);
        bilgi.Dock = DockStyle.Top; bilgi.Height = 54;
        var kartlar = KartAlani(GosterilenFirsatlar, sonuclar.ToDictionary(x => x.Firsat.Id, x => $"Uyum: {x.Puan:0.0}/100  ·  {x.Gerekce}"));
        if (sonuclar.Count == 0) BosListeGoster(kartlar, "Yeni fırsatlar için takipte kal", "Şu an sana önerilebilecek aktif bir fırsat yok. Profilini güncelleyebilir veya Keşfet ekranını inceleyebilirsin.");
        sayfa.Controls.Add(kartlar); sayfa.Controls.Add(bilgi); _icerik.Controls.Add(sayfa);
    }

    private async Task BasvurulariGosterAsync()
    {
        var basvurular = await Portal!.BasvurularAsync();
        var sayfa = new Panel { Dock = DockStyle.Fill };
        var ust = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 56 };
        var durum = new ComboBoxEdit { Width = 220, Height = 40 };
        durum.Properties.AutoHeight = false;
        durum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        durum.Properties.Items.Add("Tüm durumlar");
        durum.Properties.Items.AddRange(Enum.GetValues<BasvuruDurumu>().Select(x => ArayuzAraclari.DurumAdi(x)).ToArray());
        durum.SelectedIndex = 0;
        var pdf = OgrenciTema.Dugme("Başvurularımı PDF kaydet", false, 250);
        pdf.Click += async (_, _) => await IslemAsync(BasvurularimPdfAsync);
        ust.Controls.AddRange([durum, pdf]);
        var liste = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        void Doldur()
        {
            foreach (Control kontrol in liste.Controls.Cast<Control>().ToArray()) kontrol.Dispose();
            liste.Controls.Clear();
            var filtreli = durum.SelectedIndex == 0 ? basvurular : basvurular.Where(x => (int)x.Durum == durum.SelectedIndex - 1).ToList();
            foreach (var kayit in filtreli)
            {
                var kart = new YuzeyPaneli { Width = Math.Max(780, liste.ClientSize.Width - 28), Height = 186, Margin = new Padding(0, 0, 0, 16) };
                var ad = OgrenciTema.Etiket(kayit.Baslik, 15, stil: FontStyle.Bold); ad.SetBounds(22, 18, 650, 32); ad.AutoEllipsis = true;
                var kurum = OgrenciTema.Etiket(kayit.Kurum, 10.5f, OgrenciTema.Ikincil); kurum.SetBounds(22, 55, 650, 25);
                var meta = OgrenciTema.Etiket($"{ArayuzAraclari.DurumAdi(kayit.Durum)}   ·   Başvuru tarihi: {kayit.BasvuruTarihi?.ToString("dd.MM.yyyy") ?? "Henüz girilmedi"}", 10, OgrenciTema.Vurgu);
                meta.SetBounds(22, 86, 650, 27);
                var duzenle = OgrenciTema.Dugme("Durumu güncelle", true, 170); duzenle.Location = new Point(22, 124);
                duzenle.Click += async (_, _) => await IslemAsync(() => BasvurumuDuzenleAsync(kayit));
                var incele = OgrenciTema.Dugme("Fırsatı incele", false, 150); incele.Location = new Point(202, 124);
                incele.Click += async (_, _) => await IslemAsync(async () => await FirsatDetayiAsync(await _servis.Firsatlar.GetirAsync(kayit.FirsatId, _oturum!.OgrenciId)));
                var kaldir = OgrenciTema.Dugme("Takipten kaldır", false, 150); kaldir.Location = new Point(362, 124);
                kaldir.Click += async (_, _) => await IslemAsync(async () =>
                {
                    if (XtraMessageBox.Show(this, "Takip kaydı silinsin mi? Bu işlem kurumdaki başvurunu iptal etmez.", "Takipten kaldır", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    await Portal!.BasvuruSilAsync(kayit.Id, kayit.Surum); await SayfaGosterAsync("Başvurularım");
                });
                kart.Controls.AddRange([ad, kurum, meta, duzenle, incele, kaldir]); liste.Controls.Add(kart);
            }
            if (filtreli.Count == 0) BosListeGoster(liste, "Kariyer adımların burada", "Keşfet ekranında bir fırsatı inceleyip Takibe al dediğinde başvurun burada görünür.");
        }
        durum.SelectedIndexChanged += (_, _) => Doldur();
        liste.Resize += (_, _) => { foreach (Control kart in liste.Controls) kart.Width = Math.Max(780, liste.ClientSize.Width - 28); };
        Doldur(); sayfa.Controls.Add(liste); sayfa.Controls.Add(ust); _icerik.Controls.Add(sayfa);
    }

    private async Task BasvurumuDuzenleAsync(BasvuruSatiri kayit)
    {
        using var form = new DuzenlemeFormu("Başvuru durumunu güncelle") { ClientSize = new Size(740, 520), Font = OgrenciTema.YaziTipi() };
        var ad = form.Metin("Fırsat", kayit.Baslik, 150); ad.Properties.ReadOnly = true;
        var durum = form.Alan("Durum", new ComboBoxEdit());
        durum.Properties.Items.AddRange(Enum.GetValues<BasvuruDurumu>().Select(x => ArayuzAraclari.DurumAdi(x)).ToArray());
        durum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor; durum.SelectedIndex = (int)kayit.Durum;
        var tarih = form.Alan("Başvuru tarihi", ArayuzAraclari.Tarih(kayit.BasvuruTarihi));
        var not = form.UzunMetin("Notların", kayit.Notlar, 2000, 130);
        form.Kaydet(() => Portal!.BasvuruGuncelleAsync(kayit.Id, kayit.Surum, (BasvuruDurumu)durum.SelectedIndex, ArayuzAraclari.TarihOku(tarih), not.Text));
        if (form.ShowDialog(this) == DialogResult.OK) await SayfaGosterAsync("Başvurularım");
    }

    private async Task ProfiliGosterAsync()
    {
        _profil = await Portal!.ProfilAsync();
        var sayfa = new YuzeyPaneli { Dock = DockStyle.Top, Height = 530 };
        var baslik = OgrenciTema.Etiket(_profil.AdSoyad, 24, stil: FontStyle.Bold); baslik.SetBounds(30, 28, 800, 50);
        var alt = OgrenciTema.Etiket("Profilin, sana uygun fırsatları öne çıkarmamıza yardımcı olur.", 11, OgrenciTema.Ikincil); alt.SetBounds(30, 84, 850, 36);
        sayfa.Controls.AddRange([baslik, alt]);
        var alanlar = new[]
        {
            ("ÖĞRENCİ NUMARASI", _profil.OgrenciNo), ("BÖLÜM / SINIF", $"{_profil.Bolum} · {_profil.Sinif}. sınıf"),
            ("E-POSTA", string.IsNullOrEmpty(_profil.Eposta) ? "Eklenmedi" : _profil.Eposta),
            ("ŞEHİR TERCİHİ", string.IsNullOrEmpty(_profil.TercihSehir) ? "Belirtilmedi" : _profil.TercihSehir),
            ("İLGİ ALANLARI", string.IsNullOrEmpty(_profil.IlgiAlanlari) ? "İlgi alanlarını ekleyerek önerilerini iyileştir." : _profil.IlgiAlanlari)
        };
        for (var i = 0; i < alanlar.Length; i++)
        {
            var col = i < 4 ? i % 2 : 0; var row = i < 4 ? i / 2 : 2;
            var etiket = OgrenciTema.Etiket(alanlar[i].Item1, 8.5f, OgrenciTema.Ikincil, FontStyle.Bold); etiket.SetBounds(30 + col * 440, 145 + row * 90, 420, 24);
            var deger = OgrenciTema.Etiket(alanlar[i].Item2, 11); deger.SetBounds(30 + col * 440, 173 + row * 90, i == 4 ? 850 : 420, 42); deger.AutoEllipsis = true;
            sayfa.Controls.AddRange([etiket, deger]);
        }
        var duzenle = OgrenciTema.Dugme("Profilimi düzenle", true, 190); duzenle.Location = new Point(30, 445);
        duzenle.Click += async (_, _) => await IslemAsync(ProfilimiDuzenleAsync);
        sayfa.Controls.Add(duzenle);
        if (_oturum?.Demo != true)
        {
            var parola = OgrenciTema.Dugme("Parolayı değiştir", false, 190); parola.Location = new Point(232, 445);
            parola.Click += async (_, _) => await IslemAsync(ParolamiDegistirAsync); sayfa.Controls.Add(parola);
        }
        _icerik.Controls.Add(sayfa);
    }

    private async Task ProfilimiDuzenleAsync()
    {
        var profil = await Portal!.ProfilAsync();
        using var form = new DuzenlemeFormu("Profilimi düzenle") { ClientSize = new Size(740, 580), Font = OgrenciTema.YaziTipi() };
        var ad = form.Metin("Ad soyad", profil.AdSoyad, 100);
        var bolum = form.Metin("Bölüm", profil.Bolum, 100);
        var sinif = form.Alan("Sınıf", new SpinEdit { Value = profil.Sinif, Properties = { MinValue = 1, MaxValue = 6, IsFloatValue = false } });
        var mail = form.Metin("E-posta", profil.Eposta, 254);
        var sehir = form.Metin("Şehir tercihi", profil.TercihSehir, 100);
        var ilgi = form.UzunMetin("İlgi alanları", profil.IlgiAlanlari, 1000, 110);
        form.Kaydet(() => Portal.ProfilGuncelleAsync(profil.Surum, new(profil.OgrenciNo, ad.Text, bolum.Text, (int)sinif.Value, mail.Text, ilgi.Text, sehir.Text)));
        if (form.ShowDialog(this) == DialogResult.OK) { _profil = await Portal.ProfilAsync(); HesabiGoster(); await SayfaGosterAsync("Profilim"); }
    }

    private Task ParolamiDegistirAsync()
    {
        using var form = new DuzenlemeFormu("Parolayı değiştir") { ClientSize = new Size(700, 330), MinimumSize = new Size(600, 300), Font = OgrenciTema.YaziTipi() };
        var mevcut = form.Metin("Mevcut parola", "", 128); mevcut.Properties.UseSystemPasswordChar = true;
        var yeni = form.Metin("Yeni parola", "", 128); yeni.Properties.UseSystemPasswordChar = true;
        var tekrar = form.Metin("Yeni parola tekrar", "", 128); tekrar.Properties.UseSystemPasswordChar = true;
        form.Kaydet(async () =>
        {
            if (yeni.Text != tekrar.Text) throw new ArgumentException("Parolalar eşleşmiyor.");
            await _servis.Hesaplar.ParolaDegistirAsync(_oturum!, mevcut.Text, yeni.Text);
        });
        form.ShowDialog(this); return Task.CompletedTask;
    }
}
