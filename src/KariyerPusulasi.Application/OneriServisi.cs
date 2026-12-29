using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public sealed class OneriServisi(IKariyerOturumuFabrikasi fabrika, IOneriMotoru motor, TimeProvider? saat = null) : ServisTemeli(fabrika)
{
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;
    public async Task<IReadOnlyList<OneriSonucu>> GetirAsync(Guid ogrenciId, int adet = 10, CancellationToken ct = default)
    {
        if (adet is < 1 or > 50) throw new ArgumentException("Öneri adedi 1–50 arasında olmalıdır.");
        await using var oturum = Fabrika.Ac();
        var ogrenci = await BulAsync<Ogrenci>(oturum, ogrenciId, ct);
        var adaylar = await oturum.OneriAdaylariAsync(ogrenciId, DateOnly.FromDateTime(_saat.GetLocalNow().DateTime), ct);
        return await Task.Run(() => motor.Sirala(ogrenci, adaylar, adet), ct);
    }
}
