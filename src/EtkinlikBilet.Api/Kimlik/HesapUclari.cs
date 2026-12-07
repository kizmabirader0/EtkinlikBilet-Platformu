using System.Security.Claims;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Identity;

namespace EtkinlikBilet.Api.Kimlik;

public sealed record HesapIstegi(string KullaniciAdi, string Parola);

public static class HesapUclari
{
    public static void MapHesap(this WebApplication app)
    {
        var hesap = app.MapGroup("/api/hesap");
        hesap.MapGet("/csrf", (HttpContext ctx, IAntiforgery csrf) =>
            Results.Ok(new { token = csrf.GetAndStoreTokens(ctx).RequestToken }));

        // Tarayıcı oturum çerezini kendiliğinden gönderir. Değişiklik isteklerinde ayrıca CSRF belirteci aranır.
        var yazma = hesap.MapGroup("").AddEndpointFilter(async (ctx, next) =>
        {
            var csrf = ctx.HttpContext.RequestServices.GetRequiredService<IAntiforgery>();
            if (!await csrf.IsRequestValidAsync(ctx.HttpContext))
                return Results.BadRequest(new { hata = "CSRF belirteci geçersiz." });
            return await next(ctx);
        });
        yazma.MapPost("/kayit", async (HesapIstegi istek, UserManager<Kullanici> users) =>
        {
            if (string.IsNullOrWhiteSpace(istek.KullaniciAdi) || istek.KullaniciAdi.Trim().Length > 100 ||
                string.IsNullOrEmpty(istek.Parola) || istek.Parola.Length > 256)
                return Results.BadRequest(new { hata = "Kullanıcı adı veya parola geçersiz." });

            var user = new Kullanici { UserName = istek.KullaniciAdi.Trim(), Rol = Roller.Kullanici };
            var sonuc = await users.CreateAsync(user, istek.Parola);
            if (!sonuc.Succeeded) return Results.BadRequest(sonuc.Errors.Select(e => new { e.Code, e.Description }));
            return Results.Json(new { user.Id, kullaniciAdi = user.UserName }, statusCode: 201);
        });
        yazma.MapPost("/giris", async (HesapIstegi istek, SignInManager<Kullanici> oturum) =>
        {
            if (string.IsNullOrWhiteSpace(istek.KullaniciAdi) || string.IsNullOrEmpty(istek.Parola) ||
                istek.KullaniciAdi.Length > 100 || istek.Parola.Length > 256) return Results.Unauthorized();
            var sonuc = await oturum.PasswordSignInAsync(istek.KullaniciAdi.Trim(), istek.Parola, false, lockoutOnFailure: true);
            return sonuc.Succeeded ? Results.NoContent() : Results.Unauthorized();
        });
        hesap.MapGet("/ben", (ClaimsPrincipal user) =>
            Results.Ok(new { kullaniciAdi = user.Identity!.Name, rol = user.FindFirstValue(ClaimTypes.Role) }))
            .RequireAuthorization();
        yazma.MapPost("/cikis", async (SignInManager<Kullanici> oturum) =>
        {
            await oturum.SignOutAsync();
            return Results.NoContent();
        }).RequireAuthorization();
        app.MapGet("/api/yonetim/durum", () => Results.Ok(new { durum = "Yönetici erişimi doğrulandı." }))
            .RequireAuthorization(p => p.RequireRole(Roller.Yonetici));
    }
}
