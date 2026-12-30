using Microsoft.AspNetCore.Identity;

namespace EtkinlikBilet.Api.Kimlik;

public sealed class KullaniciAdiNormalizasyonu : ILookupNormalizer
{
    // İlk haftadaki ASCII hesapların anahtarları korunur. "çelik" ve "ÇELİK" aynı hesaptır.
    private readonly UpperInvariantLookupNormalizer varsayilan = new();
    public string? NormalizeName(string? name) =>
        varsayilan.NormalizeName(name?.Normalize().Replace('İ', 'I').Replace('ı', 'I'));

    public string? NormalizeEmail(string? email) => varsayilan.NormalizeEmail(email);
}
