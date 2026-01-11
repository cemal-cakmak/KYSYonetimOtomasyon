using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migdokumankayitlistesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulDokumanKayitListeleri",
                columns: table => new
                {
                    OkulDokumanKayitListesiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Hazirlayan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Onaylayan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDokumanKayitListeleri", x => x.OkulDokumanKayitListesiId);
                    table.ForeignKey(
                        name: "FK_OkulDokumanKayitListeleri_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulDokumanKayitListesiDetaylari",
                columns: table => new
                {
                    OkulDokumanKayitListesiDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulDokumanKayitListesiId = table.Column<int>(type: "int", nullable: false),
                    No = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DokumanKayitAdi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DokumanKodu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RevizyonNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    YayinTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SorumluBirimKisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SaklamaSuresi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SaklamaYeri = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDokumanKayitListesiDetaylari", x => x.OkulDokumanKayitListesiDetayId);
                    table.ForeignKey(
                        name: "FK_OkulDokumanKayitListesiDetaylari_OkulDokumanKayitListeleri_OkulDokumanKayitListesiId",
                        column: x => x.OkulDokumanKayitListesiId,
                        principalTable: "OkulDokumanKayitListeleri",
                        principalColumn: "OkulDokumanKayitListesiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulDokumanKayitListeleri_OkulId",
                table: "OkulDokumanKayitListeleri",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulDokumanKayitListesiDetaylari_OkulDokumanKayitListesiId",
                table: "OkulDokumanKayitListesiDetaylari",
                column: "OkulDokumanKayitListesiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulDokumanKayitListesiDetaylari");

            migrationBuilder.DropTable(
                name: "OkulDokumanKayitListeleri");
        }
    }
}
