using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using EtkinlikBilet.Api.Managers;
using EtkinlikBilet.Api.Managers.Yonetim;
using EtkinlikBilet.Api.Repositories;
using EtkinlikBilet.Api.Controllers.Yonetim;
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
    o.Password.RequiredLength = 8;
    o.User.AllowedUserNameCharacters += "çÇğĞıİöÖşŞüÜ";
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
builder.Services.AddRateLimiter(options =>
{
    // Giriş ve kayıt ayrı kotalar kullanır. Hesap kilidi ayrıca Identity tarafından uygulanır.
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (ctx, ct) =>
    {
        var cevap = ctx.HttpContext.Response;
        if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var kalan))
            cevap.Headers.RetryAfter = Math.Ceiling(kalan.TotalSeconds).ToString();
        await cevap.WriteAsJsonAsync(new { hata = "Çok fazla istek. Lütfen daha sonra tekrar deneyin." }, ct);
    };
    foreach (var (ad, limit) in new[] { ("giris", 15), ("kayit", 10) })
        options.AddPolicy(ad, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.MapToIPv6().ToString() ?? "bilinmeyen",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = limit, Window = TimeSpan.FromMinutes(1) }));
});
builder.Services.AddSingleton<ILookupNormalizer, KullaniciAdiNormalizasyonu>();
builder.Services.AddScoped<SalonRepository>();
builder.Services.AddScoped<EtkinlikRepository>();
builder.Services.AddScoped<YonetimSalonManager>();
builder.Services.AddScoped<YonetimBolumManager>();
builder.Services.AddScoped<YonetimEtkinlikManager>();
builder.Services.AddScoped<EtkinlikManager>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<ApiHatalari>();
    // Çerezle oturum açıldığından tüm veri değiştiren işlemler CSRF denetiminden geçer.
    options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
}).AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
    new System.Text.Json.Serialization.JsonStringEnumConverter(allowIntegerValues: false)));
var app = builder.Build();

if (args.Contains("--yonetici-olustur"))
{
    Environment.ExitCode = await YoneticiKurulumu.CalistirAsync(app.Services);
    return;
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/api/durum", () => new { durum = "hazır" });
app.MapControllers();
app.Run();



