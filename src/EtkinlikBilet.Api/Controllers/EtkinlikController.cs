using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Managers;
using Microsoft.AspNetCore.Mvc;

namespace EtkinlikBilet.Api.Controllers;

[ApiController, Route("api/etkinlikler")]
public sealed class EtkinlikController(EtkinlikManager manager) : ControllerBase
{
    [HttpGet]
    public Task<List<EtkinlikOzeti>> Listele() => manager.Listele();

    [HttpGet("{id:int}")]
    public Task<EtkinlikDetayi> Detay(int id) => manager.Detay(id);

    [HttpGet("{id:int}/bolumler/{bolumId:int}/koltuklar")]
    public Task<List<KoltukBilgisi>> Koltuklar(int id, int bolumId) => manager.Koltuklar(id, bolumId);
}
