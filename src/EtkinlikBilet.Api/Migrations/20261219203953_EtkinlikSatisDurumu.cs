using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EtkinlikBilet.Api.Migrations
{
    /// <inheritdoc />
    public partial class EtkinlikSatisDurumu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Durum",
                table: "Etkinlik",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Etkinlik_Durum",
                table: "Etkinlik",
                sql: "[Durum] IN (0,1,2)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Etkinlik_Durum",
                table: "Etkinlik");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Etkinlik");
        }
    }
}
