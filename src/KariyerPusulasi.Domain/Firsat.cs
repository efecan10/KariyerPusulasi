namespace KariyerPusulasi.Domain;

public sealed class Firsat : Kayit
{
    private Firsat() { }

    public Firsat(Guid kategoriId, string baslik, string kurum, string sehir, string aciklama,
        DateOnly sonBasvuruTarihi, string kaynakBaglantisi, DateOnly bugun)
    {
        if (sonBasvuruTarihi < bugun) throw new ArgumentException("Yeni fırsatın son başvuru tarihi geçmiş olamaz.");
        Guncelle(kategoriId, baslik, kurum, sehir, aciklama, sonBasvuruTarihi, kaynakBaglantisi, bugun);
    }

    public Guid KategoriId { get; private set; }
    public string Baslik { get; private set; } = string.Empty;
    public string Kurum { get; private set; } = string.Empty;
    public string Sehir { get; private set; } = string.Empty;
    public string Aciklama { get; private set; } = string.Empty;
    public DateOnly SonBasvuruTarihi { get; private set; }
    public string KaynakBaglantisi { get; private set; } = string.Empty;
    public string AramaMetni { get; private set; } = string.Empty;
    public string NormalizeKurum { get; private set; } = string.Empty;
    public string NormalizeSehir { get; private set; } = string.Empty;

    public void Guncelle(Guid kategoriId, string baslik, string kurum, string sehir, string aciklama,
        DateOnly sonBasvuruTarihi, string kaynakBaglantisi, DateOnly bugun)
    {
        var kategori = Dogrulama.Kimlik(kategoriId, "Kategori");
        var ad = Dogrulama.Metin(baslik, "Başlık", 150);
        var kur = Dogrulama.Metin(kurum, "Kurum", 150);
        var seh = Dogrulama.Metin(sehir, "Şehir", 100);
        var ack = Dogrulama.Metin(aciklama, "Açıklama", 5000);
        var url = Dogrulama.KaynakUrl(kaynakBaglantisi);
        if (sonBasvuruTarihi != SonBasvuruTarihi && sonBasvuruTarihi < bugun)
            throw new ArgumentException("Değiştirilen son başvuru tarihi geçmiş olamaz.");
        KategoriId = kategori;
        Baslik = ad;
        Kurum = kur;
        Sehir = seh;
        Aciklama = ack;
        KaynakBaglantisi = url;
        SonBasvuruTarihi = sonBasvuruTarihi;
        NormalizeKurum = Dogrulama.Anahtar(kur);
        NormalizeSehir = Dogrulama.Anahtar(seh);
        AramaMetni = Dogrulama.Anahtar($"{ad} {kur} {seh} {ack}");
        Degisti();
    }
}
