namespace KariyerPusulasi.Domain;

public enum BasvuruDurumu { Hazirlaniyor, Basvuruldu, Gorusme, Kabul, Ret, GeriCekildi }

public sealed class BasvuruTakibi : Kayit
{
    private BasvuruTakibi() { }
    public BasvuruTakibi(Guid ogrenciId, Guid firsatId, DateTime simdiUtc)
    {
        OgrenciId = Dogrulama.Kimlik(ogrenciId, "Öğrenci");
        FirsatId = Dogrulama.Kimlik(firsatId, "Fırsat");
        GuncellenmeZamaniUtc = DateTime.SpecifyKind(simdiUtc, DateTimeKind.Utc);
    }
    public Guid OgrenciId { get; private set; }
    public Guid FirsatId { get; private set; }
    public BasvuruDurumu Durum { get; private set; }
    public DateOnly? BasvuruTarihi { get; private set; }
    public string Notlar { get; private set; } = string.Empty;
    public DateTime GuncellenmeZamaniUtc { get; private set; }

    public void Guncelle(BasvuruDurumu durum, DateOnly? basvuruTarihi, string? notlar, DateOnly bugun, DateTime simdiUtc)
    {
        if (!Enum.IsDefined(durum)) throw new ArgumentException("Geçersiz başvuru durumu.");
        var not = Dogrulama.Metin(notlar, "Başvuru notu", 2000, false);
        if (basvuruTarihi > bugun) throw new ArgumentException("Başvuru tarihi gelecekte olamaz.");
        if (durum is BasvuruDurumu.Basvuruldu or BasvuruDurumu.Gorusme or BasvuruDurumu.Kabul or BasvuruDurumu.Ret && basvuruTarihi is null)
            throw new ArgumentException("Bu durum için başvuru tarihi gereklidir.");
        var gecerli = durum == Durum || Durum switch
        {
            BasvuruDurumu.Hazirlaniyor => durum is BasvuruDurumu.Basvuruldu or BasvuruDurumu.GeriCekildi,
            BasvuruDurumu.Basvuruldu => durum is BasvuruDurumu.Gorusme or BasvuruDurumu.Kabul or BasvuruDurumu.Ret or BasvuruDurumu.GeriCekildi,
            BasvuruDurumu.Gorusme => durum is BasvuruDurumu.Kabul or BasvuruDurumu.Ret or BasvuruDurumu.GeriCekildi,
            _ => false
        };
        if (!gecerli) throw new ArgumentException("Bu durum geçişi desteklenmiyor. Tamamlanmış başvuruların yalnızca not ve tarihi düzenlenebilir.");
        Durum = durum;
        BasvuruTarihi = basvuruTarihi;
        Notlar = not;
        GuncellenmeZamaniUtc = DateTime.SpecifyKind(simdiUtc, DateTimeKind.Utc);
        Degisti();
    }
}
