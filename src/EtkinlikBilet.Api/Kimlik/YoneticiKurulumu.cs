using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace EtkinlikBilet.Api.Kimlik;

public static class YoneticiKurulumu
{
    public static async Task<int> CalistirAsync(IServiceProvider services)
    {
        var ad = Environment.GetEnvironmentVariable("ETKINLIKBILET_ADMIN_ADI")?.Trim();
        var parola = Environment.GetEnvironmentVariable("ETKINLIKBILET_ADMIN_PAROLA");
        if (string.IsNullOrWhiteSpace(ad) || ad.Length > 100 || string.IsNullOrEmpty(parola) || parola.Length > 256)
        {
            Console.Error.WriteLine("Yönetici adı ve parolasını ortam değişkenleriyle belirtin.");
            return 1;
        }
        using var scope = services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<Kullanici>>();
        // Mevcut bir normal hesabı adı eşleşti diye otomatik yükseltmeyiz.
        var result = await users.CreateAsync(new Kullanici { UserName = ad, Rol = Roller.Yonetici }, parola);
        if (!result.Succeeded) Console.Error.WriteLine(string.Join(", ", result.Errors.Select(e => e.Code)));
        else Console.WriteLine("Yönetici hesabı oluşturuldu.");
        return result.Succeeded ? 0 : 1;
    }
}
