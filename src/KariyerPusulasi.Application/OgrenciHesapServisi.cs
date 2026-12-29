using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public enum ParolaSonucu { Hatali, Dogru, OzetYenilensin }
public interface IParolaDogrulayici
{
    string Ozetle(string parola);
    ParolaSonucu Dogrula(string ozet, string parola);
}
public sealed class GirisReddedildiException() : Exception("Giriş yapılamadı. Bilgilerinizi kontrol edin; art arda hatalı denemelerde 15 dakika bekleyin.");

public sealed class OgrenciOturumu
{
    private readonly Guid _ogrenciId;
    private bool _acik = true;
    internal OgrenciOturumu(Guid id, bool demo = false) { _ogrenciId = id; Demo = demo; }
    public Guid OgrenciId => _acik ? _ogrenciId : throw new GirisReddedildiException();
    public bool Demo { get; }
    public void CikisYap() => _acik = false;
}

public sealed class OgrenciHesapServisi(IKariyerOturumuFabrikasi fabrika, IParolaDogrulayici parolalar,
    TimeProvider? saat = null, bool demo = false) : ServisTemeli(fabrika)
{
    private readonly TimeProvider _saat = saat ?? TimeProvider.System;
    private readonly string _bosOzet = parolalar.Ozetle(Guid.NewGuid().ToString("N"));
    private static void ParolaKontrol(string parola)
    {
        if (string.IsNullOrWhiteSpace(parola) || parola.Length is < 8 or > 128)
            throw new ArgumentException("Parola 8–128 karakter arasında olmalıdır.");
    }

    public async Task<OgrenciOturumu> KayitOlAsync(OgrenciGirdisi girdi, string parola, CancellationToken ct = default)
    {
        ParolaKontrol(parola);
        var ogrenci = new Ogrenci(girdi.OgrenciNo, girdi.AdSoyad, girdi.Bolum, girdi.Sinif,
            girdi.Eposta, girdi.IlgiAlanlari, girdi.TercihSehir);
        var hesap = new OgrenciHesabi(ogrenci.Id, parolalar.Ozetle(parola));
        await using var oturum = Fabrika.Ac();
        oturum.Ekle(ogrenci);
        oturum.Ekle(hesap);
        await oturum.KaydetAsync(ct);
        return new(ogrenci.Id);
    }

    public async Task<OgrenciOturumu> GirisAsync(string ogrenciNo, string parola, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(parola) || parola.Length > 128) throw new GirisReddedildiException();
        var anahtar = Dogrulama.Anahtar(ogrenciNo ?? "");
        await using var oturum = Fabrika.Ac();
        var ogrenci = await oturum.IlkAsync<Ogrenci>(x => x.NormalizeOgrenciNo == anahtar, ct);
        var hesap = ogrenci is null ? null : await oturum.IlkAsync<OgrenciHesabi>(x => x.OgrenciId == ogrenci.Id, ct);
        var simdi = _saat.GetUtcNow().UtcDateTime;
        if (hesap is null)
        {
            parolalar.Dogrula(_bosOzet, parola);
            throw new GirisReddedildiException();
        }
        if (hesap.KilitliMi(simdi)) throw new GirisReddedildiException();
        var sonuc = parolalar.Dogrula(hesap.ParolaOzeti, parola);
        if (sonuc == ParolaSonucu.Hatali)
        {
            hesap.HataliGiris(simdi);
            await oturum.KaydetAsync(ct);
            throw new GirisReddedildiException();
        }
        if (sonuc == ParolaSonucu.OzetYenilensin) hesap.ParolaDegistir(parolalar.Ozetle(parola));
        else hesap.BasariliGiris();
        await oturum.KaydetAsync(ct);
        return new(hesap.OgrenciId);
    }

    public async Task<OgrenciOturumu> DemoGirisiAsync(CancellationToken ct = default)
    {
        if (!demo) throw new GirisReddedildiException();
        await using var oturum = Fabrika.Ac();
        var ogrenci = await oturum.IlkAsync<Ogrenci>(x => x.OgrenciNo == "DEMO-001", ct) ?? throw new KayitBulunamadiException();
        return new(ogrenci.Id, true);
    }

    public async Task ParolaDegistirAsync(OgrenciOturumu kimlik, string mevcut, string yeni, CancellationToken ct = default)
    {
        ParolaKontrol(yeni);
        await using var oturum = Fabrika.Ac();
        var id = kimlik.OgrenciId;
        var hesap = await oturum.IlkAsync<OgrenciHesabi>(x => x.OgrenciId == id, ct) ?? throw new GirisReddedildiException();
        if (parolalar.Dogrula(hesap.ParolaOzeti, mevcut) == ParolaSonucu.Hatali) throw new GirisReddedildiException();
        hesap.ParolaDegistir(parolalar.Ozetle(yeni));
        await oturum.KaydetAsync(ct);
    }
}
