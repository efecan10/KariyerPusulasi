namespace KariyerPusulasi.Domain;

public sealed class OgrenciHesabi : Kayit
{
    private OgrenciHesabi() { }
    public OgrenciHesabi(Guid ogrenciId, string parolaOzeti)
    {
        OgrenciId = Dogrulama.Kimlik(ogrenciId, "Öğrenci");
        ParolaDegistir(parolaOzeti);
    }
    public Guid OgrenciId { get; private set; }
    public string ParolaOzeti { get; private set; } = string.Empty;
    public int HataliGirisSayisi { get; private set; }
    public DateTime? KilitBitisUtc { get; private set; }
    public void ParolaDegistir(string ozet)
    {
        ParolaOzeti = Dogrulama.Metin(ozet, "Parola özeti", 1000);
        BasariliGiris();
    }
    public bool KilitliMi(DateTime simdiUtc) => KilitBitisUtc > simdiUtc;
    public void HataliGiris(DateTime simdiUtc)
    {
        if (KilitBitisUtc is { } kilit && kilit <= simdiUtc)
        {
            HataliGirisSayisi = 0;
            KilitBitisUtc = null;
        }
        HataliGirisSayisi++;
        if (HataliGirisSayisi >= 5) KilitBitisUtc = simdiUtc.AddMinutes(15);
        Degisti();
    }
    public void BasariliGiris()
    {
        HataliGirisSayisi = 0;
        KilitBitisUtc = null;
        Degisti();
    }
}
