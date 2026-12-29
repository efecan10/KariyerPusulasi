using System.Net.Mail;
using System.Text;

namespace KariyerPusulasi.Domain;

public static class Dogrulama
{
    public static string Metin(string? deger, string alan, int azami, bool zorunlu = true)
    {
        var temiz = (deger ?? string.Empty).Trim().Normalize(NormalizationForm.FormC);
        if ((zorunlu && temiz.Length == 0) || temiz.Length > azami || temiz.Contains('\0'))
            throw new ArgumentException($"{alan} {(zorunlu ? "1" : "0")}–{azami} karakter olmalıdır.");
        return temiz;
    }

    public static string Anahtar(string deger) => deger.Trim().Normalize(NormalizationForm.FormC)
        .Replace('ı', 'i').Replace('İ', 'i').ToUpperInvariant();

    public static Guid Kimlik(Guid id, string alan) => id != Guid.Empty
        ? id : throw new ArgumentException($"{alan} seçilmelidir.");

    public static string Eposta(string? deger)
    {
        var eposta = Metin(deger, "E-posta", 254, false);
        if (eposta.Length > 0 && (!MailAddress.TryCreate(eposta, out var adres) || adres.Address != eposta))
            throw new ArgumentException("Geçerli bir e-posta adresi girin.");
        return eposta;
    }

    public static string KaynakUrl(string deger)
    {
        var metin = Metin(deger, "Kaynak bağlantısı", 2048);
        if (!Uri.TryCreate(metin, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrWhiteSpace(uri.Host) || uri.UserInfo.Length > 0)
            throw new ArgumentException("Kaynak bağlantısı kullanıcı adı/parola içermeyen mutlak bir HTTP veya HTTPS adresi olmalıdır.");
        var builder = new UriBuilder(uri) { Fragment = string.Empty, Host = uri.IdnHost.ToLowerInvariant() };
        return Metin(builder.Uri.AbsoluteUri, "Kaynak bağlantısı", 2048);
    }
}
