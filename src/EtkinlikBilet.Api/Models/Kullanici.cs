using Microsoft.AspNetCore.Identity;

namespace EtkinlikBilet.Api.Models;

public sealed class Kullanici : IdentityUser<int>
{
    public string Rol { get; set; } = Roller.Kullanici;
    public bool OgrenciOnayli { get; set; }
}

public static class Roller
{
    public const string Kullanici = "Kullanici";
    public const string Yonetici = "Yonetici";
}
