using System.Diagnostics;
using DevExpress.XtraEditors;
using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed class FirsatDetayFormu : XtraForm
{
    public bool AsistanaGit { get; private set; }
    private bool _mesgul;
    public FirsatDetayFormu(FirsatSatiri firsat, Func<Task> kaydet, Func<Task> takip, Action asistan)
    {
        Text = "Fırsat ayrıntıları · KariyerPusulası";
        ClientSize = new Size(850, 720); MinimumSize = new Size(760, 650);
        Font = OgrenciTema.YaziTipi(); StartPosition = FormStartPosition.CenterParent; ShowInTaskbar = false; BackColor = Color.White;
        var govde = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
        var kategori = OgrenciTema.Etiket(firsat.Kategori.ToUpperInvariant(), 9, OgrenciTema.Vurgu, FontStyle.Bold); kategori.Dock = DockStyle.Top; kategori.Height = 30;
        var baslik = OgrenciTema.Etiket(firsat.Baslik, 23, stil: FontStyle.Bold); baslik.Dock = DockStyle.Top; baslik.Height = 94;
        var kurum = OgrenciTema.Etiket(firsat.Kurum, 12, OgrenciTema.Ikincil); kurum.Dock = DockStyle.Top; kurum.Height = 40;
        var meta = OgrenciTema.Etiket($"{firsat.Sehir}     ·     Son başvuru: {firsat.SonBasvuruTarihi:dd MMMM yyyy}", 10, OgrenciTema.Ikincil); meta.Dock = DockStyle.Top; meta.Height = 40;
        var aciklama = new MemoEdit { Dock = DockStyle.Fill, Text = firsat.Aciklama, Properties = { ReadOnly = true, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder } };
        aciklama.Properties.Appearance.Font = OgrenciTema.YaziTipi(11);
        var kaynak = OgrenciTema.Etiket(firsat.KaynakBaglantisi, 9, OgrenciTema.Ikincil); kaynak.Dock = DockStyle.Bottom; kaynak.Height = 36; kaynak.AutoEllipsis = true;
        govde.Controls.Add(aciklama); govde.Controls.Add(kaynak); govde.Controls.Add(meta); govde.Controls.Add(kurum); govde.Controls.Add(baslik); govde.Controls.Add(kategori);
        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 94, Padding = new Padding(30, 14, 20, 8), BackColor = OgrenciTema.Zemin };
        var git = OgrenciTema.Dugme("Kaynakta başvur", true, 180);
        var favori = OgrenciTema.Dugme(firsat.FavoriMi ? "Kaydedildi" : "Kaydet", false, 120); favori.Enabled = !firsat.FavoriMi;
        var basvuru = OgrenciTema.Dugme(firsat.BasvuruVarMi ? "Takibinde" : "Takibe al", false, 120);
        basvuru.Enabled = !firsat.BasvuruVarMi && firsat.SonBasvuruTarihi >= DateOnly.FromDateTime(DateTime.Today);
        var ai = OgrenciTema.Dugme("Pusula AI'a sor", false, 160);
        git.Click += (_, _) =>
        {
            try { var url = KariyerPusulasi.Domain.Dogrulama.KaynakUrl(firsat.KaynakBaglantisi); Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception ex) { ArayuzAraclari.HataGoster(this, ex); }
        };
        favori.Click += async (_, _) => await UygulaAsync(favori, kaydet, "Kaydedildi");
        basvuru.Click += async (_, _) => await UygulaAsync(basvuru, takip, "Takibinde");
        ai.Click += (_, _) => { asistan(); AsistanaGit = true; Close(); };
        alt.Controls.AddRange([git, favori, basvuru, ai]);
        var not = OgrenciTema.Etiket("Gerçek başvuru kaynak sitede tamamlanır. Takibe almak kuruma başvuru göndermez.", 8.5f, OgrenciTema.Ikincil);
        not.Size = new Size(750, 25); alt.SetFlowBreak(ai, true); alt.Controls.Add(not);
        Controls.Add(govde); Controls.Add(alt);
        FormClosing += (_, e) => { if (_mesgul) e.Cancel = true; };
    }
    private async Task UygulaAsync(SimpleButton dugme, Func<Task> islem, string basari)
    {
        if (_mesgul) return;
        _mesgul = true; dugme.Enabled = false;
        try { await islem(); dugme.Text = basari; }
        catch (Exception ex) { dugme.Enabled = true; ArayuzAraclari.HataGoster(this, ex); }
        finally { _mesgul = false; }
    }
}
