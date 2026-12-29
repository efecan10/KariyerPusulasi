using System.Text;

namespace KariyerPusulasi.Domain;

public sealed class Kategori
{
    public const int AdAzamiUzunluk = 50;

    private Kategori() { } // EF Core

    public Kategori(string ad)
    {
        Id = Guid.NewGuid();
        AdDegistir(ad);
    }

    public Guid Id { get; private set; }
    public string Ad { get; private set; } = string.Empty;
    public string NormalizeAd { get; private set; } = string.Empty;

    public void AdDegistir(string ad)
    {
        ArgumentNullException.ThrowIfNull(ad);
        var temizAd = ad.Trim().Normalize(NormalizationForm.FormC);
        if (temizAd.Length is 0 or > AdAzamiUzunluk)
            throw new ArgumentException("Kategori adı 1–50 karakter olmalıdır.", nameof(ad));

        Ad = temizAd;
        NormalizeAd = AnahtarOlustur(temizAd);
    }

    // Türkçe i/ı/İ/I arama ve tekrar kontrolünde aynı kabul edilir.
    public static string AnahtarOlustur(string ad) =>
        ad.Trim().Normalize(NormalizationForm.FormC)
            .Replace('ı', 'i').Replace('İ', 'i').ToUpperInvariant();
}
