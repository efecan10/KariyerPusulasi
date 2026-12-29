using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraEditors.Repository;
using DevExpress.Utils;

namespace KariyerPusulasi.WinForms;

internal static class PdfRaporu
{
    // Rapor yalnızca açıkça verilen kolonları içerir; kimlikler ve sürüm alanları dışa aktarılmaz.
    public static void Yaz<T>(IReadOnlyList<T> satirlar, string baslik, string dosya)
    {
        if (satirlar.Count == 0) throw new ArgumentException("Raporlanacak kayıt yok. Filtreleri veya öğrenci seçimini kontrol edin.");
        if (!string.Equals(Path.GetExtension(dosya), ".pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Rapor dosyasının uzantısı .pdf olmalıdır.");
        var hedef = Path.GetFullPath(dosya);
        var dizin = Path.GetDirectoryName(hedef)!;
        if (!Directory.Exists(dizin)) throw new ArgumentException("Rapor klasörü bulunamadı.");
        var gecici = Path.Combine(dizin, ".kariyer-rapor-" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using var grid = new GridControl { BindingContext = new BindingContext() };
            using var view = new GridView(grid);
            grid.MainView = view;
            grid.ViewCollection.Add(view);
            grid.DataSource = satirlar.ToList();
            grid.CreateControl();
            grid.ForceInitialize();
            view.PopulateColumns();
            grid.RefreshDataSource();
            if (view.DataRowCount != satirlar.Count) throw new IOException("Rapor verileri tabloya bağlanamadı.");
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsPrint.AutoWidth = true;
            view.OptionsPrint.PrintHeader = true;
            view.OptionsPrint.ExpandAllDetails = true;
            view.OptionsView.RowAutoHeight = true;
            view.Appearance.Row.Font = new Font("Segoe UI", 9);
            view.AppearancePrint.Row.Font = new Font("Segoe UI", 9);
            view.AppearancePrint.Row.TextOptions.WordWrap = WordWrap.Wrap;
            using var memo = new RepositoryItemMemoEdit();
            grid.RepositoryItems.Add(memo);
            foreach (DevExpress.XtraGrid.Columns.GridColumn sutun in view.Columns)
            {
                sutun.ColumnEdit = memo;
                sutun.Width = sutun.FieldName switch
                {
                    "Fırsat" => 260, "Kaynak" => 250, "Kurum" => 180, "Notlar" => 320,
                    "SonBaşvuru" or "BaşvuruTarihi" => 110, _ => 100
                };
            }
            using var printing = new PrintingSystem();
            using var link = new PrintableComponentLink(printing)
            {
                Component = grid, Landscape = true, PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4
            };
            var header = new PageHeaderFooter();
            header.Header.Content.AddRange([baslik, "", DateTime.Now.ToString("dd.MM.yyyy HH:mm")]);
            header.Footer.Content.AddRange(["KariyerPusulasi", "", "[Page # of Pages #]"]);
            link.PageHeaderFooter = header;
            link.CreateDocument();
            printing.ExportToPdf(gecici);
            using (var akis = File.OpenRead(gecici))
            {
                Span<byte> imza = stackalloc byte[5];
                if (akis.Read(imza) != 5 || !imza.SequenceEqual("%PDF-"u8))
                    throw new IOException("Geçerli PDF üretilemedi.");
            }
            File.Move(gecici, hedef, overwrite: true);
        }
        finally { if (File.Exists(gecici)) File.Delete(gecici); }
    }
}
