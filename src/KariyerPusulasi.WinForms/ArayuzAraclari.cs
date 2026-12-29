using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using KariyerPusulasi.Application;

namespace KariyerPusulasi.WinForms;

internal sealed record Secenek(Guid Id, string Ad);

internal static class ArayuzAraclari
{
    public static SimpleButton Dugme(string yazi, EventHandler tiklama)
    {
        var dugme = new SimpleButton { Text = yazi, AutoSize = true, Height = 32, Margin = new Padding(4), Padding = new Padding(8, 3, 8, 3) };
        dugme.Click += tiklama;
        return dugme;
    }

    public static LookUpEdit Secim(IEnumerable<Secenek> secenekler, Guid? id = null, int genislik = 180)
    {
        var kontrol = new LookUpEdit { Width = genislik };
        SecenekleriYukle(kontrol, secenekler, id);
        kontrol.Properties.DisplayMember = nameof(Secenek.Ad);
        kontrol.Properties.ValueMember = nameof(Secenek.Id);
        kontrol.Properties.NullText = "Seçin";
        kontrol.Properties.ShowHeader = false;
        kontrol.Properties.ShowFooter = false;
        kontrol.Properties.Columns.Add(new LookUpColumnInfo(nameof(Secenek.Ad)));
        return kontrol;
    }

    public static void SecenekleriYukle(LookUpEdit kontrol, IEnumerable<Secenek> secenekler, Guid? id)
    {
        var liste = secenekler.ToList();
        kontrol.Properties.DataSource = liste;
        kontrol.EditValue = id.HasValue && liste.Any(x => x.Id == id) ? id.Value : liste.FirstOrDefault()?.Id;
    }

    public static Guid Kimlik(LookUpEdit kontrol) => kontrol.EditValue is Guid id ? id : Guid.Empty;
    public static DateEdit Tarih(DateOnly? tarih = null)
    {
        var kontrol = new DateEdit { Width = 125, EditValue = tarih?.ToDateTime(TimeOnly.MinValue) };
        kontrol.Properties.AllowNullInput = DefaultBoolean.True;
        kontrol.Properties.NullText = "Tarih seçin";
        kontrol.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        kontrol.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        kontrol.Properties.EditFormat.FormatString = "dd.MM.yyyy";
        kontrol.Properties.EditFormat.FormatType = FormatType.DateTime;
        return kontrol;
    }
    public static DateOnly? TarihOku(DateEdit kontrol) => kontrol.EditValue is DateTime tarih ? DateOnly.FromDateTime(tarih) : null;
    public static string DurumAdi(object? durum) => durum?.ToString() switch
    {
        "Hazirlaniyor" => "Hazırlanıyor", "Basvuruldu" => "Başvuruldu", "Gorusme" => "Görüşme",
        "GeriCekildi" => "Geri çekildi", "SuresiGecmis" => "Süresi geçmiş", "Tum" => "Tümü", _ => durum?.ToString() ?? ""
    };

