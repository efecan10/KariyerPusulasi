using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public interface IKategoriDeposu
{
    Task<IReadOnlyList<Kategori>> ListeleAsync(CancellationToken cancellationToken = default);
    Task EkleAsync(Kategori kategori, CancellationToken cancellationToken = default);
}

public sealed class TekrarKayitException() : Exception("Bu kategori zaten kayıtlı.");
