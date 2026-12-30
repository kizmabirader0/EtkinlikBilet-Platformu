using EtkinlikBilet.Api.Data;
using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBilet.Api.Repositories;

public sealed class SalonRepository(EtkinlikBiletDbContext db)
{
    public Task<List<Salon>> Listele() => db.Salonlar.AsNoTracking().OrderBy(s => s.Ad).ThenBy(s => s.Id).ToListAsync();
    public Task<Salon?> Bul(int id) => db.Salonlar.SingleOrDefaultAsync(s => s.Id == id);
    public Task<Bolum?> BolumBul(int salonId, int id) =>
        db.Set<Bolum>().SingleOrDefaultAsync(b => b.SalonId == salonId && b.Id == id);
    public Task<bool> AdKullaniliyor(int salonId, string ad, int haricId) =>
        db.Set<Bolum>().AnyAsync(b => b.SalonId == salonId && b.Ad == ad && b.Id != haricId);
    public Task<bool> BagliMi(int bolumId) => db.Set<EtkinlikBolumu>().AnyAsync(b => b.BolumId == bolumId);

    public Task<List<Koltuk>> Koltuklar(int bolumId) =>
        db.Set<Koltuk>().Where(k => k.BolumId == bolumId).OrderBy(k => k.Sira).ThenBy(k => k.Numara).ToListAsync();

    public async Task<SalonDetayi?> Detay(int id)
    {
        var salon = await Bul(id);
        if (salon is null) return null;
        var bolumler = await db.Set<Bolum>().Where(b => b.SalonId == id).OrderBy(b => b.Id)
            .Select(b => new BolumBilgisi(b.Id, b.Ad, b.Tur, b.Kapasite,
                db.Set<Koltuk>().Where(k => k.BolumId == b.Id).OrderBy(k => k.Sira).ThenBy(k => k.Numara)
                    .Select(k => new KoltukBilgisi(k.Id, k.Sira, k.Numara)).ToList())).ToListAsync();
        return new SalonDetayi(id, salon.Ad, bolumler);
    }

    public async Task Kaydet(Salon salon)
    {
        if (salon.Id == 0) db.Salonlar.Add(salon);
        await db.SaveChangesAsync();
    }

    public async Task BolumKaydet(Bolum bolum, int[]? siralar)
    {
        if (bolum.Id == 0) db.Add(bolum);
        await db.SaveChangesAsync();
        if (siralar is null) return;

        // Yeniden numaralandırma yalnızca henüz etkinliğe bağlanmamış bölümlerde yapılır.
        await db.Set<Koltuk>().Where(k => k.BolumId == bolum.Id).ExecuteDeleteAsync();
        for (int i = 0; i < siralar.Length; i++)
        {
            for (int no = 1; no <= siralar[i]; no++)
                db.Add(new Koltuk { BolumId = bolum.Id, Sira = i + 1, Numara = no });
        }
        await db.SaveChangesAsync();
    }

    public Task<bool> EtkinlikVar(int salonId) => db.Set<Etkinlik>().AnyAsync(e => e.SalonId == salonId);

    public async Task BolumSil(int id)
    {
        await db.Set<Koltuk>().Where(k => k.BolumId == id).ExecuteDeleteAsync();
        await db.Set<Bolum>().Where(b => b.Id == id).ExecuteDeleteAsync();
    }

    public async Task SalonSil(int id)
    {
        var bolumler = db.Set<Bolum>().Where(b => b.SalonId == id);
        await db.Set<Koltuk>().Where(k => bolumler.Select(b => b.Id).Contains(k.BolumId)).ExecuteDeleteAsync();
        await bolumler.ExecuteDeleteAsync();
        await db.Salonlar.Where(s => s.Id == id).ExecuteDeleteAsync();
    }
}
