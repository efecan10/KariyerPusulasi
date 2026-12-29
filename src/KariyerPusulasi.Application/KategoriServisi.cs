using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public sealed class KategoriServisi(IKategoriDeposu depo)
{
    public Task<IReadOnlyList<Kategori>> ListeleAsync(CancellationToken cancellationToken = default) =>
        depo.ListeleAsync(cancellationToken);

    public async Task<Kategori> EkleAsync(string ad, CancellationToken cancellationToken = default)
    {
        var kategori = new Kategori(ad);
        await depo.EkleAsync(kategori, cancellationToken);
        return kategori;
    }
}
