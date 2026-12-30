using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Managers.Yonetim;
using EtkinlikBilet.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikBilet.Api.Controllers.Yonetim;

[TypeFilter(typeof(YonetimIslemi))]
[ApiController, Authorize(Roles = Roller.Yonetici)]
[Route("api/yonetim/etkinlikler")]
public sealed class YonetimEtkinlikController(YonetimEtkinlikManager manager) : ControllerBase
{
    [HttpGet]
    public Task<List<EtkinlikOzeti>> Listele() => manager.Listele();

    [HttpGet("{id:int}")]
    public Task<EtkinlikDetayi> Detay(int id) => manager.Detay(id);

    [HttpPost]
    public async Task<IActionResult> Olustur(EtkinlikIstegi istek)
    {
        var etkinlik = await manager.Kaydet(null, istek);
        return CreatedAtAction(nameof(Detay), new { id = etkinlik.Id }, etkinlik);
    }

    [HttpPut("{id:int}")]
    public Task<Etkinlik> Duzenle(int id, EtkinlikIstegi istek) => manager.Kaydet(id, istek);

    [HttpPut("{id:int}/bolumler/{bolumId:int}")]
    public async Task<IActionResult> Fiyatlandir(int id, int bolumId, FiyatIstegi istek)
    {
        await manager.Fiyatlandir(id, bolumId, istek);
        return NoContent();
    }

    [HttpDelete("{id:int}/bolumler/{bolumId:int}")]
    public async Task<IActionResult> BolumKaldir(int id, int bolumId)
    {
        await manager.BolumKaldir(id, bolumId);
        return NoContent();
    }

    [HttpPut("{id:int}/durum")]
    public async Task<IActionResult> DurumDegistir(int id, DurumIstegi istek)
    {
        await manager.DurumDegistir(id, istek.Durum!.Value);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id)
    {
        await manager.Sil(id);
        return NoContent();
    }
}
