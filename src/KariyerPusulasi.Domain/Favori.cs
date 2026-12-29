namespace KariyerPusulasi.Domain;

public sealed class Favori : Kayit
{
    private Favori() { }
    public Favori(Guid ogrenciId, Guid firsatId, DateTime eklenmeZamaniUtc)
    {
        OgrenciId = Dogrulama.Kimlik(ogrenciId, "Öğrenci");
        FirsatId = Dogrulama.Kimlik(firsatId, "Fırsat");
        EklenmeZamaniUtc = DateTime.SpecifyKind(eklenmeZamaniUtc, DateTimeKind.Utc);
    }
    public Guid OgrenciId { get; private set; }
    public Guid FirsatId { get; private set; }
    public DateTime EklenmeZamaniUtc { get; private set; }
}
