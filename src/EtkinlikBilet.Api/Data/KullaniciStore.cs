using System.Globalization;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBilet.Api.Data;

// Identity parola özetleme ve doğrulamayı üstlenir. Store yalnızca Identity verisini EF Core'a taşır.
public sealed class KullaniciStore(EtkinlikBiletDbContext db) :
    IUserPasswordStore<Kullanici>, IUserSecurityStampStore<Kullanici>, IUserLockoutStore<Kullanici>
{
    public Task<Kullanici?> FindByNameAsync(string normalizedName, CancellationToken ct) =>
        db.Kullanicilar.SingleOrDefaultAsync(x => x.NormalizedUserName == normalizedName, ct);
    public Task<Kullanici?> FindByIdAsync(string id, CancellationToken ct) =>
        int.TryParse(id, out int key) ? db.Kullanicilar.SingleOrDefaultAsync(x => x.Id == key, ct) : Task.FromResult<Kullanici?>(null);

    public async Task<IdentityResult> CreateAsync(Kullanici user, CancellationToken ct)
    {
        db.Kullanicilar.Add(user);
        return await SaveAsync(ct);
    }
    public async Task<IdentityResult> UpdateAsync(Kullanici user, CancellationToken ct)
    {
        db.Kullanicilar.Attach(user);
        user.ConcurrencyStamp = Guid.NewGuid().ToString();
        db.Kullanicilar.Update(user);
        return await SaveAsync(ct);
    }
    public async Task<IdentityResult> DeleteAsync(Kullanici user, CancellationToken ct)
    {
        db.Kullanicilar.Remove(user);
        return await SaveAsync(ct);
    }
    private async Task<IdentityResult> SaveAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return IdentityResult.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return IdentityResult.Failed(new IdentityErrorDescriber().ConcurrencyFailure());
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return IdentityResult.Failed(new IdentityError { Code = "DuplicateUserName", Description = "Kullanıcı adı kullanımda." });
        }
    }
    public Task<string> GetUserIdAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.Id.ToString(CultureInfo.InvariantCulture));
    public Task<string?> GetUserNameAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.UserName);
    public Task SetUserNameAsync(Kullanici u, string? name, CancellationToken ct) { u.UserName = name; return Task.CompletedTask; }
    public Task<string?> GetNormalizedUserNameAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.NormalizedUserName);
    public Task SetNormalizedUserNameAsync(Kullanici u, string? name, CancellationToken ct) { u.NormalizedUserName = name; return Task.CompletedTask; }
    public Task<string?> GetPasswordHashAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.PasswordHash);
    public Task SetPasswordHashAsync(Kullanici u, string? hash, CancellationToken ct) { u.PasswordHash = hash; return Task.CompletedTask; }
    public Task<bool> HasPasswordAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.PasswordHash != null);
    public Task<string?> GetSecurityStampAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.SecurityStamp);
    public Task SetSecurityStampAsync(Kullanici u, string stamp, CancellationToken ct) { u.SecurityStamp = stamp; return Task.CompletedTask; }
    public Task<DateTimeOffset?> GetLockoutEndDateAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.LockoutEnd);
    public Task SetLockoutEndDateAsync(Kullanici u, DateTimeOffset? end, CancellationToken ct) { u.LockoutEnd = end; return Task.CompletedTask; }
    public Task<int> IncrementAccessFailedCountAsync(Kullanici u, CancellationToken ct) => Task.FromResult(++u.AccessFailedCount);
    public Task ResetAccessFailedCountAsync(Kullanici u, CancellationToken ct) { u.AccessFailedCount = 0; return Task.CompletedTask; }
    public Task<int> GetAccessFailedCountAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.AccessFailedCount);
    public Task<bool> GetLockoutEnabledAsync(Kullanici u, CancellationToken ct) => Task.FromResult(u.LockoutEnabled);
    public Task SetLockoutEnabledAsync(Kullanici u, bool enabled, CancellationToken ct) { u.LockoutEnabled = enabled; return Task.CompletedTask; }
    public void Dispose() { } // DbContext yaşam döngüsünü DI kapsayıcısı yönetir.
}
