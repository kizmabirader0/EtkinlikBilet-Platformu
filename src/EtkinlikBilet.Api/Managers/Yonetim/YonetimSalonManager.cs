using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Models;
using EtkinlikBilet.Api.Repositories;

namespace EtkinlikBilet.Api.Managers.Yonetim;

public sealed class YonetimSalonManager(SalonRepository salonlar)
{
    public Task<List<Salon>> Listele() => salonlar.Listele();
    public async Task<SalonDetayi> Detay(int id) =>
        await salonlar.Detay(id) ?? throw new KuralHatasi("Salon bulunamadı.", 404);

    public async Task<Salon> Kaydet(int? id, SalonIstegi istek)
    {
        var salon = id.HasValue ? await salonlar.Bul(id.Value)
            ?? throw new KuralHatasi("Salon bulunamadı.", 404) : new Salon();
        salon.Ad = istek.Ad.Trim();
        await salonlar.Kaydet(salon);
        return salon;
    }

    public async Task Sil(int id)
    {
        if (await salonlar.Bul(id) is null) throw new KuralHatasi("Salon bulunamadı.", 404);
        if (await salonlar.EtkinlikVar(id)) throw new KuralHatasi("Etkinliği bulunan salon silinemez.", 409);
        await salonlar.SalonSil(id);
    }
}
