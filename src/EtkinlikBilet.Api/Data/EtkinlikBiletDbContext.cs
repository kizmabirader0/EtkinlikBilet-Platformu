using EtkinlikBilet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EtkinlikBilet.Api.Data;

public class EtkinlikBiletDbContext(DbContextOptions<EtkinlikBiletDbContext> options) : DbContext(options)
{
    public DbSet<Salon> Salonlar => Set<Salon>();
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        var user = m.Entity<Kullanici>();
        user.Property(x => x.NormalizedUserName).HasMaxLength(256).IsRequired();
        user.Property(x => x.UserName).HasMaxLength(256).IsRequired();
        user.HasIndex(x => x.NormalizedUserName).IsUnique();
        user.Property(x => x.ConcurrencyStamp).IsConcurrencyToken();
        user.Property(x => x.Rol).HasMaxLength(20);
        user.ToTable(t => t.HasCheckConstraint("CK_Kullanici_Rol", "[Rol] IN ('Kullanici','Yonetici')"));

        m.Entity<Salon>().Property(x => x.Ad).HasMaxLength(150);
        var bolum = m.Entity<Bolum>();
        bolum.Property(x => x.Ad).HasMaxLength(100);
        bolum.HasOne<Salon>().WithMany().HasForeignKey(x => x.SalonId);
        bolum.HasIndex(x => new { x.SalonId, x.Ad }).IsUnique();
        bolum.ToTable(t => t.HasCheckConstraint("CK_Bolum", "[Kapasite] > 0 AND [Tur] IN (1,2)"));

        var koltuk = m.Entity<Koltuk>();
        koltuk.HasOne<Bolum>().WithMany().HasForeignKey(x => x.BolumId);
        koltuk.HasIndex(x => new { x.BolumId, x.Sira, x.Numara }).IsUnique();
        var etkinlik = m.Entity<Etkinlik>();
        etkinlik.ToTable(t => t.HasCheckConstraint("CK_Etkinlik_Durum", "[Durum] IN (0,1,2)"));
        etkinlik.HasIndex(x => new { x.SalonId, x.Baslangic });
        etkinlik.ToTable(t => t.HasCheckConstraint("CK_Etkinlik_Sure", "[Bitis] > [Baslangic]"));
        etkinlik.Property(x => x.Ad).HasMaxLength(200);
        etkinlik.HasOne<Salon>().WithMany().HasForeignKey(x => x.SalonId);

        var eb = m.Entity<EtkinlikBolumu>();
        // İki bileşik anahtar, başka bir salona ait bölümün etkinliğe bağlanmasını engeller.
        eb.HasOne<Etkinlik>().WithMany().HasForeignKey(x => new { x.EtkinlikId, x.SalonId }).HasPrincipalKey(x => new { x.Id, x.SalonId });
        eb.HasOne<Bolum>().WithMany().HasForeignKey(x => new { x.BolumId, x.SalonId }).HasPrincipalKey(x => new { x.Id, x.SalonId });
        eb.HasIndex(x => new { x.EtkinlikId, x.BolumId }).IsUnique();
        eb.Property(x => x.Surum).IsRowVersion();
        eb.ToTable(t => t.HasCheckConstraint("CK_EtkinlikBolumu", "[SatisKapasitesi] >= [SatilanAdet] AND [SatilanAdet] >= 0 AND [TabanFiyat] >= 0"));

        var ek = m.Entity<EtkinlikKoltugu>();
        ek.HasOne<EtkinlikBolumu>().WithMany().HasForeignKey(x => new { x.EtkinlikBolumuId, x.BolumId }).HasPrincipalKey(x => new { x.Id, x.BolumId });
        ek.HasOne<Koltuk>().WithMany().HasForeignKey(x => new { x.KoltukId, x.BolumId }).HasPrincipalKey(x => new { x.Id, x.BolumId });
        ek.HasIndex(x => new { x.EtkinlikBolumuId, x.KoltukId }).IsUnique();
        ek.HasOne<Rezervasyon>().WithMany().HasForeignKey(x => x.AktifRezervasyonId);
        ek.Property(x => x.Surum).IsRowVersion();