    public static void HataGoster(IWin32Window sahip, Exception hata)
    {
        var mesaj = hata is ArgumentException or TekrarKayitException or KayitBulunamadiException or
            BagliKayitException or EszamanlilikException or VeriErisimException or GirisReddedildiException or KariyerAsistaniException
            ? hata.Message
            : hata is IOException or UnauthorizedAccessException
                ? "Dosya işlemi tamamlanamadı. Dosya iznini, disk alanını ve dosyanın başka bir uygulamada açık olup olmadığını kontrol edin."
                : "İşlem tamamlanamadı. Listeyi yenileyip tekrar deneyin.";
        XtraMessageBox.Show(sahip, mesaj, "KariyerPusulasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

internal sealed class ListePaneli : UserControl
{
    public FlowLayoutPanel Araclar { get; } = new() { Dock = DockStyle.Top, Height = 48, WrapContents = true, Padding = new Padding(4), AutoScroll = true };
    public GridControl Grid { get; } = new() { Dock = DockStyle.Fill };
    public GridView Gorunum { get; }

    public ListePaneli()
    {
        Dock = DockStyle.Fill;
        Gorunum = new GridView(Grid);
        Grid.MainView = Gorunum;
        Grid.ViewCollection.Add(Gorunum);
        Gorunum.OptionsBehavior.Editable = false;
        Gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        Gorunum.OptionsView.ShowGroupPanel = false;
        Gorunum.OptionsView.ShowAutoFilterRow = true;
        Gorunum.OptionsView.EnableAppearanceEvenRow = true;
        Gorunum.OptionsView.RowAutoHeight = false;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.FindNullPrompt = "Bu listedeki kayıtlarda ara…";
        Gorunum.OptionsView.ColumnAutoWidth = false;
        Gorunum.RowHeight = 32;
        Gorunum.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Value is DateOnly tarih) e.DisplayText = tarih.ToString("dd.MM.yyyy");
            if (e.Value is KariyerPusulasi.Domain.BasvuruDurumu durum) e.DisplayText = ArayuzAraclari.DurumAdi(durum);
            if (e.Value is bool bayrak) e.DisplayText = bayrak ? "Evet" : "Hayır";
        };
        Controls.Add(Grid);
        Controls.Add(Araclar);
    }

    public T Secili<T>() where T : class => Gorunum.GetFocusedRow() as T ?? throw new ArgumentException("Önce listeden bir kayıt seçin.");

    public void Yukle<T>(IEnumerable<T> kayitlar)
    {
        Grid.DataSource = kayitlar.ToList();
        Gorunum.PopulateColumns();
        var gizli = new HashSet<string> { "Id", "Surum", "KategoriId", "FirsatId", "NormalizeAd", "NormalizeOgrenciNo", "AramaMetni", "NormalizeKurum", "NormalizeSehir", "Aciklama", "KaynakBaglantisi" };
        var basliklar = new Dictionary<string, string>
        {
            ["Ad"] = "Kategori", ["AdSoyad"] = "Ad soyad", ["OgrenciNo"] = "Öğrenci no", ["Bolum"] = "Bölüm", ["Sinif"] = "Sınıf",
            ["Eposta"] = "E-posta", ["IlgiAlanlari"] = "İlgi alanları", ["TercihSehir"] = "Tercih edilen şehir",
            ["Baslik"] = "Fırsat", ["Kurum"] = "Kurum", ["Sehir"] = "Şehir", ["Kategori"] = "Kategori",
            ["SonBasvuruTarihi"] = "Son başvuru", ["FavoriMi"] = "Favori", ["BasvuruVarMi"] = "Başvuru takibinde",
            ["EklenmeZamaniUtc"] = "Eklenme (UTC)", ["GuncellenmeZamaniUtc"] = "Güncellenme (UTC)",
            ["Durum"] = "Durum", ["BasvuruTarihi"] = "Başvuru tarihi", ["Notlar"] = "Notlar",
            ["Puan"] = "İçerik puanı / 100", ["Gerekce"] = "Öneri açıklaması", ["Yontem"] = "Yöntem"
        };
        foreach (DevExpress.XtraGrid.Columns.GridColumn sutun in Gorunum.Columns)
        {
            sutun.Visible = !gizli.Contains(sutun.FieldName);
            if (basliklar.TryGetValue(sutun.FieldName, out var baslik)) sutun.Caption = baslik;
            sutun.Width = sutun.FieldName is "Baslik" or "AdSoyad" or "IlgiAlanlari" or "Notlar" ? 240 : 150;
            if (sutun.FieldName == "Gerekce") sutun.Width = 390;
            if (sutun.FieldName == "Yontem") sutun.Width = 210;
            if (sutun.FieldName == "Puan")
            {
                sutun.DisplayFormat.FormatType = FormatType.Numeric;
                sutun.DisplayFormat.FormatString = "n1";
            }
        }
    }
}
