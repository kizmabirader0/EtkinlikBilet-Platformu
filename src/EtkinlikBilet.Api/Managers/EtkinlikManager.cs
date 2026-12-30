using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Models;
using EtkinlikBilet.Api.Repositories;

namespace EtkinlikBilet.Api.Managers;

public sealed class EtkinlikManager(EtkinlikRepository etkinlikler)
{
    public Task<List<EtkinlikOzeti>> Listele() => etkinlikler.Listele(sadeceAcik: true);

    public async Task<EtkinlikDetayi> Detay(int id) =>
        await etkinlikler.Detay(id, sadeceAcik: true) ?? throw new KuralHatasi("Etkinlik bulunamadı.", 404);

    public async Task<List<KoltukBilgisi>> Koltuklar(int id, int bolumId)
    {
        var detay = await Detay(id);
        var bolum = detay.Bolumler.SingleOrDefault(b => b.BolumId == bolumId)
            ?? throw new KuralHatasi("Etkinlik bölümü bulunamadı.", 404);
        if (bolum.Tur == BolumTuru.Ayakta)
            throw new KuralHatasi("Ayakta bölümde koltuk seçimi yoktur.");
        return await etkinlikler.Plan(bolum.Id);
    }
}
