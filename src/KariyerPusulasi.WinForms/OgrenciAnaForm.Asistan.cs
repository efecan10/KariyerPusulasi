using System.Text;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed partial class OgrenciAnaForm
{
    private readonly List<SohbetMesaji> _sohbet = [];
    private RichTextBox? _sohbetGorunumu;
    private CancellationTokenSource? _asistanIptal;
    private int _sohbetSurumu;
    private string? _secilenModel;
    private bool _profilKullanilsin;
    private FirsatSatiri? AsistanIcinFirsat { get; set; }

    private async Task AsistanGosterAsync()
    {
        var sayfa = new Panel { Dock = DockStyle.Fill };
        var baslik = new Panel { Dock = DockStyle.Top, Height = 110 };
        var ad = OgrenciTema.Etiket("Kariyer Danışmanı", 24, stil: FontStyle.Bold); ad.SetBounds(0, 0, 900, 50);
        var alt = OgrenciTema.Etiket("Kariyer planın, özgeçmişin ve fırsatların üzerine birlikte düşünelim.", 11, OgrenciTema.Ikincil); alt.SetBounds(0, 52, 920, 32);
        baslik.Controls.AddRange([ad, alt]);
        var araclar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, AutoScroll = true, WrapContents = false };
        var model = new ComboBoxEdit { Width = 330 };
        model.Properties.AutoHeight = false; model.Height = 40; model.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        model.AccessibleName = "Pusula AI yerel model";
        var yenile = OgrenciTema.Dugme("Modelleri yenile", false, 160);
        var yeni = OgrenciTema.Dugme("Yeni sohbet", false, 130);
        var baglanti = OgrenciTema.Etiket("Yerel bağlantı kontrol ediliyor…", 9, OgrenciTema.Ikincil); baglanti.Size = new Size(300, 40);
        araclar.Controls.AddRange([model, yenile, yeni, baglanti]);
        var secimler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, WrapContents = false };
        var profil = new CheckEdit { Text = "Profilimle kişiselleştir", Checked = _profilKullanilsin && _profil is not null, Enabled = _profil is not null, Width = 245, Height = 34 };
        profil.Properties.Appearance.Font = OgrenciTema.YaziTipi(9.5f);
        profil.CheckedChanged += (_, _) => _profilKullanilsin = profil.Checked;
        secimler.Controls.Add(profil);
        if (AsistanIcinFirsat is not null)
        {
            var firsat = OgrenciTema.Etiket("Fırsat: " + AsistanIcinFirsat.Baslik, 9, OgrenciTema.Vurgu); firsat.Size = new Size(460, 34); firsat.AutoEllipsis = true;
            var kaldir = OgrenciTema.Dugme("Fırsatı kaldır", false, 135); kaldir.Height = 34;
            kaldir.Click += async (_, _) => await IslemAsync(async () => { AsistanIcinFirsat = null; await SayfaGosterAsync("Pusula AI"); });
            secimler.Controls.AddRange([firsat, kaldir]);
        }
        var onermeler = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, WrapContents = false, AutoScroll = true };
        var sohbetKarti = new YuzeyPaneli { Dock = DockStyle.Fill, Padding = new Padding(20) };
        var sohbet = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White,
            Font = OgrenciTema.YaziTipi(11), DetectUrls = false, ScrollBars = RichTextBoxScrollBars.Vertical, AccessibleName = "Pusula AI sohbeti" };
        _sohbetGorunumu = sohbet;
        sohbetKarti.Controls.Add(sohbet);
        if (_sohbet.Count == 0) MesajYaz(sohbet, "Pusula AI", "Merhaba! Kariyer yolculuğunda sana yardımcı olmak için buradayım. Hangi alanda ilerlemek istiyorsun?");
        else foreach (var mesaj in _sohbet) MesajYaz(sohbet, mesaj.Rol == "user" ? "Sen" : "Pusula AI", mesaj.Metin);
        var altAlan = new Panel { Dock = DockStyle.Bottom, Height = 145, Padding = new Padding(0, 16, 0, 0) };
        var soru = new MemoEdit { Name = "pusula-ai-soru", Dock = DockStyle.Fill, Properties = { MaxLength = 4000 } };
        soru.Properties.Appearance.Font = OgrenciTema.YaziTipi(11);
        soru.Properties.NullValuePrompt = "Kariyerinle ilgili bir soru yaz…";
        soru.AccessibleName = "Pusula AI sorusu";
        var dugmeler = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 150, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10, 0, 0, 0) };
        var gonder = OgrenciTema.Dugme("Gönder", true, 135); gonder.Enabled = false;
        var durdur = OgrenciTema.Dugme("Durdur", false, 135); durdur.Enabled = false; durdur.Margin = new Padding(0, 8, 0, 0);
        dugmeler.Controls.AddRange([gonder, durdur]);
        var dipnot = OgrenciTema.Etiket("Bu bilgisayardaki Ollama kullanılır. Yanıtlar yapay zekâ üretimidir; ilan bilgilerini kaynağından doğrula.", 8.5f, OgrenciTema.Ikincil);
        dipnot.Dock = DockStyle.Bottom; dipnot.Height = 32;
        altAlan.Controls.Add(soru); altAlan.Controls.Add(dugmeler); altAlan.Controls.Add(dipnot);
        foreach (var metin in new[] { "Staj arama planı hazırla", "Özgeçmişimi nasıl güçlendiririm?", "Mülakata hazırlanmama yardım et" })
        {
            var dugme = OgrenciTema.Dugme(metin, false, 285); dugme.Height = 34; dugme.Appearance.Font = OgrenciTema.YaziTipi(9);
            dugme.Click += (_, _) => { soru.Text = metin; soru.Focus(); };
            onermeler.Controls.Add(dugme);
        }
        async Task ModelleriYukleAsync()
        {
            yenile.Enabled = false;
            try
            {
                var modeller = await _servis.Asistan.ModellerAsync();
                if (model.IsDisposed) return;
                model.Properties.Items.Clear();
                model.Properties.Items.AddRange(modeller.Select(x => x.Ad).ToArray());
                model.SelectedIndex = _secilenModel is not null && model.Properties.Items.Contains(_secilenModel) ? model.Properties.Items.IndexOf(_secilenModel) : modeller.Count > 0 ? 0 : -1;
                gonder.Enabled = modeller.Count > 0;
                baglanti.Text = modeller.Count > 0 ? "● Bu bilgisayarda hazır" : "Kurulu yerel model bulunamadı.";
                baglanti.ForeColor = modeller.Count > 0 ? OgrenciTema.Vurgu : OgrenciTema.Ikincil;
            }
            catch (Exception ex)
            {
                if (baglanti.IsDisposed) return;
                baglanti.Text = ex is KariyerAsistaniException ? ex.Message : "Ollama bağlantısını kontrol et.";
                baglanti.ForeColor = Color.FromArgb(156, 98, 36); gonder.Enabled = false;
            }
            finally { if (!yenile.IsDisposed) yenile.Enabled = true; }
        }
        yenile.Click += async (_, _) => await ModelleriYukleAsync();
        yeni.Click += (_, _) =>
        {
            _asistanIptal?.Cancel(); _sohbetSurumu++; _sohbet.Clear(); sohbet.Clear();
            MesajYaz(sohbet, "Pusula AI", "Yeni bir başlangıç. Bugün hangi kariyer adımına odaklanalım?");
        };
        durdur.Click += (_, _) => _asistanIptal?.Cancel();
        gonder.Click += async (_, _) =>
        {
            if (_asistanIptal is not null || string.IsNullOrWhiteSpace(soru.Text)) return;
            if (model.SelectedIndex < 0) return;
            var mesaj = soru.Text.Trim(); var seciliModel = model.Text; _secilenModel = seciliModel;
            _sohbet.Add(new("user", mesaj));
            while (_sohbet.Count > 9) _sohbet.RemoveAt(0);
            var gecmis = _sohbet.ToList();
            MesajYaz(sohbet, "Sen", mesaj); soru.Text = "";
            BaslikYaz(sohbet, "Pusula AI");
            var cts = new CancellationTokenSource(); _asistanIptal = cts; var surum = _sohbetSurumu;
            gonder.Enabled = yenile.Enabled = model.Enabled = false; durdur.Enabled = true;
            baglanti.Text = "Yanıt hazırlanıyor…";
            var yanit = new StringBuilder();
            var profilBaglami = profil.Checked && _profil is not null
                ? new AsistanBaglami(_profil.Bolum, _profil.Sinif, _profil.IlgiAlanlari, _profil.TercihSehir, AsistanIcinFirsat)
                : AsistanIcinFirsat is not null ? new AsistanBaglami(Firsat: AsistanIcinFirsat) : null;
            try
            {
                await foreach (var parca in _servis.Asistan.YanitlaAsync(seciliModel, gecmis, profilBaglami, cts.Token))
                {
                    yanit.Append(parca);
                    if (!sohbet.IsDisposed && surum == _sohbetSurumu) { sohbet.AppendText(parca); sohbet.ScrollToCaret(); }
                }
                if (surum == _sohbetSurumu && yanit.Length > 0) _sohbet.Add(new("assistant", yanit.ToString()));
                if (!baglanti.IsDisposed) baglanti.Text = yanit.Length > 0 ? "● Yerel yanıt tamamlandı" : "Model boş yanıt verdi. Yeniden deneyebilirsin.";
            }
            catch (OperationCanceledException) { if (!baglanti.IsDisposed) baglanti.Text = cts.IsCancellationRequested ? "Yanıt durduruldu." : "Yanıt süresi doldu. Daha kısa bir soru deneyebilirsin."; }
            catch (Exception ex) { if (!baglanti.IsDisposed) baglanti.Text = ex is KariyerAsistaniException or ArgumentException ? ex.Message : "Yanıt alınamadı. Ollama'yı kontrol et."; }
            finally
            {
                if (!sohbet.IsDisposed) sohbet.AppendText("\n\n");
                if (!gonder.IsDisposed) { gonder.Enabled = yenile.Enabled = model.Enabled = true; durdur.Enabled = false; }
                if (ReferenceEquals(_asistanIptal, cts)) _asistanIptal = null;
                cts.Dispose();
            }
        };
        sayfa.Controls.Add(sohbetKarti); sayfa.Controls.Add(altAlan); sayfa.Controls.Add(onermeler); sayfa.Controls.Add(secimler); sayfa.Controls.Add(araclar); sayfa.Controls.Add(baslik);
        _icerik.Controls.Add(sayfa);
        await ModelleriYukleAsync();
    }
    private static void BaslikYaz(RichTextBox kutu, string ad)
    {
        kutu.SelectionStart = kutu.TextLength;
        kutu.SelectionColor = ad == "Sen" ? OgrenciTema.Ikincil : OgrenciTema.Vurgu;
        kutu.SelectionFont = OgrenciTema.YaziTipi(10, FontStyle.Bold); kutu.AppendText(ad + "\n");
        kutu.SelectionFont = OgrenciTema.YaziTipi(11); kutu.SelectionColor = OgrenciTema.Yazi;
    }
    private static void MesajYaz(RichTextBox kutu, string ad, string metin) { BaslikYaz(kutu, ad); kutu.AppendText(metin + "\n\n"); }
}
