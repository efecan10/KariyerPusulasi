using System.Linq.Expressions;
using KariyerPusulasi.Application;
using KariyerPusulasi.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace KariyerPusulasi.Infrastructure;

public sealed class SqliteKariyerOturumuFabrikasi(DbContextOptions<KariyerDbContext> options) : IKariyerOturumuFabrikasi
{
    public IKariyerOturumu Ac() => new SqliteKariyerOturumu(new KariyerDbContext(options));
}

internal sealed class SqliteKariyerOturumu(KariyerDbContext db) : IKariyerOturumu
{
    public async Task<T?> BulAsync<T>(Guid id, CancellationToken ct = default) where T : Kayit =>
        await db.Set<T>().FindAsync([id], ct);
    public Task<T?> IlkAsync<T>(Expression<Func<T, bool>> kosul, CancellationToken ct = default) where T : Kayit =>
        db.Set<T>().FirstOrDefaultAsync(kosul, ct);
    public async Task<IReadOnlyList<T>> ListeleAsync<T>(CancellationToken ct = default) where T : Kayit =>
        await db.Set<T>().AsNoTracking().ToListAsync(ct);
    public void Ekle<T>(T kayit) where T : Kayit => db.Set<T>().Add(kayit);
    public void Sil<T>(T kayit) where T : Kayit => db.Set<T>().Remove(kayit);
    public ValueTask DisposeAsync() => db.DisposeAsync();

    public async Task KaydetAsync(CancellationToken ct = default)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateConcurrencyException) { throw new EszamanlilikException(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 or 1555 })
        { throw new TekrarKayitException(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 787 or 1811 })
        { throw new BagliKayitException(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 275 or 1299 })
        { throw new ArgumentException("Kayıt veritabanı doğrulama kurallarını karşılamıyor."); }
        catch (DbUpdateException) { throw new VeriErisimException(); }
        catch (SqliteException) { throw new VeriErisimException(); }
    }

    private IQueryable<FirsatSatiri> Satirlar(IQueryable<Firsat> sorgu, Guid? ogrenciId) =>
        from firsat in sorgu
        join kategori in db.Kategoriler.AsNoTracking() on firsat.KategoriId equals kategori.Id
        select new FirsatSatiri(firsat.Id, firsat.Surum, firsat.KategoriId, kategori.Ad, firsat.Baslik,
            firsat.Kurum, firsat.Sehir, firsat.Aciklama, firsat.SonBasvuruTarihi, firsat.KaynakBaglantisi,
            ogrenciId != null && db.Favoriler.Any(x => x.OgrenciId == ogrenciId && x.FirsatId == firsat.Id),
            ogrenciId != null && db.Basvurular.Any(x => x.OgrenciId == ogrenciId && x.FirsatId == firsat.Id));

    public async Task<Sayfa<FirsatSatiri>> FirsatAraAsync(FirsatFiltresi filtre, DateOnly bugun, CancellationToken ct = default)
    {
        var sorgu = db.Firsatlar.AsNoTracking();
        var metin = Dogrulama.Anahtar(filtre.Metin ?? string.Empty);
        var kurum = Dogrulama.Anahtar(filtre.Kurum ?? string.Empty);
        var sehir = Dogrulama.Anahtar(filtre.Sehir ?? string.Empty);
        if (metin.Length > 0) sorgu = sorgu.Where(x => x.AramaMetni.Contains(metin));
        if (kurum.Length > 0) sorgu = sorgu.Where(x => x.NormalizeKurum.Contains(kurum));
        if (sehir.Length > 0) sorgu = sorgu.Where(x => x.NormalizeSehir.Contains(sehir));
        if (filtre.KategoriId is { } kategori) sorgu = sorgu.Where(x => x.KategoriId == kategori);
        if (filtre.Gorunum == FirsatGorunumu.Aktif) sorgu = sorgu.Where(x => x.SonBasvuruTarihi >= bugun);
        if (filtre.Gorunum == FirsatGorunumu.SuresiGecmis) sorgu = sorgu.Where(x => x.SonBasvuruTarihi < bugun);
        if (filtre.EnErken is { } enErken) sorgu = sorgu.Where(x => x.SonBasvuruTarihi >= enErken);
        if (filtre.EnGec is { } enGec) sorgu = sorgu.Where(x => x.SonBasvuruTarihi <= enGec);
        if (filtre.SadeceFavoriler) sorgu = sorgu.Where(x => db.Favoriler.Any(f => f.FirsatId == x.Id && f.OgrenciId == filtre.OgrenciId));
        var toplam = await sorgu.CountAsync(ct);
        var sirali = sorgu.OrderBy(x => x.SonBasvuruTarihi).ThenBy(x => x.Baslik).ThenBy(x => x.Id)
            .Skip((filtre.SayfaNo - 1) * filtre.SayfaBoyutu).Take(filtre.SayfaBoyutu);
        var liste = await Satirlar(sirali, filtre.OgrenciId).ToListAsync(ct);
        return new Sayfa<FirsatSatiri>(liste, toplam, filtre.SayfaNo, filtre.SayfaBoyutu);
    }

    public async Task<IReadOnlyList<FavoriSatiri>> FavorilerAsync(Guid ogrenciId, CancellationToken ct = default) =>
        await (from favori in db.Favoriler.AsNoTracking()
               join firsat in db.Firsatlar.AsNoTracking() on favori.FirsatId equals firsat.Id
               where favori.OgrenciId == ogrenciId
               orderby favori.EklenmeZamaniUtc descending, favori.Id
               select new FavoriSatiri(favori.Id, favori.Surum, firsat.Id, firsat.Baslik, firsat.Kurum, firsat.Sehir,
                   firsat.SonBasvuruTarihi, favori.EklenmeZamaniUtc)).ToListAsync(ct);

    public async Task<IReadOnlyList<BasvuruSatiri>> BasvurularAsync(Guid ogrenciId, CancellationToken ct = default) =>
        await (from basvuru in db.Basvurular.AsNoTracking()
               join firsat in db.Firsatlar.AsNoTracking() on basvuru.FirsatId equals firsat.Id
               where basvuru.OgrenciId == ogrenciId
               orderby basvuru.GuncellenmeZamaniUtc descending, basvuru.Id
               select new BasvuruSatiri(basvuru.Id, basvuru.Surum, firsat.Id, firsat.Baslik, firsat.Kurum,
                   basvuru.Durum, basvuru.BasvuruTarihi, basvuru.Notlar, basvuru.GuncellenmeZamaniUtc)).ToListAsync(ct);

    public async Task<IReadOnlyList<FirsatSatiri>> OneriAdaylariAsync(Guid ogrenciId, DateOnly bugun, CancellationToken ct = default)
    {
        var sorgu = db.Firsatlar.AsNoTracking().Where(x => x.SonBasvuruTarihi >= bugun &&
            !db.Basvurular.Any(b => b.OgrenciId == ogrenciId && b.FirsatId == x.Id))
            .OrderBy(x => x.SonBasvuruTarihi).ThenBy(x => x.Id).Take(1000);
        return await Satirlar(sorgu, ogrenciId).ToListAsync(ct);
    }
}
