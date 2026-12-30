namespace KariyerPusulasi.WinForms;

/// <summary>Ayrı masaüstü yönetim girişinin ortak uygulamayı başlatmasını sağlar.</summary>
public static class YonetimBaslatici
{
    [STAThread]
    public static int Calistir(string[] args) => Program.Main(["--yonetim", .. args]);
}
