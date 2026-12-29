using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace KariyerPusulasi.WinForms;

internal static class OgrenciTema
{
    public static readonly Color Lacivert = Color.FromArgb(19, 42, 53);
    public static readonly Color Vurgu = Color.FromArgb(23, 112, 97);
    public static readonly Color AcikVurgu = Color.FromArgb(232, 244, 239);
    public static readonly Color Zemin = Color.FromArgb(245, 247, 249);
    public static readonly Color Yazi = Color.FromArgb(28, 46, 57);
    public static readonly Color Ikincil = Color.FromArgb(105, 122, 133);
    public static readonly Color Cizgi = Color.FromArgb(225, 232, 237);
    public static Font YaziTipi(float boyut = 10, FontStyle stil = FontStyle.Regular) => new("Segoe UI", boyut, stil);

    public static Label Etiket(string metin, float boyut = 10, Color? renk = null, FontStyle stil = FontStyle.Regular) =>
        new() { Text = metin, Font = YaziTipi(boyut, stil), ForeColor = renk ?? Yazi, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, BackColor = Color.Transparent, UseCompatibleTextRendering = false };

    public static SimpleButton Dugme(string metin, bool birincil = false, int genislik = 140)
    {
        var dugme = new SimpleButton { Text = metin, AutoSize = false, Margin = new Padding(0, 0, 10, 0), ButtonStyle = BorderStyles.NoBorder };
        dugme.LookAndFeel.UseDefaultLookAndFeel = false;
        dugme.LookAndFeel.Style = LookAndFeelStyle.Flat;
        dugme.Appearance.Font = YaziTipi(10, FontStyle.Bold);
        dugme.Appearance.BackColor = birincil ? Vurgu : AcikVurgu;
        dugme.Appearance.ForeColor = birincil ? Color.White : Vurgu;
        dugme.Appearance.Options.UseBackColor = dugme.Appearance.Options.UseForeColor = true;
        dugme.Cursor = Cursors.Hand;
        dugme.Size = new Size(genislik, 42);
        return dugme;
    }

    public static TextEdit Girdi(string ipucu, bool parola = false)
    {
        var girdi = new TextEdit { AccessibleName = ipucu };
        girdi.Properties.AutoHeight = false;
        girdi.Properties.Appearance.Font = YaziTipi();
        girdi.Properties.Appearance.BackColor = Color.White;
        girdi.Properties.BorderStyle = BorderStyles.Simple;
        girdi.Properties.NullValuePrompt = ipucu;
        girdi.Properties.UseSystemPasswordChar = parola;
        girdi.Properties.MaxLength = parola ? 128 : 200;
        girdi.Height = 44;
        return girdi;
    }
}

internal class YuzeyPaneli : Panel
{
    public YuzeyPaneli() { DoubleBuffered = true; BackColor = Color.White; Padding = new Padding(20); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var kalem = new Pen(OgrenciTema.Cizgi);
        e.Graphics.DrawRectangle(kalem, 0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1));
    }
}
