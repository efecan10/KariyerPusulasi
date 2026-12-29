using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public sealed class EtkilesimServisi(IKariyerOturumuFabrikasi fabrika, TimeProvider? saat = null) : ServisTemeli(fabrika)
{
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;

    public async Task<Favori> FavoriEkleAsync(Guid ogrenciId, Guid firsatId, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        await BulAsync<Ogrenci>(oturum, ogrenciId, ct);
        await BulAsync<Firsat>(oturum, firsatId, ct);
        var favori = new Favori(ogrenciId, firsatId, _saat.GetUtcNow().UtcDateTime);
        oturum.Ekle(favori);
        await oturum.KaydetAsync(ct);
        return favori;
    }

    public async Task<IReadOnlyList<FavoriSatiri>> FavorilerAsync(Guid ogrenciId, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        await BulAsync<Ogrenci>(oturum, ogrenciId, ct);
        return await oturum.FavorilerAsync(ogrenciId, ct);
    }

    public async Task FavoriSilAsync(Guid id, Guid surum, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var favori = await BulAsync<Favori>(oturum, id, ct);
        SurumKontrol(favori, surum);
        oturum.Sil(favori);
        await oturum.KaydetAsync(ct);
    }

    public async Task<BasvuruTakibi> BasvuruEkleAsync(Guid ogrenciId, Guid firsatId, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        await BulAsync<Ogrenci>(oturum, ogrenciId, ct);
        var firsat = await BulAsync<Firsat>(oturum, firsatId, ct);
        if (firsat.SonBasvuruTarihi < DateOnly.FromDateTime(_saat.GetLocalNow().DateTime))
            throw new ArgumentException("Süresi geçmiş fırsat için yeni başvuru takibi başlatılamaz.");
        var basvuru = new BasvuruTakibi(ogrenciId, firsatId, _saat.GetUtcNow().UtcDateTime);
        oturum.Ekle(basvuru);
        await oturum.KaydetAsync(ct);
        return basvuru;
    }

    public async Task<IReadOnlyList<BasvuruSatiri>> BasvurularAsync(Guid ogrenciId, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        await BulAsync<Ogrenci>(oturum, ogrenciId, ct);
        return await oturum.BasvurularAsync(ogrenciId, ct);
    }

    public async Task BasvuruGuncelleAsync(Guid id, Guid surum, BasvuruDurumu durum, DateOnly? tarih,
        string notlar, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var basvuru = await BulAsync<BasvuruTakibi>(oturum, id, ct);
        SurumKontrol(basvuru, surum);
        basvuru.Guncelle(durum, tarih, notlar, DateOnly.FromDateTime(_saat.GetLocalNow().DateTime), _saat.GetUtcNow().UtcDateTime);
        await oturum.KaydetAsync(ct);
    }

    public async Task BasvuruSilAsync(Guid id, Guid surum, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var basvuru = await BulAsync<BasvuruTakibi>(oturum, id, ct);
        SurumKontrol(basvuru, surum);
        oturum.Sil(basvuru);
        await oturum.KaydetAsync(ct);
    }
}
