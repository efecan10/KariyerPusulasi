using System.Text.RegularExpressions;
using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace KariyerPusulasi.Infrastructure;

public sealed class MlNetOneriMotoru : IOneriMotoru
{
    private sealed class MetinVerisi { public string Metin { get; set; } = string.Empty; }

    public IReadOnlyList<OneriSonucu> Sirala(Ogrenci ogrenci, IReadOnlyList<FirsatSatiri> adaylar, int adet)
    {
        if (adaylar.Count == 0) return [];
        var ml = new MLContext(seed: 42);
        var metinler = new List<MetinVerisi> { new() { Metin = OneriHesabi.Profil(ogrenci) } };
        metinler.AddRange(adaylar.Select(x => new MetinVerisi { Metin = OneriHesabi.Icerik(x) }));
        var veri = ml.Data.LoadFromEnumerable(metinler);
        // Etiketli veri gerektirmeyen içerik temelli yaklaşım; kabul olasılığı tahmini değildir.
        var model = ml.Transforms.Text.FeaturizeText("Ozellikler", nameof(MetinVerisi.Metin)).Fit(veri);
        // IDataView satır imleci tamponları yeniden kullanabilir; her vektörü bağımsız kopyala.
        var vektorler = model.Transform(veri).GetColumn<VBuffer<float>>("Ozellikler").Select(vector =>
        {
            var kopya = default(VBuffer<float>);
            vector.CopyTo(ref kopya);
            return kopya;
        }).ToArray();
        var profil = Sozluk(vektorler[0]);
        var profilNorm = Math.Sqrt(profil.Values.Sum(x => (double)x * x));
        return adaylar.Select((aday, index) =>
        {
            var benzerlik = Kosinus(profil, profilNorm, vektorler[index + 1]);
            var sehirUyumu = OneriHesabi.SehirUyumu(ogrenci, aday);
            var puan = (float)Math.Clamp((0.85 * benzerlik + (sehirUyumu ? 0.15 : 0)) * 100, 0, 100);
            var gerekce = $"Metin benzerliği: %{benzerlik * 100:0.0}" +
                (sehirUyumu ? "; şehir tercihi/uzaktan çalışma uyumlu." : "; son tarih eşit puanlarda önceliklidir.");
            return new OneriSonucu(aday, puan, gerekce, "ML.NET içerik benzerliği");
        }).OrderByDescending(x => x.Puan).ThenBy(x => x.Firsat.SonBasvuruTarihi).ThenBy(x => x.Firsat.Id).Take(adet).ToList();
    }

    private static Dictionary<int, float> Sozluk(VBuffer<float> vector)
    {
        var sonuc = new Dictionary<int, float>();
        var degerler = vector.GetValues();
        var indisler = vector.GetIndices();
        for (var i = 0; i < degerler.Length; i++) sonuc[vector.IsDense ? i : indisler[i]] = degerler[i];
        return sonuc;
    }

    private static double Kosinus(Dictionary<int, float> profil, double profilNorm, VBuffer<float> vector)
    {
        double carpim = 0, norm = 0;
        var degerler = vector.GetValues();
        var indisler = vector.GetIndices();
        for (var i = 0; i < degerler.Length; i++)
        {
            var deger = degerler[i];
            norm += (double)deger * deger;
            if (profil.TryGetValue(vector.IsDense ? i : indisler[i], out var p)) carpim += (double)p * deger;
        }
        return profilNorm == 0 || norm == 0 ? 0 : carpim / (profilNorm * Math.Sqrt(norm));
    }
}

public sealed class KuralTabanliOneriMotoru : IOneriMotoru
{
    public IReadOnlyList<OneriSonucu> Sirala(Ogrenci ogrenci, IReadOnlyList<FirsatSatiri> adaylar, int adet)
    {
        var profil = OneriHesabi.Kelimeler(OneriHesabi.Profil(ogrenci));
        return adaylar.Select(aday =>
        {
            var ortak = profil.Intersect(OneriHesabi.Kelimeler(OneriHesabi.Icerik(aday))).Count();
            var puan = (float)(85.0 * ortak / Math.Max(1, profil.Count) + (OneriHesabi.SehirUyumu(ogrenci, aday) ? 15 : 0));
            return new OneriSonucu(aday, puan, $"{ortak} ortak profil sözcüğü; şehir ve son tarih dikkate alındı.", "Kural tabanlı referans");
        }).OrderByDescending(x => x.Puan).ThenBy(x => x.Firsat.SonBasvuruTarihi).ThenBy(x => x.Firsat.Id).Take(adet).ToList();
    }
}

internal static class OneriHesabi
{
    public static string Profil(Ogrenci ogrenci) => Dogrulama.Anahtar($"{ogrenci.Bolum} {ogrenci.IlgiAlanlari}");
    public static string Icerik(FirsatSatiri firsat) => Dogrulama.Anahtar($"{firsat.Kategori} {firsat.Baslik} {firsat.Aciklama}");
    public static bool SehirUyumu(Ogrenci ogrenci, FirsatSatiri firsat) =>
        (ogrenci.TercihSehir.Length > 0 && Dogrulama.Anahtar(ogrenci.TercihSehir) == Dogrulama.Anahtar(firsat.Sehir)) ||
        Dogrulama.Anahtar(firsat.Sehir) == "UZAKTAN";
    public static HashSet<string> Kelimeler(string metin) => Regex.Split(metin, @"[^\p{L}\p{N}+#]+")
        .Where(x => x.Length >= 2).ToHashSet(StringComparer.Ordinal);
}
