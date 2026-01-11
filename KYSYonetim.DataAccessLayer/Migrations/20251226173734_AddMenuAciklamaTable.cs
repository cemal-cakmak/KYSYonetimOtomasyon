using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuAciklamaTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MenuAciklamalar",
                columns: table => new
                {
                    MenuAciklamaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenuKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MenuAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AnaMenuAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuAciklamalar", x => x.MenuAciklamaId);
                    table.ForeignKey(
                        name: "FK_MenuAciklamalar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MenuAciklamalar_GuncelleyenKullaniciId",
                table: "MenuAciklamalar",
                column: "GuncelleyenKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MenuAciklamalar");
        }
    }
}
