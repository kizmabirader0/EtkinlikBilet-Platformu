using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Managers.Yonetim;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikBilet.Api.Controllers.Yonetim;

[TypeFilter(typeof(YonetimIslemi))]
[ApiController, Authorize(Roles = Roller.Yonetici)]
[Route("api/yonetim/salonlar/{salonId:int}/bolumler")]
public sealed class YonetimBolumController(YonetimBolumManager manager) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Olustur(int salonId, BolumIstegi istek) =>
        StatusCode(201, await manager.Kaydet(salonId, null, istek));

    [HttpPut("{id:int}")]
    public Task<Bolum> Duzenle(int salonId, int id, BolumIstegi istek) => manager.Kaydet(salonId, id, istek);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int salonId, int id)
    {
        await manager.Sil(salonId, id);
        return NoContent();
    }
}
