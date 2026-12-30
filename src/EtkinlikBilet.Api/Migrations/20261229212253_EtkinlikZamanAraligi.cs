using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtkinlikBilet.Api.Migrations
{
    /// <inheritdoc />
    public partial class EtkinlikZamanAraligi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Etkinlik_SalonId",
                table: "Etkinlik");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "Bitis",
                table: "Etkinlik",
                type: "datetimeoffset",
                nullable: true);

            // Önceki sürümde süre kaydedilmiyordu. Sadece mevcut kayıtları bir saatle başlat.
            migrationBuilder.Sql("EXEC(N'UPDATE [Etkinlik] SET [Bitis] = DATEADD(hour, 1, [Baslangic]) WHERE [Bitis] IS NULL')");
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "Bitis",
                table: "Etkinlik",
                type: "datetimeoffset",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "datetimeoffset",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Etkinlik_SalonId_Baslangic",
                table: "Etkinlik",
                columns: new[] { "SalonId", "Baslangic" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Etkinlik_Sure",
                table: "Etkinlik",
                sql: "[Bitis] > [Baslangic]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Etkinlik_SalonId_Baslangic",
                table: "Etkinlik");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Etkinlik_Sure",
                table: "Etkinlik");

            migrationBuilder.DropColumn(
                name: "Bitis",
                table: "Etkinlik");

            migrationBuilder.CreateIndex(
                name: "IX_Etkinlik_SalonId",
                table: "Etkinlik",
                column: "SalonId");
        }
    }
}
