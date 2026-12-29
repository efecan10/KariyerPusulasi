namespace KariyerPusulasi.Domain;

public abstract class Kayit
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid Surum { get; private set; } = Guid.NewGuid();
    protected void Degisti() => Surum = Guid.NewGuid();
}
