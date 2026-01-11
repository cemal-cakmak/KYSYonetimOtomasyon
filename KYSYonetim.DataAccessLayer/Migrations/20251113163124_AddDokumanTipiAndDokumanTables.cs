using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddDokumanTipiAndDokumanTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DokumanTipleri",
                columns: table => new
                {
                    DokumanTipiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DokumanTipleri", x => x.DokumanTipiId);
                });

            migrationBuilder.CreateTable(
                name: "Dokumanlar",
                columns: table => new
                {
                    DokumanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    DokumanTipiId = table.Column<int>(type: "int", nullable: false),
                    DokumanAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DokumanNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    YayinNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    YayinTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevizyonTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevizyonSayisi = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    KurumKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Icerik = table.Column<string>(type: "nvarchar(MAX)", nullable: true),
                    DosyaYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DosyaAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dokumanlar", x => x.DokumanId);
                    table.ForeignKey(
                        name: "FK_Dokumanlar_DokumanTipleri_DokumanTipiId",
                        column: x => x.DokumanTipiId,
                        principalTable: "DokumanTipleri",
                        principalColumn: "DokumanTipiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Dokumanlar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_Dokumanlar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dokumanlar_DokumanTipiId",
                table: "Dokumanlar",
                column: "DokumanTipiId");

            migrationBuilder.CreateIndex(
                name: "IX_Dokumanlar_OkulId",
                table: "Dokumanlar",
                column: "OkulId");

            migrationBuilder.CreateIndex(
                name: "IX_Dokumanlar_OlusturanKullaniciId",
                table: "Dokumanlar",
                column: "OlusturanKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dokumanlar");

            migrationBuilder.DropTable(
                name: "DokumanTipleri");
        }
    }
}
