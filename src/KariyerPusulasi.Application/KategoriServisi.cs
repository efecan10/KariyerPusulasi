using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public sealed class KategoriServisi(IKariyerOturumuFabrikasi fabrika) : ServisTemeli(fabrika)
{
    public async Task<IReadOnlyList<Kategori>> ListeleAsync(CancellationToken cancellationToken = default)
    {
        await using var oturum = Fabrika.Ac();
        return (await oturum.ListeleAsync<Kategori>(cancellationToken)).OrderBy(x => x.Ad).ToList();
    }

    public async Task<Kategori> EkleAsync(string ad, CancellationToken cancellationToken = default)
    {
        var kategori = new Kategori(ad);
        await using var oturum = Fabrika.Ac();
        oturum.Ekle(kategori);
        await oturum.KaydetAsync(cancellationToken);
        return kategori;
    }

    public async Task GuncelleAsync(Guid id, Guid surum, string ad, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var kategori = await BulAsync<Kategori>(oturum, id, ct);
        SurumKontrol(kategori, surum);
        kategori.AdDegistir(ad);
        await oturum.KaydetAsync(ct);
    }

    public async Task SilAsync(Guid id, Guid surum, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var kategori = await BulAsync<Kategori>(oturum, id, ct);
        SurumKontrol(kategori, surum);
        oturum.Sil(kategori);
        await oturum.KaydetAsync(ct);
    }
}
