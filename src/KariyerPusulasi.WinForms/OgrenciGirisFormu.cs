using DevExpress.XtraEditors;
using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed class OgrenciGirisFormu : XtraForm
{
    private readonly OgrenciHesapServisi _hesaplar;
    private readonly Panel _formAlani = new() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(36) };
    private bool _islem;
    public OgrenciOturumu? Oturum { get; private set; }

    public OgrenciGirisFormu(OgrenciHesapServisi hesaplar)
    {
        _hesaplar = hesaplar;
        Text = "KariyerPusulasi · Öğrenci girişi";
        ClientSize = new Size(900, 600);
        MinimumSize = new Size(900, 640);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Font = OgrenciTema.YaziTipi();
        var sol = new Panel { Dock = DockStyle.Left, Width = 300, BackColor = OgrenciTema.Lacivert, Padding = new Padding(30) };
        var marka = OgrenciTema.Etiket("KariyerPusulası", 18, Color.White, FontStyle.Bold);
        marka.SetBounds(30, 30, 250, 50);
        var slogan = OgrenciTema.Etiket("Bir sonraki\nadımın burada.", 26, Color.White, FontStyle.Bold);
        slogan.SetBounds(30, 150, 245, 110);
        var aciklama = OgrenciTema.Etiket("Fırsatları keşfet.\nSana uygun olanları kaydet.\nKariyerini adım adım planla.", 11, Color.FromArgb(189, 214, 212));
        aciklama.SetBounds(30, 290, 245, 100);
        sol.Controls.AddRange([marka, slogan, aciklama]);
        Controls.Add(_formAlani);
        Controls.Add(sol);
        FormClosing += (_, e) => { if (_islem) e.Cancel = true; };
        GirisiGoster();
    }

    private void GirisiGoster()
    {
        _formAlani.Controls.Clear();
        var baslik = OgrenciTema.Etiket("Hoş geldin", 24, stil: FontStyle.Bold);
        baslik.SetBounds(36, 42, 490, 50);
        var alt = OgrenciTema.Etiket("Öğrenci hesabınla kaldığın yerden devam et.", 10.5f, OgrenciTema.Ikincil);
        alt.SetBounds(36, 95, 480, 35);
        var no = OgrenciTema.Girdi("Öğrenci numarası"); no.SetBounds(36, 164, 480, 46); no.Properties.MaxLength = 30;
        var parola = OgrenciTema.Girdi("Parola", true); parola.SetBounds(36, 226, 480, 46);
        var hata = OgrenciTema.Etiket("", 9.5f, Color.Firebrick); hata.SetBounds(36, 284, 480, 65);
        var gir = OgrenciTema.Dugme("Giriş yap", true, 480); gir.Location = new Point(36, 360);
        var kayit = OgrenciTema.Dugme("Hesabın yok mu?  Hesap oluştur", false, 480); kayit.Location = new Point(36, 420);
        kayit.Click += async (_, _) => await KayitOlAsync();
        gir.Click += async (_, _) =>
        {
            if (_islem) return;
            _islem = true; gir.Enabled = kayit.Enabled = false;
            try { Oturum = await _hesaplar.GirisAsync(no.Text, parola.Text); _islem = false; DialogResult = DialogResult.OK; Close(); }
            catch (Exception ex) { hata.Text = ex is GirisReddedildiException or ArgumentException ? ex.Message : "Giriş tamamlanamadı. Yeniden deneyin."; }
            finally { _islem = false; gir.Enabled = kayit.Enabled = true; parola.Text = ""; }
        };
        _formAlani.Controls.AddRange([baslik, alt, no, parola, hata, gir, kayit]);
        AcceptButton = gir;
    }

    private async Task KayitOlAsync()
    {
        using var form = new DuzenlemeFormu("Öğrenci hesabı oluştur");
        form.ClientSize = new Size(740, 680);
        form.Font = OgrenciTema.YaziTipi();
        var no = form.Metin("Öğrenci numarası", "", 30);
        var ad = form.Metin("Ad soyad", "", 100);
        var bolum = form.Metin("Bölüm", "", 100);
        var sinif = form.Alan("Sınıf", new SpinEdit { Value = 1, Properties = { MinValue = 1, MaxValue = 6, IsFloatValue = false } });
        var mail = form.Metin("E-posta (isteğe bağlı)", "", 254);
        var sehir = form.Metin("Tercih edilen şehir", "", 100);
        var ilgi = form.UzunMetin("İlgi alanları", "", 1000, 85);
        var parola = form.Metin("Parola (8–128 karakter)", "", 128); parola.Properties.UseSystemPasswordChar = true;
        var tekrar = form.Metin("Parola tekrar", "", 128); tekrar.Properties.UseSystemPasswordChar = true;
        form.Kaydet(async () =>
        {
            if (parola.Text != tekrar.Text) throw new ArgumentException("Parolalar eşleşmiyor.");
            Oturum = await _hesaplar.KayitOlAsync(new(no.Text, ad.Text, bolum.Text, (int)sinif.Value, mail.Text, ilgi.Text, sehir.Text), parola.Text);
        });
        if (form.ShowDialog(this) == DialogResult.OK) { DialogResult = DialogResult.OK; Close(); }
        await Task.CompletedTask;
    }
}
