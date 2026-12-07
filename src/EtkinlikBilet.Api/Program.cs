using EtkinlikBilet.Api.Data;
using EtkinlikBilet.Api.Kimlik;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("EtkinlikBilet")
    ?? throw new InvalidOperationException("EtkinlikBilet bağlantı ayarı bulunamadı.");
builder.Services.AddDbContext<EtkinlikBiletDbContext>(o => o.UseSqlServer(connectionString));
builder.Services.AddIdentityCore<Kullanici>(o =>
{
    o.Password.RequiredLength = 10;
    o.Lockout.MaxFailedAccessAttempts = 5;
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
}).AddUserStore<KullaniciStore>().AddSignInManager().AddClaimsPrincipalFactory<OturumYetkileri>();
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "__Host-EtkinlikBilet";
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAntiforgery(o =>
{
    o.HeaderName = "X-CSRF-TOKEN";
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});
builder.Services.AddAuthorization();
var app = builder.Build();

if (args.Contains("--yonetici-olustur"))
{
    Environment.ExitCode = await YoneticiKurulumu.CalistirAsync(app.Services);
    return;
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/api/durum", () => new { durum = "hazır" });
app.MapHesap();
app.Run();

