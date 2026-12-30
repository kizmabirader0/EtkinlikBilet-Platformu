using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Managers.Yonetim;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikBilet.Api.Controllers.Yonetim;

[TypeFilter(typeof(YonetimIslemi))]
[ApiController, Authorize(Roles = Roller.Yonetici)]
[Route("api/yonetim/salonlar")]
public sealed class YonetimSalonController(YonetimSalonManager manager) : ControllerBase
{
    [HttpGet]
    public Task<List<Salon>> Listele() => manager.Listele();

    [HttpGet("{id:int}")]
    public Task<SalonDetayi> Detay(int id) => manager.Detay(id);

    [HttpPost]
    public async Task<IActionResult> Olustur(SalonIstegi istek)
    {
        var salon = await manager.Kaydet(null, istek);
        return CreatedAtAction(nameof(Detay), new { id = salon.Id }, salon);
    }

    [HttpPut("{id:int}")]
    public Task<Salon> Duzenle(int id, SalonIstegi istek) => manager.Kaydet(id, istek);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        await manager.Sil(id);
        return NoContent();
    }
}
