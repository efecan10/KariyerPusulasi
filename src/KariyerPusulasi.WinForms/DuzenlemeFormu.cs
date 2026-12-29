using DevExpress.XtraEditors;

namespace KariyerPusulasi.WinForms;

internal sealed class DuzenlemeFormu : XtraForm
{
    private readonly TableLayoutPanel _alanlar = new() { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(14) };
    private readonly SimpleButton _kaydet;
    private readonly SimpleButton _iptal;
    private bool _kaydediliyor;

    public DuzenlemeFormu(string baslik)
    {
        Text = baslik;
        ClientSize = new Size(690, 570);
        MinimumSize = new Size(580, 430);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        _alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
        _alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var kaydirma = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        kaydirma.Controls.Add(_alanlar);
        var alt = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 55, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8) };
        _iptal = ArayuzAraclari.Dugme("Vazgeç", (_, _) => { DialogResult = DialogResult.Cancel; Close(); });
        _kaydet = ArayuzAraclari.Dugme("Kaydet", (_, _) => { });
        alt.Controls.Add(_iptal);
        alt.Controls.Add(_kaydet);
        Controls.Add(kaydirma);
        Controls.Add(alt);
        AcceptButton = _kaydet;
        CancelButton = _iptal;
        FormClosing += (_, e) => { if (_kaydediliyor) e.Cancel = true; };
    }

    public T Alan<T>(string etiket, T kontrol, int yukseklik = 38) where T : Control
    {
        var satir = _alanlar.RowCount++;
        _alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik));
        var label = new LabelControl { Text = etiket, AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Fill };
        kontrol.Dock = DockStyle.Fill;
        kontrol.Margin = new Padding(4, 5, 4, 5);
        kontrol.AccessibleName = etiket;
        _alanlar.Controls.Add(label, 0, satir);
        _alanlar.Controls.Add(kontrol, 1, satir);
        return kontrol;
    }

    public TextEdit Metin(string etiket, string deger, int azami) =>
        Alan(etiket, new TextEdit { Text = deger, Properties = { MaxLength = azami } });
    public MemoEdit UzunMetin(string etiket, string deger, int azami, int yukseklik = 105) =>
        Alan(etiket, new MemoEdit { Text = deger, Properties = { MaxLength = azami } }, yukseklik);

    public void Kaydet(Func<Task> islem)
    {
        _kaydet.Click += async (_, _) =>
        {
            if (_kaydediliyor) return;
            _kaydediliyor = true;
            _kaydet.Enabled = _iptal.Enabled = false;
            try
            {
                await islem();
                _kaydediliyor = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { ArayuzAraclari.HataGoster(this, ex); }
            finally { _kaydediliyor = false; _kaydet.Enabled = _iptal.Enabled = true; }
        };
    }
}
