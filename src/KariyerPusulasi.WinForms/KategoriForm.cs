using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

public sealed class KategoriForm : Form
{
    private readonly KategoriServisi _servis;
    private readonly TextBox _ad = new() { Width = 220, MaxLength = 50, AccessibleName = "Kategori adı" };
    private readonly Button _ekle = new() { Text = "Kategori ekle", AutoSize = true };
    private readonly ListBox _liste = new() { Dock = DockStyle.Fill, DisplayMember = "Ad" };
    private readonly Label _durum = new() { Dock = DockStyle.Bottom, Height = 40, AutoEllipsis = true };

    public KategoriForm(KategoriServisi servis)
    {
        _servis = servis;
        Text = "KariyerPusulasi — Kategori bağlantı örneği";
        ClientSize = new Size(620, 380);
        StartPosition = FormStartPosition.CenterScreen;
        var ust = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };
        ust.Controls.Add(new Label { Text = "Kategori adı:", AutoSize = true });
        ust.Controls.Add(_ad);
        ust.Controls.Add(_ekle);
        Controls.Add(_liste);
        Controls.Add(_durum);
        Controls.Add(ust);
        AcceptButton = _ekle;
        _ekle.Click += async (_, _) => await CalistirAsync(async () =>
        {
            await _servis.EkleAsync(_ad.Text);
            _ad.Clear();
            await YenileAsync();
            _durum.Text = "Kategori kaydedildi. Uygulama kapatılsa da veri korunur.";
        });
        Shown += async (_, _) => await CalistirAsync(YenileAsync);
    }

    private async Task YenileAsync() => _liste.DataSource = (await _servis.ListeleAsync()).ToList();

    private async Task CalistirAsync(Func<Task> islem)
    {
        _ekle.Enabled = false;
        try { await islem(); }
        catch (ArgumentException ex) { _durum.Text = ex.Message; }
        catch (TekrarKayitException ex) { _durum.Text = ex.Message; }
        catch (Exception) { _durum.Text = "Veritabanı işlemi tamamlanamadı. Yazma iznini ve dosyanın kullanılabilirliğini kontrol edin."; }
        finally { _ekle.Enabled = true; }
    }
}
