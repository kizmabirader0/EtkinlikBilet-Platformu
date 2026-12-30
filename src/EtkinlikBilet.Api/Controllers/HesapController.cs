using System.Security.Claims;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikBilet.Api.Controllers;

public sealed record HesapIstegi(string KullaniciAdi, string Parola);

[ApiController]
[Route("api/hesap")]
public sealed class HesapController(UserManager<Kullanici> users, SignInManager<Kullanici> oturum) : ControllerBase
{
    [HttpGet("csrf")]
    public IActionResult Belirtec([FromServices] IAntiforgery csrf) =>
        Ok(new { token = csrf.GetAndStoreTokens(HttpContext).RequestToken });

    [HttpPost("kayit"), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("kayit")]
    public async Task<IActionResult> Kayit(HesapIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.KullaniciAdi) || istek.KullaniciAdi.Trim().Length > 100 ||
            string.IsNullOrEmpty(istek.Parola) || istek.Parola.Length > 256)
            return BadRequest(new { hata = "Kullanıcı adı veya parola geçersiz." });

        // Rolü sunucu belirler. Yönetici hesabı yalnızca kurulum komutuyla açılır.
        var user = new Kullanici { UserName = istek.KullaniciAdi.Trim(), Rol = Roller.Kullanici };
        var sonuc = await users.CreateAsync(user, istek.Parola);
        if (!sonuc.Succeeded) return BadRequest(sonuc.Errors.Select(e => new { e.Code, e.Description }));
        return StatusCode(201, new { user.Id, kullaniciAdi = user.UserName });
    }

    [HttpPost("giris"), Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("giris")]
    public async Task<IActionResult> Giris(HesapIstegi istek)
    {
        if (string.IsNullOrWhiteSpace(istek.KullaniciAdi) || string.IsNullOrEmpty(istek.Parola) ||
            istek.KullaniciAdi.Length > 100 || istek.Parola.Length > 256) return Unauthorized();

        var user = await users.FindByNameAsync(istek.KullaniciAdi.Trim());
        if (user is null) return Unauthorized();
        var sonuc = await oturum.PasswordSignInAsync(user, istek.Parola, false, lockoutOnFailure: true);
        if (sonuc.IsLockedOut && user.LockoutEnd is { } bitis)
        {
            // Tekrar denemeler kilidi uzatmaz. Arayüz her seferinde gerçek kalan süreyi alır.
            int kalanSaniye = Math.Max(1, (int)Math.Ceiling((bitis - DateTimeOffset.UtcNow).TotalSeconds));
            Response.Headers.RetryAfter = kalanSaniye.ToString();
            return StatusCode(429, new
            {
                hata = $"Hesap geçici olarak kilitlendi. {kalanSaniye / 60} dakika {kalanSaniye % 60} saniye sonra tekrar deneyin.",
                kalanSaniye, kilitBitisi = bitis
            });
        }
        return sonuc.Succeeded ? NoContent() : Unauthorized();
    }

    [Authorize, HttpGet("ben")]
    public IActionResult Ben() =>
        Ok(new { kullaniciAdi = User.Identity!.Name, rol = User.FindFirstValue(ClaimTypes.Role) });

    [Authorize, HttpPost("cikis")]
    public async Task<IActionResult> Cikis()
    {
        await oturum.SignOutAsync();
        return NoContent();
    }
}
