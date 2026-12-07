using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtkinlikBilet.Api.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IndirimTuru",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Yuzde = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndirimTuru", x => x.Id);
                    table.CheckConstraint("CK_Indirim_Yuzde", "[Yuzde] BETWEEN 0 AND 100");
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OgrenciOnayli = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.CheckConstraint("CK_Kullanici_Rol", "[Rol] IN ('Kullanici','Yonetici')");
                });

            migrationBuilder.CreateTable(
                name: "Salonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salonlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bolum",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalonId = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bolum", x => x.Id);
                    table.UniqueConstraint("AK_Bolum_Id_SalonId", x => new { x.Id, x.SalonId });
                    table.CheckConstraint("CK_Bolum", "[Kapasite] > 0 AND [Tur] IN (1,2)");
                    table.ForeignKey(
                        name: "FK_Bolum_Salonlar_SalonId",
                        column: x => x.SalonId,
                        principalTable: "Salonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Etkinlik",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalonId = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Baslangic = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etkinlik", x => x.Id);
                    table.UniqueConstraint("AK_Etkinlik_Id_SalonId", x => new { x.Id, x.SalonId });
                    table.ForeignKey(
                        name: "FK_Etkinlik_Salonlar_SalonId",
                        column: x => x.SalonId,
                        principalTable: "Salonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Koltuk",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BolumId = table.Column<int>(type: "int", nullable: false),
                    Sira = table.Column<int>(type: "int", nullable: false),
                    Numara = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Koltuk", x => x.Id);
                    table.UniqueConstraint("AK_Koltuk_Id_BolumId", x => new { x.Id, x.BolumId });
                    table.ForeignKey(
                        name: "FK_Koltuk_Bolum_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EtkinlikBolumu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtkinlikId = table.Column<int>(type: "int", nullable: false),
                    BolumId = table.Column<int>(type: "int", nullable: false),
                    SalonId = table.Column<int>(type: "int", nullable: false),
                    SatisKapasitesi = table.Column<int>(type: "int", nullable: false),
                    TabanFiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SatilanAdet = table.Column<int>(type: "int", nullable: false),
                    RezervasyonSayaci = table.Column<long>(type: "bigint", nullable: false),
                    Surum = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtkinlikBolumu", x => x.Id);
                    table.UniqueConstraint("AK_EtkinlikBolumu_Id_BolumId", x => new { x.Id, x.BolumId });
                    table.UniqueConstraint("AK_EtkinlikBolumu_Id_EtkinlikId", x => new { x.Id, x.EtkinlikId });
                    table.CheckConstraint("CK_EtkinlikBolumu", "[SatisKapasitesi] >= [SatilanAdet] AND [SatilanAdet] >= 0 AND [TabanFiyat] >= 0");
                    table.ForeignKey(
                        name: "FK_EtkinlikBolumu_Bolum_BolumId_SalonId",
                        columns: x => new { x.BolumId, x.SalonId },
                        principalTable: "Bolum",
                        principalColumns: new[] { "Id", "SalonId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EtkinlikBolumu_Etkinlik_EtkinlikId_SalonId",
                        columns: x => new { x.EtkinlikId, x.SalonId },
                        principalTable: "Etkinlik",
                        principalColumns: new[] { "Id", "SalonId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rezervasyon",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AliciId = table.Column<int>(type: "int", nullable: false),
                    EtkinlikId = table.Column<int>(type: "int", nullable: false),
                    Baslangic = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Bitis = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervasyon", x => x.Id);
                    table.UniqueConstraint("AK_Rezervasyon_Id_EtkinlikId", x => new { x.Id, x.EtkinlikId });
                    table.CheckConstraint("CK_Rezervasyon_Sure", "[Bitis] > [Baslangic] AND [Bitis] <= DATEADD(minute,5,[Baslangic])");
                    table.ForeignKey(
                        name: "FK_Rezervasyon_Etkinlik_EtkinlikId",
                        column: x => x.EtkinlikId,
                        principalTable: "Etkinlik",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervasyon_Kullanicilar_AliciId",
                        column: x => x.AliciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EtkinlikKoltugu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EtkinlikBolumuId = table.Column<int>(type: "int", nullable: false),
                    BolumId = table.Column<int>(type: "int", nullable: false),
                    KoltukId = table.Column<int>(type: "int", nullable: false),
                    AktifRezervasyonId = table.Column<int>(type: "int", nullable: true),
                    Surum = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtkinlikKoltugu", x => x.Id);
                    table.UniqueConstraint("AK_EtkinlikKoltugu_Id_EtkinlikBolumuId", x => new { x.Id, x.EtkinlikBolumuId });
                    table.ForeignKey(
                        name: "FK_EtkinlikKoltugu_EtkinlikBolumu_EtkinlikBolumuId_BolumId",
                        columns: x => new { x.EtkinlikBolumuId, x.BolumId },
                        principalTable: "EtkinlikBolumu",
                        principalColumns: new[] { "Id", "BolumId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EtkinlikKoltugu_Koltuk_KoltukId_BolumId",
                        columns: x => new { x.KoltukId, x.BolumId },
                        principalTable: "Koltuk",
                        principalColumns: new[] { "Id", "BolumId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EtkinlikKoltugu_Rezervasyon_AktifRezervasyonId",
                        column: x => x.AktifRezervasyonId,
                        principalTable: "Rezervasyon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Siparis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervasyonId = table.Column<int>(type: "int", nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tarih = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparis", x => x.Id);
                    table.UniqueConstraint("AK_Siparis_Id_RezervasyonId", x => new { x.Id, x.RezervasyonId });
                    table.ForeignKey(
                        name: "FK_Siparis_Rezervasyon_RezervasyonId",
                        column: x => x.RezervasyonId,
                        principalTable: "Rezervasyon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RezervasyonKalemi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RezervasyonId = table.Column<int>(type: "int", nullable: false),
                    EtkinlikBolumuId = table.Column<int>(type: "int", nullable: false),
                    EtkinlikId = table.Column<int>(type: "int", nullable: false),
                    EtkinlikKoltuguId = table.Column<int>(type: "int", nullable: true),
                    KatilimciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RezervasyonKalemi", x => x.Id);
                    table.UniqueConstraint("AK_RezervasyonKalemi_Id_RezervasyonId", x => new { x.Id, x.RezervasyonId });
                    table.ForeignKey(
                        name: "FK_RezervasyonKalemi_EtkinlikBolumu_EtkinlikBolumuId_EtkinlikId",
                        columns: x => new { x.EtkinlikBolumuId, x.EtkinlikId },
                        principalTable: "EtkinlikBolumu",
                        principalColumns: new[] { "Id", "EtkinlikId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RezervasyonKalemi_EtkinlikKoltugu_EtkinlikKoltuguId_EtkinlikBolumuId",
                        columns: x => new { x.EtkinlikKoltuguId, x.EtkinlikBolumuId },
                        principalTable: "EtkinlikKoltugu",
                        principalColumns: new[] { "Id", "EtkinlikBolumuId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RezervasyonKalemi_Kullanicilar_KatilimciId",
                        column: x => x.KatilimciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RezervasyonKalemi_Rezervasyon_RezervasyonId_EtkinlikId",
                        columns: x => new { x.RezervasyonId, x.EtkinlikId },
                        principalTable: "Rezervasyon",
                        principalColumns: new[] { "Id", "EtkinlikId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bilet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: false),
                    RezervasyonId = table.Column<int>(type: "int", nullable: false),
                    RezervasyonKalemiId = table.Column<int>(type: "int", nullable: false),
                    KatilimciId = table.Column<int>(type: "int", nullable: false),
                    EtkinlikBolumuId = table.Column<int>(type: "int", nullable: false),
                    EtkinlikKoltuguId = table.Column<int>(type: "int", nullable: true),
                    IndirimTuruId = table.Column<int>(type: "int", nullable: true),
                    IndirimTutari = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OdenenFiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bilet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bilet_EtkinlikBolumu_EtkinlikBolumuId",
                        column: x => x.EtkinlikBolumuId,
                        principalTable: "EtkinlikBolumu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bilet_EtkinlikKoltugu_EtkinlikKoltuguId_EtkinlikBolumuId",
                        columns: x => new { x.EtkinlikKoltuguId, x.EtkinlikBolumuId },
                        principalTable: "EtkinlikKoltugu",
                        principalColumns: new[] { "Id", "EtkinlikBolumuId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bilet_IndirimTuru_IndirimTuruId",
                        column: x => x.IndirimTuruId,
                        principalTable: "IndirimTuru",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bilet_Kullanicilar_KatilimciId",
                        column: x => x.KatilimciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bilet_RezervasyonKalemi_RezervasyonKalemiId_RezervasyonId",
                        columns: x => new { x.RezervasyonKalemiId, x.RezervasyonId },
                        principalTable: "RezervasyonKalemi",
                        principalColumns: new[] { "Id", "RezervasyonId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bilet_Siparis_SiparisId_RezervasyonId",
                        columns: x => new { x.SiparisId, x.RezervasyonId },
                        principalTable: "Siparis",
                        principalColumns: new[] { "Id", "RezervasyonId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_EtkinlikBolumuId",
                table: "Bilet",
                column: "EtkinlikBolumuId");

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_EtkinlikKoltuguId",
                table: "Bilet",
                column: "EtkinlikKoltuguId",
                unique: true,
                filter: "[EtkinlikKoltuguId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_EtkinlikKoltuguId_EtkinlikBolumuId",
                table: "Bilet",
                columns: new[] { "EtkinlikKoltuguId", "EtkinlikBolumuId" });

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_IndirimTuruId",
                table: "Bilet",
                column: "IndirimTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_KatilimciId",
                table: "Bilet",
                column: "KatilimciId");

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_RezervasyonKalemiId",
                table: "Bilet",
                column: "RezervasyonKalemiId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_RezervasyonKalemiId_RezervasyonId",
                table: "Bilet",
                columns: new[] { "RezervasyonKalemiId", "RezervasyonId" });

            migrationBuilder.CreateIndex(
                name: "IX_Bilet_SiparisId_RezervasyonId",
                table: "Bilet",
                columns: new[] { "SiparisId", "RezervasyonId" });

            migrationBuilder.CreateIndex(
                name: "IX_Bolum_SalonId_Ad",
                table: "Bolum",
                columns: new[] { "SalonId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Etkinlik_SalonId",
                table: "Etkinlik",
                column: "SalonId");

            migrationBuilder.CreateIndex(
                name: "IX_EtkinlikBolumu_BolumId_SalonId",
                table: "EtkinlikBolumu",
                columns: new[] { "BolumId", "SalonId" });

            migrationBuilder.CreateIndex(
                name: "IX_EtkinlikBolumu_EtkinlikId_BolumId",
                table: "EtkinlikBolumu",
                columns: new[] { "EtkinlikId", "BolumId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EtkinlikBolumu_EtkinlikId_SalonId",
                table: "EtkinlikBolumu",
                columns: new[] { "EtkinlikId", "SalonId" });

            migrationBuilder.CreateIndex(
                name: "IX_EtkinlikKoltugu_AktifRezervasyonId",
                table: "EtkinlikKoltugu",
                column: "AktifRezervasyonId");

            migrationBuilder.CreateIndex(
                name: "IX_EtkinlikKoltugu_EtkinlikBolumuId_BolumId",
                table: "EtkinlikKoltugu",
                columns: new[] { "EtkinlikBolumuId", "BolumId" });

            migrationBuilder.CreateIndex(
                name: "IX_EtkinlikKoltugu_EtkinlikBolumuId_KoltukId",
                table: "EtkinlikKoltugu",
                columns: new[] { "EtkinlikBolumuId", "KoltukId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EtkinlikKoltugu_KoltukId_BolumId",
                table: "EtkinlikKoltugu",
                columns: new[] { "KoltukId", "BolumId" });

            migrationBuilder.CreateIndex(
                name: "IX_IndirimTuru_Ad",
                table: "IndirimTuru",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Koltuk_BolumId_Sira_Numara",
                table: "Koltuk",
                columns: new[] { "BolumId", "Sira", "Numara" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_NormalizedUserName",
                table: "Kullanicilar",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyon_AliciId",
                table: "Rezervasyon",
                column: "AliciId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyon_EtkinlikId",
                table: "Rezervasyon",
                column: "EtkinlikId");

            migrationBuilder.CreateIndex(
                name: "IX_RezervasyonKalemi_EtkinlikBolumuId_EtkinlikId",
                table: "RezervasyonKalemi",
                columns: new[] { "EtkinlikBolumuId", "EtkinlikId" });

            migrationBuilder.CreateIndex(
                name: "IX_RezervasyonKalemi_EtkinlikKoltuguId_EtkinlikBolumuId",
                table: "RezervasyonKalemi",
                columns: new[] { "EtkinlikKoltuguId", "EtkinlikBolumuId" });

            migrationBuilder.CreateIndex(
                name: "IX_RezervasyonKalemi_KatilimciId",
                table: "RezervasyonKalemi",
                column: "KatilimciId");

            migrationBuilder.CreateIndex(
                name: "IX_RezervasyonKalemi_RezervasyonId_EtkinlikId",
                table: "RezervasyonKalemi",
                columns: new[] { "RezervasyonId", "EtkinlikId" });

            migrationBuilder.CreateIndex(
                name: "IX_Siparis_RezervasyonId",
                table: "Siparis",
                column: "RezervasyonId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bilet");

            migrationBuilder.DropTable(
                name: "IndirimTuru");

            migrationBuilder.DropTable(
                name: "RezervasyonKalemi");

            migrationBuilder.DropTable(
                name: "Siparis");

            migrationBuilder.DropTable(
                name: "EtkinlikKoltugu");

            migrationBuilder.DropTable(
                name: "EtkinlikBolumu");

            migrationBuilder.DropTable(
                name: "Koltuk");

            migrationBuilder.DropTable(
                name: "Rezervasyon");

            migrationBuilder.DropTable(
                name: "Bolum");

            migrationBuilder.DropTable(
                name: "Etkinlik");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Salonlar");
        }
    }
}
