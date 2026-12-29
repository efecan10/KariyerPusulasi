using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

// Öğrenci işlemleri ekrandan öğrenci kimliği almaz; yalnızca doğrulanmış oturumu kullanır.
public sealed class OgrenciPortalServisi(IKariyerOturumuFabrikasi fabrika, OgrenciOturumu kimlik,
    EtkilesimServisi etkilesimler, OgrenciServisi ogrenciler) : ServisTemeli(fabrika)
{
    public async Task<Ogrenci> ProfilAsync(CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        return await BulAsync<Ogrenci>(oturum, kimlik.OgrenciId, ct);
    }
    public async Task ProfilGuncelleAsync(Guid surum, OgrenciGirdisi girdi, CancellationToken ct = default)
    {
        var mevcut = await ProfilAsync(ct);
        if (girdi.OgrenciNo != mevcut.OgrenciNo) throw new ArgumentException("Öğrenci numarası profil ekranından değiştirilemez.");
        await ogrenciler.GuncelleAsync(kimlik.OgrenciId, surum, girdi, ct);
    }
    public Task<IReadOnlyList<FavoriSatiri>> FavorilerAsync(CancellationToken ct = default) => etkilesimler.FavorilerAsync(kimlik.OgrenciId, ct);
    public Task<Favori> FavoriEkleAsync(Guid firsatId, CancellationToken ct = default) => etkilesimler.FavoriEkleAsync(kimlik.OgrenciId, firsatId, ct);
    public Task<IReadOnlyList<BasvuruSatiri>> BasvurularAsync(CancellationToken ct = default) => etkilesimler.BasvurularAsync(kimlik.OgrenciId, ct);
    public Task<BasvuruTakibi> BasvuruEkleAsync(Guid firsatId, CancellationToken ct = default) => etkilesimler.BasvuruEkleAsync(kimlik.OgrenciId, firsatId, ct);

    private async Task SahibiDogrulaAsync<T>(Guid id, Func<T, Guid> sahibi, CancellationToken ct) where T : Kayit
    {
        await using var oturum = Fabrika.Ac();
        var kayit = await BulAsync<T>(oturum, id, ct);
        if (sahibi(kayit) != kimlik.OgrenciId) throw new KayitBulunamadiException();
    }
    public async Task FavoriSilAsync(Guid id, Guid surum, CancellationToken ct = default)
    {
        await SahibiDogrulaAsync<Favori>(id, x => x.OgrenciId, ct);
        await etkilesimler.FavoriSilAsync(id, surum, ct);
    }
    public async Task BasvuruGuncelleAsync(Guid id, Guid surum, BasvuruDurumu durum, DateOnly? tarih, string notlar, CancellationToken ct = default)
    {
        await SahibiDogrulaAsync<BasvuruTakibi>(id, x => x.OgrenciId, ct);
        await etkilesimler.BasvuruGuncelleAsync(id, surum, durum, tarih, notlar, ct);
    }
    public async Task BasvuruSilAsync(Guid id, Guid surum, CancellationToken ct = default)
    {
        await SahibiDogrulaAsync<BasvuruTakibi>(id, x => x.OgrenciId, ct);
        await etkilesimler.BasvuruSilAsync(id, surum, ct);
    }
}
