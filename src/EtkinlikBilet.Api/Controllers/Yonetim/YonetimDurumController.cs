using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikBilet.Api.Controllers.Yonetim;

[TypeFilter(typeof(YonetimIslemi))]
[ApiController, Authorize(Roles = Roller.Yonetici)]
[Route("api/yonetim/durum")]
public sealed class YonetimDurumController : ControllerBase
{
    [HttpGet]
    public IActionResult Durum() => Ok(new { durum = "Yönetici erişimi doğrulandı." });
}

