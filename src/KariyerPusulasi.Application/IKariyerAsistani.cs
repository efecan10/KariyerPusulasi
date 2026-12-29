namespace KariyerPusulasi.Application;

public sealed record YerelModel(string Ad);
public sealed record SohbetMesaji(string Rol, string Metin);
public sealed record AsistanBaglami(string Bolum = "", int? Sinif = null, string IlgiAlanlari = "", string TercihSehir = "", FirsatSatiri? Firsat = null);
public sealed class KariyerAsistaniException(string mesaj) : Exception(mesaj);
public interface IKariyerAsistani
{
    Task<IReadOnlyList<YerelModel>> ModellerAsync(CancellationToken ct = default);
    IAsyncEnumerable<string> YanitlaAsync(string model, IReadOnlyList<SohbetMesaji> mesajlar,
        AsistanBaglami? baglam = null, CancellationToken ct = default);
}
