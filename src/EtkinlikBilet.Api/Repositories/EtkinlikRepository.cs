using EtkinlikBilet.Api.Data;
using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBilet.Api.Repositories;

public sealed class EtkinlikRepository(EtkinlikBiletDbContext db)
{
    public Task<Etkinlik?> Bul(int id) => db.Set<Etkinlik>().SingleOrDefaultAsync(e => e.Id == id);
    public Task<EtkinlikBolumu?> KategoriBul(int etkinlikId, int bolumId) =>
        db.Set<EtkinlikBolumu>().SingleOrDefaultAsync(b => b.EtkinlikId == etkinlikId && b.BolumId == bolumId);
    public Task<bool> BolumVar(int id) => db.Set<EtkinlikBolumu>().AnyAsync(b => b.EtkinlikId == id);
    public Task<bool> RezervasyonVar(int id) => db.Set<Rezervasyon>().AnyAsync(r => r.EtkinlikId == id);

    private IQueryable<EtkinlikOzeti> Ozetler(bool sadeceAcik, int? id = null)
    {
        var etkinlikler = db.Set<Etkinlik>().AsQueryable();
        if (id.HasValue) etkinlikler = etkinlikler.Where(e => e.Id == id.Value);
        if (sadeceAcik)
        {
            var simdi = DateTimeOffset.UtcNow;
            etkinlikler = etkinlikler.Where(e => e.Durum == SatisDurumu.Acik && e.Baslangic > simdi);
        }
        return from e in etkinlikler
               join s in db.Salonlar on e.SalonId equals s.Id
               orderby e.Baslangic, e.Id
               select new EtkinlikOzeti(e.Id, e.Ad, s.Id, s.Ad, e.Baslangic, e.Bitis, e.Durum);
    }

    public Task<List<EtkinlikOzeti>> Listele(bool sadeceAcik) => Ozetler(sadeceAcik).ToListAsync();

    public async Task<EtkinlikDetayi?> Detay(int id, bool sadeceAcik)
    {
        var etkinlik = await Ozetler(sadeceAcik, id).SingleOrDefaultAsync();
        if (etkinlik is null) return null;
        var bolumler = await (from eb in db.Set<EtkinlikBolumu>()
                              join b in db.Set<Bolum>() on eb.BolumId equals b.Id
                              where eb.EtkinlikId == id
                              orderby b.Id
                              select new Kategori(eb.Id, b.Id, b.Ad, b.Tur, eb.SatisKapasitesi, eb.TabanFiyat))
                              .ToListAsync();
        return new EtkinlikDetayi(etkinlik, bolumler);
    }

    public Task<List<KoltukBilgisi>> Plan(int kategoriId) =>
        (from ek in db.Set<EtkinlikKoltugu>()
         join k in db.Set<Koltuk>() on ek.KoltukId equals k.Id
         where ek.EtkinlikBolumuId == kategoriId
         orderby k.Sira, k.Numara
         select new KoltukBilgisi(k.Id, k.Sira, k.Numara)).ToListAsync();

    public async Task Kaydet(Etkinlik etkinlik)
    {
        if (etkinlik.Id == 0) db.Add(etkinlik);
        await db.SaveChangesAsync();
    }

    public async Task KategoriKaydet(EtkinlikBolumu kategori, HashSet<int> secilen)
    {
        if (kategori.Id == 0) db.Add(kategori);
        await db.SaveChangesAsync();
        // Fiyat güncellenirken değişmeyen koltukların etkinlikteki kimlikleri korunur.
        var mevcut = await db.Set<EtkinlikKoltugu>().Where(k => k.EtkinlikBolumuId == kategori.Id).ToListAsync();
        foreach (var koltuk in mevcut)
        {
            if (!secilen.Remove(koltuk.KoltukId)) db.Remove(koltuk);
        }
        foreach (var id in secilen)
            db.Add(new EtkinlikKoltugu { EtkinlikBolumuId = kategori.Id, BolumId = kategori.BolumId, KoltukId = id });
        await db.SaveChangesAsync();
    }

    public async Task KategoriKaldir(EtkinlikBolumu kategori)
    {
        await db.Set<EtkinlikKoltugu>().Where(k => k.EtkinlikBolumuId == kategori.Id).ExecuteDeleteAsync();
        db.Remove(kategori);
        await db.SaveChangesAsync();
    }

    // Bitiş anında bir sonraki etkinlik başlayabilir. Yönetim yazmaları Serializable çalışır.
    public Task<bool> CakismaVar(int salonId, int? haricId, DateTimeOffset baslangic, DateTimeOffset bitis) =>
        db.Set<Etkinlik>().AnyAsync(e => e.SalonId == salonId && e.Id != haricId &&
            e.Baslangic < bitis && baslangic < e.Bitis);

    public Task<bool> SatisVar(int id) =>
        db.Set<EtkinlikBolumu>().AnyAsync(b => b.EtkinlikId == id && b.SatilanAdet > 0);

    public async Task TaslakSil(int id)
    {
        var bolumler = db.Set<EtkinlikBolumu>().Where(b => b.EtkinlikId == id);
        await db.Set<EtkinlikKoltugu>().Where(k => bolumler.Select(b => b.Id).Contains(k.EtkinlikBolumuId))
            .ExecuteDeleteAsync();
        await bolumler.ExecuteDeleteAsync();
        await db.Set<Etkinlik>().Where(e => e.Id == id && e.Durum == SatisDurumu.Taslak).ExecuteDeleteAsync();
    }
}
