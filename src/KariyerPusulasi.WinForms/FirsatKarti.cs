using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed class FirsatKarti : YuzeyPaneli
{
    private readonly ToolTip _ipucu = new();
    public FirsatSatiri Firsat { get; }
    public event EventHandler? DetayIstendi;
    public event EventHandler? KaydetIstendi;

    public FirsatKarti(FirsatSatiri firsat, string? oneriAciklamasi = null)
    {
        Firsat = firsat;
        Width = 460;
        Height = oneriAciklamasi is null ? 235 : 265;
        Margin = new Padding(0, 0, 18, 18);
        AccessibleName = firsat.Baslik;
        var rozet = OgrenciTema.Etiket(firsat.Kategori.ToUpperInvariant(), 8.5f, OgrenciTema.Vurgu, FontStyle.Bold);
        rozet.BackColor = OgrenciTema.AcikVurgu;
        rozet.Size = new Size(90, 26);
        rozet.TextAlign = ContentAlignment.MiddleCenter;
        rozet.Location = new Point(20, 18);
        var gun = firsat.SonBasvuruTarihi.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;
        var ornek = firsat.KaynakBaglantisi.StartsWith("https://example.org/kariyer-demo/", StringComparison.OrdinalIgnoreCase);
        var sure = OgrenciTema.Etiket(ornek ? "Örnek fırsat" : gun < 0 ? "Süresi doldu" : gun <= 7 ? $"Son {gun + 1} gün" : "Başvurular açık", 9, gun <= 7 ? Color.FromArgb(158, 100, 28) : OgrenciTema.Ikincil);
        sure.TextAlign = ContentAlignment.MiddleRight;
        sure.SetBounds(210, 19, 230, 24);
        sure.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        var baslik = OgrenciTema.Etiket(firsat.Baslik, 14, stil: FontStyle.Bold);
        baslik.SetBounds(20, 56, 420, 52);
        baslik.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        baslik.AutoEllipsis = true;
        _ipucu.SetToolTip(baslik, firsat.Baslik);
        var kurum = OgrenciTema.Etiket(firsat.Kurum, 10.5f, OgrenciTema.Ikincil);
        kurum.SetBounds(20, 112, 420, 24);
        kurum.Anchor = baslik.Anchor;
        kurum.AutoEllipsis = true;
        var konum = OgrenciTema.Etiket($"{firsat.Sehir}   ·   Son başvuru: {firsat.SonBasvuruTarihi:dd MMM yyyy}", 9.5f, OgrenciTema.Ikincil);
        konum.SetBounds(20, 141, 420, 24);
        konum.Anchor = baslik.Anchor;
        konum.AutoEllipsis = true;
        var detay = OgrenciTema.Dugme("Fırsatı incele", true, 145);
        detay.Location = new Point(20, Height - 60);
        detay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        detay.Click += (_, _) => DetayIstendi?.Invoke(this, EventArgs.Empty);
        var kaydet = OgrenciTema.Dugme(firsat.FavoriMi ? "Kaydedildi" : "Kaydet", false, 120);
        kaydet.Location = new Point(176, Height - 60);
        kaydet.Anchor = detay.Anchor;
        kaydet.Click += (_, _) => KaydetIstendi?.Invoke(this, EventArgs.Empty);
        Controls.AddRange([rozet, sure, baslik, kurum, konum, detay, kaydet]);
        if (oneriAciklamasi is not null)
        {
            var aciklama = OgrenciTema.Etiket(oneriAciklamasi, 9, OgrenciTema.Vurgu);
            aciklama.SetBounds(20, 170, 420, 25);
            aciklama.Anchor = baslik.Anchor;
            aciklama.AutoEllipsis = true;
            _ipucu.SetToolTip(aciklama, oneriAciklamasi);
            Controls.Add(aciklama);
        }
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) _ipucu.Dispose();
        base.Dispose(disposing);
    }
}
