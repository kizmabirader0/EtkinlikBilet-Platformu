using System.Security.Claims;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EtkinlikBilet.Api.Kimlik;

public sealed class OturumYetkileri(UserManager<Kullanici> users, IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<Kullanici>(users, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Kullanici user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(identity.RoleClaimType, user.Rol));
        return identity;
    }
}
