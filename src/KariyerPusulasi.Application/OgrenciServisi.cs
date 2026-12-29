using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public sealed class OgrenciServisi(IKariyerOturumuFabrikasi fabrika) : ServisTemeli(fabrika)
{
    public async Task<IReadOnlyList<Ogrenci>> ListeleAsync(CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        return (await oturum.ListeleAsync<Ogrenci>(ct)).OrderBy(x => x.AdSoyad).ToList();
    }

    public async Task<Ogrenci> EkleAsync(OgrenciGirdisi girdi, CancellationToken ct = default)
    {
        var ogrenci = new Ogrenci(girdi.OgrenciNo, girdi.AdSoyad, girdi.Bolum, girdi.Sinif,
            girdi.Eposta, girdi.IlgiAlanlari, girdi.TercihSehir);
        await using var oturum = Fabrika.Ac();
        oturum.Ekle(ogrenci);
        await oturum.KaydetAsync(ct);
        return ogrenci;
    }

    public async Task GuncelleAsync(Guid id, Guid surum, OgrenciGirdisi girdi, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var ogrenci = await BulAsync<Ogrenci>(oturum, id, ct);
        SurumKontrol(ogrenci, surum);
        ogrenci.Guncelle(girdi.OgrenciNo, girdi.AdSoyad, girdi.Bolum, girdi.Sinif,
            girdi.Eposta, girdi.IlgiAlanlari, girdi.TercihSehir);
        await oturum.KaydetAsync(ct);
    }

    public async Task SilAsync(Guid id, Guid surum, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var ogrenci = await BulAsync<Ogrenci>(oturum, id, ct);
        SurumKontrol(ogrenci, surum);
        oturum.Sil(ogrenci);
        await oturum.KaydetAsync(ct);
    }
}
