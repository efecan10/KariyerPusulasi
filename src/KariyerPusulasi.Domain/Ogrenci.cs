namespace KariyerPusulasi.Domain;

public sealed class Ogrenci : Kayit
{
    private Ogrenci() { }

    public Ogrenci(string ogrenciNo, string adSoyad, string bolum, int sinif,
        string? eposta = null, string? ilgiAlanlari = null, string? tercihSehir = null) =>
        Guncelle(ogrenciNo, adSoyad, bolum, sinif, eposta, ilgiAlanlari, tercihSehir);

    public string OgrenciNo { get; private set; } = string.Empty;
    public string NormalizeOgrenciNo { get; private set; } = string.Empty;
    public string AdSoyad { get; private set; } = string.Empty;
    public string Bolum { get; private set; } = string.Empty;
    public int Sinif { get; private set; }
    public string Eposta { get; private set; } = string.Empty;
    public string IlgiAlanlari { get; private set; } = string.Empty;
    public string TercihSehir { get; private set; } = string.Empty;

    public void Guncelle(string ogrenciNo, string adSoyad, string bolum, int sinif,
        string? eposta, string? ilgiAlanlari, string? tercihSehir)
    {
        var no = Dogrulama.Metin(ogrenciNo, "Öğrenci numarası", 30);
        var ad = Dogrulama.Metin(adSoyad, "Ad soyad", 100);
        var bol = Dogrulama.Metin(bolum, "Bölüm", 100);
        var mail = Dogrulama.Eposta(eposta);
        var ilgi = Dogrulama.Metin(ilgiAlanlari, "İlgi alanları", 1000, false);
        var sehir = Dogrulama.Metin(tercihSehir, "Tercih edilen şehir", 100, false);
        if (sinif is < 1 or > 6) throw new ArgumentException("Sınıf 1–6 arasında olmalıdır.");
        OgrenciNo = no;
        NormalizeOgrenciNo = Dogrulama.Anahtar(no);
        AdSoyad = ad;
        Bolum = bol;
        Sinif = sinif;
        Eposta = mail;
        IlgiAlanlari = ilgi;
        TercihSehir = sehir;
        Degisti();
    }
}
