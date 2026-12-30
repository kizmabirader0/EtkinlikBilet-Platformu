using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Models;
using EtkinlikBilet.Api.Repositories;

namespace EtkinlikBilet.Api.Managers.Yonetim;

public sealed class YonetimBolumManager(SalonRepository salonlar)
{
    public async Task<Bolum> Kaydet(int salonId, int? id, BolumIstegi istek)
    {
        if (await salonlar.Bul(salonId) is null) throw new KuralHatasi("Salon bulunamadı.", 404);
        var bolum = id.HasValue ? await salonlar.BolumBul(salonId, id.Value)
            ?? throw new KuralHatasi("Bölüm bulunamadı.", 404) : new Bolum { SalonId = salonId };

        var ad = istek.Ad.Trim();
        if (await salonlar.AdKullaniliyor(salonId, ad, bolum.Id))
            throw new KuralHatasi("Bu salonda aynı isimde bir bölüm var.", 409);

        int kapasite = KapasiteHesapla(istek);
        int[]? siralar = istek.Siralar ?? [];
        if (id.HasValue)
        {
            // Bağlı koltukların kimliklerini ve ayakta kontenjanlarını koru. Ad değişebilir.
            var mevcut = await salonlar.Koltuklar(bolum.Id);
            var duzen = mevcut.GroupBy(k => k.Sira).Select(g => g.Count());
            // Aynı planı yeniden üretmek fiziksel koltuk kimliklerini değiştirir.
            if (bolum.Tur == istek.Tur && bolum.Kapasite == kapasite && duzen.SequenceEqual(siralar))
                siralar = null;
            else if (await salonlar.BagliMi(bolum.Id))
                throw new KuralHatasi("Etkinliğe bağlı bölümün fiziksel düzeni değiştirilemez.", 409);
        }

        bolum.Ad = ad;
        bolum.Tur = istek.Tur;
        bolum.Kapasite = kapasite;
        await salonlar.BolumKaydet(bolum, siralar);
        return bolum;
    }

    private static int KapasiteHesapla(BolumIstegi istek)
    {
        if (istek.Tur == BolumTuru.Ayakta)
        {
            if (istek.Siralar is not null || istek.Kapasite is not > 0)
                throw new KuralHatasi("Ayakta bölüm için yalnızca pozitif kapasite girin.");
            return istek.Kapasite.Value;
        }
        if (istek.Tur != BolumTuru.Oturmali || istek.Siralar is not { Length: > 0 } ||
            istek.Kapasite.HasValue || istek.Siralar.Any(n => n < 1))
            throw new KuralHatasi("Oturmalı bölüm için her sıranın koltuk sayısını girin.");
        // Tek istekte üretilecek kayıt sayısını sınırla.
        long adet = istek.Siralar.Sum(n => (long)n);
        if (adet > 50000) throw new KuralHatasi("Bir bölümde en fazla 50.000 koltuk oluşturulabilir.");
        return (int)adet;
    }

    public async Task Sil(int salonId, int id)
    {
        if (await salonlar.BolumBul(salonId, id) is null) throw new KuralHatasi("Bölüm bulunamadı.", 404);
        if (await salonlar.BagliMi(id)) throw new KuralHatasi("Etkinliğe bağlı bölüm silinemez.", 409);
        await salonlar.BolumSil(id);
    }
}