        var rez = m.Entity<Rezervasyon>();
        rez.HasOne<Kullanici>().WithMany().HasForeignKey(x => x.AliciId);
        rez.HasOne<Etkinlik>().WithMany().HasForeignKey(x => x.EtkinlikId);
        rez.ToTable(t => t.HasCheckConstraint("CK_Rezervasyon_Sure", "[Bitis] > [Baslangic] AND [Bitis] <= DATEADD(minute,5,[Baslangic])"));
        var kalem = m.Entity<RezervasyonKalemi>();
        kalem.HasOne<Rezervasyon>().WithMany().HasForeignKey(x => new { x.RezervasyonId, x.EtkinlikId }).HasPrincipalKey(x => new { x.Id, x.EtkinlikId });
        kalem.HasOne<EtkinlikBolumu>().WithMany().HasForeignKey(x => new { x.EtkinlikBolumuId, x.EtkinlikId }).HasPrincipalKey(x => new { x.Id, x.EtkinlikId });
        kalem.HasOne<EtkinlikKoltugu>().WithMany().HasForeignKey(x => new { x.EtkinlikKoltuguId, x.EtkinlikBolumuId }).HasPrincipalKey(x => new { x.Id, x.EtkinlikBolumuId });
        kalem.HasOne<Kullanici>().WithMany().HasForeignKey(x => x.KatilimciId);
        var siparis = m.Entity<Siparis>();
        siparis.HasOne<Rezervasyon>().WithOne().HasForeignKey<Siparis>(x => x.RezervasyonId);
        var indirim = m.Entity<IndirimTuru>();
        indirim.Property(x => x.Ad).HasMaxLength(80);
        indirim.HasIndex(x => x.Ad).IsUnique();
        indirim.ToTable(t => t.HasCheckConstraint("CK_Indirim_Yuzde", "[Yuzde] BETWEEN 0 AND 100"));
        var bilet = m.Entity<Bilet>();
        bilet.HasOne<Siparis>().WithMany().HasForeignKey(x => new { x.SiparisId, x.RezervasyonId }).HasPrincipalKey(x => new { x.Id, x.RezervasyonId });
        bilet.HasOne<RezervasyonKalemi>().WithMany().HasForeignKey(x => new { x.RezervasyonKalemiId, x.RezervasyonId }).HasPrincipalKey(x => new { x.Id, x.RezervasyonId });
        bilet.HasIndex(x => x.RezervasyonKalemiId).IsUnique();
        bilet.HasOne<Kullanici>().WithMany().HasForeignKey(x => x.KatilimciId);
        bilet.HasOne<EtkinlikBolumu>().WithMany().HasForeignKey(x => x.EtkinlikBolumuId);
        bilet.HasOne<EtkinlikKoltugu>().WithMany().HasForeignKey(x => new { x.EtkinlikKoltuguId, x.EtkinlikBolumuId }).HasPrincipalKey(x => new { x.Id, x.EtkinlikBolumuId });
        bilet.HasIndex(x => x.EtkinlikKoltuguId).IsUnique().HasFilter("[EtkinlikKoltuguId] IS NOT NULL");
        bilet.HasOne<IndirimTuru>().WithMany().HasForeignKey(x => x.IndirimTuruId);
        foreach (var entity in m.Model.GetEntityTypes())
        {
            // Satış geçmişi, ilişkili bir kayıt silinirken zincirleme silinmemeli.
            foreach (var fk in entity.GetForeignKeys()) fk.DeleteBehavior = DeleteBehavior.Restrict;
            foreach (var p in entity.GetProperties().Where(p => p.ClrType == typeof(decimal)))
            {
                p.SetPrecision(18);
                p.SetScale(2);
            }
        }
    }
}

