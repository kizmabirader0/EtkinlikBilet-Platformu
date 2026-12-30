using EtkinlikBilet.Api.DTOs;
using EtkinlikBilet.Api.Models;
using EtkinlikBilet.Api.Repositories;

namespace EtkinlikBilet.Api.Managers.Yonetim;

public sealed class YonetimEtkinlikManager(EtkinlikRepository etkinlikler, SalonRepository salonlar)
{
    public Task<List<EtkinlikOzeti>> Listele() => etkinlikler.Listele(sadeceAcik: false);
    public async Task<EtkinlikDetayi> Detay(int id) =>
        await etkinlikler.Detay(id, sadeceAcik: false) ?? throw new KuralHatasi("Etkinlik bulunamadı.", 404);

    private async Task<Etkinlik> Bul(int id) =>
        await etkinlikler.Bul(id) ?? throw new KuralHatasi("Etkinlik bulunamadı.", 404);

    private async Task<Etkinlik> DuzenlenebilirEtkinlik(int id)
    {
        var etkinlik = await Bul(id);
        if (etkinlik.Durum == SatisDurumu.Acik)
            throw new KuralHatasi("Düzenlemeden önce satışı kapatın.", 409);
        if (await etkinlikler.RezervasyonVar(id))
            throw new KuralHatasi("Rezervasyon geçmişi bulunan etkinlik değiştirilemez.", 409);
        return etkinlik;
    }

    public async Task<Etkinlik> Kaydet(int? id, EtkinlikIstegi istek)
    {
        if (istek.Baslangic <= DateTimeOffset.UtcNow) throw new KuralHatasi("İleri bir tarih girin.");
        if (await salonlar.Bul(istek.SalonId) is null) throw new KuralHatasi("Salon bulunamadı.", 404);
        var etkinlik = id.HasValue ? await DuzenlenebilirEtkinlik(id.Value) : new Etkinlik();
        // SalonId bileşik anahtarın parçası. Mekân değişikliği yeni etkinlik gerektirir.
        if (id.HasValue && etkinlik.SalonId != istek.SalonId)
            throw new KuralHatasi("Etkinliğin salonu değiştirilemez.", 409);
        if (istek.Bitis <= istek.Baslangic) throw new KuralHatasi("Bitiş başlangıçtan sonra olmalıdır.");
        if (await etkinlikler.CakismaVar(istek.SalonId, id, istek.Baslangic, istek.Bitis))
            throw new KuralHatasi("Bu zaman aralığında salonda başka bir etkinlik var.", 409);
        etkinlik.Bitis = istek.Bitis;
        etkinlik.Ad = istek.Ad.Trim();
        etkinlik.SalonId = istek.SalonId;
        etkinlik.Baslangic = istek.Baslangic;
        await etkinlikler.Kaydet(etkinlik);
        return etkinlik;
    }

    public async Task DurumDegistir(int id, SatisDurumu durum)
    {
        var etkinlik = await Bul(id);
        if (durum == SatisDurumu.Taslak && etkinlik.Durum != SatisDurumu.Taslak)
            throw new KuralHatasi("Yayımlanmış etkinliği kapatmak için Kapali durumunu seçin.");
        if (durum == SatisDurumu.Acik &&
            (etkinlik.Baslangic <= DateTimeOffset.UtcNow || !await etkinlikler.BolumVar(id)))
            throw new KuralHatasi("Satış için gelecek tarih ve fiyatlandırılmış bölüm gerekir.");
        if (durum == SatisDurumu.Acik &&
            await etkinlikler.CakismaVar(etkinlik.SalonId, id, etkinlik.Baslangic, etkinlik.Bitis))
            throw new KuralHatasi("Salondaki saat çakışmasını giderin.", 409);
        etkinlik.Durum = durum;
        await etkinlikler.Kaydet(etkinlik);
    }

    public async Task Fiyatlandir(int id, int bolumId, FiyatIstegi istek)
    {
        var etkinlik = await DuzenlenebilirEtkinlik(id);
        var bolum = await salonlar.BolumBul(etkinlik.SalonId, bolumId)
            ?? throw new KuralHatasi("Bölüm bu salona ait değil.");
        if (istek.SatisKapasitesi < 1 || istek.SatisKapasitesi > bolum.Kapasite)
            throw new KuralHatasi("Kontenjan 1 ile bölüm kapasitesi arasında olmalıdır.");
        if (istek.TabanFiyat is not decimal fiyat || fiyat < 0 || fiyat > 9999999999999999.99m ||
            fiyat != decimal.Round(fiyat, 2))
            throw new KuralHatasi("Negatif olmayan, en fazla iki ondalık basamaklı bir fiyat girin.");

        var secilen = await KoltukSecimi(bolum, istek);
        var kategori = await etkinlikler.KategoriBul(id, bolumId) ?? new EtkinlikBolumu
        {
            EtkinlikId = id, BolumId = bolumId, SalonId = etkinlik.SalonId
        };
        kategori.TabanFiyat = fiyat;
        kategori.SatisKapasitesi = istek.SatisKapasitesi;
        await etkinlikler.KategoriKaydet(kategori, secilen);
    }

    private async Task<HashSet<int>> KoltukSecimi(Bolum bolum, FiyatIstegi istek)
    {
        if (bolum.Tur == BolumTuru.Ayakta)
        {
            if (istek.KoltukIdleri is not null) throw new KuralHatasi("Ayakta bölüme koltuk atanamaz.");
            return [];
        }
        var fiziksel = await salonlar.Koltuklar(bolum.Id);
        // Kısmi kontenjanda hangi koltukların açılacağını yönetici belirler.
        var secilen = istek.KoltukIdleri?.ToHashSet() ?? fiziksel.Select(k => k.Id).ToHashSet();
        if (secilen.Count != istek.SatisKapasitesi || istek.KoltukIdleri?.Length > secilen.Count ||
            !secilen.IsSubsetOf(fiziksel.Select(k => k.Id)))
            throw new KuralHatasi("Kontenjan kadar farklı ve bu bölüme ait koltuk seçin.");
        return secilen;
    }

    public async Task BolumKaldir(int id, int bolumId)
    {
        await DuzenlenebilirEtkinlik(id);
        var kategori = await etkinlikler.KategoriBul(id, bolumId)
            ?? throw new KuralHatasi("Etkinlik bölümü bulunamadı.", 404);
        await etkinlikler.KategoriKaldir(kategori);
    }

    public async Task Sil(int id)
    {
        var etkinlik = await Bul(id);
        if (etkinlik.Durum != SatisDurumu.Taslak || await etkinlikler.RezervasyonVar(id) ||
            await etkinlikler.SatisVar(id))
            throw new KuralHatasi("Yalnızca rezervasyon ve satış geçmişi olmayan taslaklar silinebilir.", 409);
        await etkinlikler.TaslakSil(id);
    }
}
