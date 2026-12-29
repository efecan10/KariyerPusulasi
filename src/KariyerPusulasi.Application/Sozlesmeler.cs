using System.Linq.Expressions;
using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public interface IKariyerOturumuFabrikasi { IKariyerOturumu Ac(); }

public interface IKariyerOturumu : IAsyncDisposable
{
    Task<T?> BulAsync<T>(Guid id, CancellationToken ct = default) where T : Kayit;
    Task<T?> IlkAsync<T>(Expression<Func<T, bool>> kosul, CancellationToken ct = default) where T : Kayit;
    Task<IReadOnlyList<T>> ListeleAsync<T>(CancellationToken ct = default) where T : Kayit;
    void Ekle<T>(T kayit) where T : Kayit;
    void Sil<T>(T kayit) where T : Kayit;
    Task KaydetAsync(CancellationToken ct = default);
    Task<Sayfa<FirsatSatiri>> FirsatAraAsync(FirsatFiltresi filtre, DateOnly bugun, CancellationToken ct = default);
    Task<IReadOnlyList<FavoriSatiri>> FavorilerAsync(Guid ogrenciId, CancellationToken ct = default);
    Task<IReadOnlyList<BasvuruSatiri>> BasvurularAsync(Guid ogrenciId, CancellationToken ct = default);
    Task<IReadOnlyList<FirsatSatiri>> OneriAdaylariAsync(Guid ogrenciId, DateOnly bugun, CancellationToken ct = default);
}

public sealed class TekrarKayitException(string mesaj = "Aynı bilgilerle bir kayıt zaten mevcut.") : Exception(mesaj);
public sealed class KayitBulunamadiException() : Exception("Kayıt bulunamadı. Listeyi yenileyin.");
public sealed class BagliKayitException() : Exception("İlişkili kayıt bulunamadı veya bu kayda bağlı kayıtlar var. Önce bağlantılı favori/başvuru/fırsat kayıtlarını kontrol edin.");
public sealed class EszamanlilikException() : Exception("Kayıt başka bir işlemde değişti veya silindi. Listeyi yenileyip tekrar deneyin.");
public sealed class VeriErisimException() : Exception("Veritabanına erişilemedi. Dosya iznini, disk alanını ve başka bir işlemde kullanım durumunu kontrol edin.");

public sealed record OgrenciGirdisi(string OgrenciNo, string AdSoyad, string Bolum, int Sinif,
    string Eposta = "", string IlgiAlanlari = "", string TercihSehir = "");
public sealed record FirsatGirdisi(Guid KategoriId, string Baslik, string Kurum, string Sehir,
    string Aciklama, DateOnly SonBasvuruTarihi, string KaynakBaglantisi);

public enum FirsatGorunumu { Tum, Aktif, SuresiGecmis }
public sealed record FirsatFiltresi(string Metin = "", Guid? KategoriId = null, string Kurum = "", string Sehir = "",
    FirsatGorunumu Gorunum = FirsatGorunumu.Aktif, DateOnly? EnErken = null, DateOnly? EnGec = null,
    Guid? OgrenciId = null, bool SadeceFavoriler = false, int SayfaNo = 1, int SayfaBoyutu = 50);
public sealed record Sayfa<T>(IReadOnlyList<T> Kayitlar, int Toplam, int SayfaNo, int SayfaBoyutu);
public sealed record FirsatSatiri(Guid Id, Guid Surum, Guid KategoriId, string Kategori, string Baslik,
    string Kurum, string Sehir, string Aciklama, DateOnly SonBasvuruTarihi, string KaynakBaglantisi,
    bool FavoriMi, bool BasvuruVarMi);
public sealed record FavoriSatiri(Guid Id, Guid Surum, Guid FirsatId, string Baslik, string Kurum, string Sehir,
    DateOnly SonBasvuruTarihi, DateTime EklenmeZamaniUtc);
public sealed record BasvuruSatiri(Guid Id, Guid Surum, Guid FirsatId, string Baslik, string Kurum,
    BasvuruDurumu Durum, DateOnly? BasvuruTarihi, string Notlar, DateTime GuncellenmeZamaniUtc);

public sealed record OneriSonucu(FirsatSatiri Firsat, float Puan, string Gerekce, string Yontem);
public interface IOneriMotoru
{
    IReadOnlyList<OneriSonucu> Sirala(Ogrenci ogrenci, IReadOnlyList<FirsatSatiri> adaylar, int adet);
}
