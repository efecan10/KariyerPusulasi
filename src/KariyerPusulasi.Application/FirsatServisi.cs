using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public sealed class FirsatServisi(IKariyerOturumuFabrikasi fabrika, TimeProvider? saat = null) : ServisTemeli(fabrika)
{
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;
    private DateOnly Bugun => DateOnly.FromDateTime(_saat.GetLocalNow().DateTime);

    public async Task<FirsatSatiri> GetirAsync(Guid id, Guid? ogrenciId = null, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var firsat = await BulAsync<Firsat>(oturum, id, ct);
        var kategori = await BulAsync<Kategori>(oturum, firsat.KategoriId, ct);
        var favori = ogrenciId.HasValue && await oturum.IlkAsync<Favori>(x => x.OgrenciId == ogrenciId && x.FirsatId == id, ct) is not null;
        var basvuru = ogrenciId.HasValue && await oturum.IlkAsync<BasvuruTakibi>(x => x.OgrenciId == ogrenciId && x.FirsatId == id, ct) is not null;
        return new(firsat.Id, firsat.Surum, firsat.KategoriId, kategori.Ad, firsat.Baslik, firsat.Kurum, firsat.Sehir,
            firsat.Aciklama, firsat.SonBasvuruTarihi, firsat.KaynakBaglantisi, favori, basvuru);
    }

    public async Task<Sayfa<FirsatSatiri>> AraAsync(FirsatFiltresi filtre, CancellationToken ct = default)
    {
        if (filtre.SayfaNo < 1 || filtre.SayfaNo > 100000 || filtre.SayfaBoyutu is < 1 or > 200)
            throw new ArgumentException("Sayfa numarası 1–100000, sayfa boyutu 1–200 arasında olmalıdır.");
        if (!Enum.IsDefined(filtre.Gorunum)) throw new ArgumentException("Geçersiz görünüm.");
        if (filtre.EnErken > filtre.EnGec) throw new ArgumentException("Başlangıç tarihi bitişten sonra olamaz.");
        if (filtre.SadeceFavoriler && filtre.OgrenciId is null)
            throw new ArgumentException("Favorileri filtrelemek için öğrenci seçin.");
        await using var oturum = Fabrika.Ac();
        return await oturum.FirsatAraAsync(filtre, Bugun, ct);
    }

    public async Task<Firsat> EkleAsync(FirsatGirdisi girdi, CancellationToken ct = default)
    {
        var firsat = new Firsat(girdi.KategoriId, girdi.Baslik, girdi.Kurum, girdi.Sehir,
            girdi.Aciklama, girdi.SonBasvuruTarihi, girdi.KaynakBaglantisi, Bugun);
        await using var oturum = Fabrika.Ac();
        await BulAsync<Kategori>(oturum, girdi.KategoriId, ct);
        oturum.Ekle(firsat);
        await oturum.KaydetAsync(ct);
        return firsat;
    }

    public async Task GuncelleAsync(Guid id, Guid surum, FirsatGirdisi girdi, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var firsat = await BulAsync<Firsat>(oturum, id, ct);
        SurumKontrol(firsat, surum);
        await BulAsync<Kategori>(oturum, girdi.KategoriId, ct);
        firsat.Guncelle(girdi.KategoriId, girdi.Baslik, girdi.Kurum, girdi.Sehir,
            girdi.Aciklama, girdi.SonBasvuruTarihi, girdi.KaynakBaglantisi, Bugun);
        await oturum.KaydetAsync(ct);
    }

    public async Task SilAsync(Guid id, Guid surum, CancellationToken ct = default)
    {
        await using var oturum = Fabrika.Ac();
        var firsat = await BulAsync<Firsat>(oturum, id, ct);
        SurumKontrol(firsat, surum);
        oturum.Sil(firsat);
        await oturum.KaydetAsync(ct);
    }
}
