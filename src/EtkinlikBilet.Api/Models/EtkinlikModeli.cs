namespace EtkinlikBilet.Api.Models;

public enum SatisDurumu { Taslak = 0, Acik = 1, Kapali = 2 }
public enum BolumTuru { Oturmali = 1, Ayakta = 2 }

public sealed class Bolum
{
    public int Id { get; set; }
    public int SalonId { get; set; }
    public string Ad { get; set; } = "";
    public BolumTuru Tur { get; set; }
    public int Kapasite { get; set; }
}

public sealed class Koltuk
{
    public int Id { get; set; }
    public int BolumId { get; set; }
    public int Sira { get; set; }
    public int Numara { get; set; }
}

public sealed class Etkinlik
{
    public int Id { get; set; }
    public int SalonId { get; set; }
    public string Ad { get; set; } = "";
    public SatisDurumu Durum { get; set; } = SatisDurumu.Taslak;
    public DateTimeOffset Baslangic { get; set; }
    public DateTimeOffset Bitis { get; set; }
}

public sealed class EtkinlikBolumu
{
    public int Id { get; set; }
    public int EtkinlikId { get; set; }
    public int BolumId { get; set; }
    public int SalonId { get; set; }
    public int SatisKapasitesi { get; set; }
    public decimal TabanFiyat { get; set; }
    public int SatilanAdet { get; set; }
    // Aktif rezervasyonlar bitiş zamanıyla sayılır. Ayakta yer ayıran her işlem bu satırı da günceller.
    public long RezervasyonSayaci { get; set; }
    public byte[] Surum { get; set; } = [];
}

public sealed class EtkinlikKoltugu
{
    public int Id { get; set; }
    public int EtkinlikBolumuId { get; set; }
    public int BolumId { get; set; }
    public int KoltukId { get; set; }
    public int? AktifRezervasyonId { get; set; }
    public byte[] Surum { get; set; } = [];
}

