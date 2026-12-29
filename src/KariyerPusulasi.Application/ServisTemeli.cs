using KariyerPusulasi.Domain;

namespace KariyerPusulasi.Application;

public abstract class ServisTemeli(IKariyerOturumuFabrikasi fabrika)
{
    protected IKariyerOturumuFabrikasi Fabrika { get; } = fabrika;
    protected static async Task<T> BulAsync<T>(IKariyerOturumu oturum, Guid id, CancellationToken ct) where T : Kayit =>
        await oturum.BulAsync<T>(Dogrulama.Kimlik(id, "Kayıt"), ct) ?? throw new KayitBulunamadiException();
    protected static void SurumKontrol(Kayit kayit, Guid surum)
    {
        if (surum != kayit.Surum) throw new EszamanlilikException();
    }
}
