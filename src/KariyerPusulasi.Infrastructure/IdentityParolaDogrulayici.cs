using KariyerPusulasi.Application;
using Microsoft.AspNetCore.Identity;

namespace KariyerPusulasi.Infrastructure;

public sealed class IdentityParolaDogrulayici : IParolaDogrulayici
{
    private readonly PasswordHasher<object> _hasher = new();
    private readonly object _kullanici = new();
    public string Ozetle(string parola) => _hasher.HashPassword(_kullanici, parola);
    public ParolaSonucu Dogrula(string ozet, string parola) => _hasher.VerifyHashedPassword(_kullanici, ozet, parola) switch
    {
        PasswordVerificationResult.Success => ParolaSonucu.Dogru,
        PasswordVerificationResult.SuccessRehashNeeded => ParolaSonucu.OzetYenilensin,
        _ => ParolaSonucu.Hatali
    };
}
