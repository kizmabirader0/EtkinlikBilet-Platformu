namespace EtkinlikBilet.Api.Models;

public sealed class Rezervasyon
{
    public int Id { get; set; }
    public int AliciId { get; set; }
    public int EtkinlikId { get; set; }
    public DateTimeOffset Baslangic { get; set; }
    public DateTimeOffset Bitis { get; set; }
}

public sealed class RezervasyonKalemi
{
    public int Id { get; set; }
    public int RezervasyonId { get; set; }
    public int EtkinlikBolumuId { get; set; }
    public int EtkinlikId { get; set; }
    public int? EtkinlikKoltuguId { get; set; }
    public int? KatilimciId { get; set; }
}

public sealed class Siparis
{
    public int Id { get; set; }
    public int RezervasyonId { get; set; }
    // Alıcı bilgisi bağlı rezervasyondan okunur.
    public decimal ToplamTutar { get; set; }
    public DateTimeOffset Tarih { get; set; }
}

public sealed class IndirimTuru
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public decimal Yuzde { get; set; }
}

public sealed class Bilet
{
    public int Id { get; set; }
    public int SiparisId { get; set; }
    public int RezervasyonId { get; set; }
    public int RezervasyonKalemiId { get; set; }
    public int KatilimciId { get; set; }
    public int EtkinlikBolumuId { get; set; }
    public int? EtkinlikKoltuguId { get; set; }
    public int? IndirimTuruId { get; set; }
    public decimal IndirimTutari { get; set; }
    public decimal OdenenFiyat { get; set; }
}
