using System.ComponentModel.DataAnnotations;
using EtkinlikBilet.Api.Models;

namespace EtkinlikBilet.Api.DTOs;

public sealed record SalonIstegi([Required, MaxLength(150)] string Ad);

// Oturmalı bölümde dizinin her elemanı bir sıradaki koltuk sayısıdır.
public sealed record BolumIstegi([Required, MaxLength(100)] string Ad, BolumTuru Tur,
    int? Kapasite = null, int[]? Siralar = null);

public sealed record EtkinlikIstegi([Required, MaxLength(200)] string Ad, int SalonId, DateTimeOffset Baslangic, DateTimeOffset Bitis);
public sealed record FiyatIstegi(int SatisKapasitesi, [Required] decimal? TabanFiyat, int[]? KoltukIdleri = null);
public sealed record DurumIstegi([Required] SatisDurumu? Durum);

public sealed record KoltukBilgisi(int Id, int Sira, int Numara);
public sealed record BolumBilgisi(int Id, string Ad, BolumTuru Tur, int Kapasite, List<KoltukBilgisi> Koltuklar);
public sealed record SalonDetayi(int Id, string Ad, List<BolumBilgisi> Bolumler);
public sealed record EtkinlikOzeti(int Id, string Ad, int SalonId, string SalonAdi, DateTimeOffset Baslangic, DateTimeOffset Bitis, SatisDurumu Durum);
public sealed record Kategori(int Id, int BolumId, string Ad, BolumTuru Tur, int SatisKapasitesi, decimal TabanFiyat);
public sealed record EtkinlikDetayi(EtkinlikOzeti Etkinlik, List<Kategori> Bolumler);
