using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migyeni : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DokumanSablonlari",
                columns: table => new
                {
                    SablonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SablonAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DokumanTipiId = table.Column<int>(type: "int", nullable: false),
                    Icerik = table.Column<string>(type: "nvarchar(MAX)", nullable: true),
                    VarsayilanDokumanNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VarsayilanYayinNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VarsayilanKurumKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    SilindiMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DokumanSablonlari", x => x.SablonId);
                    table.ForeignKey(
                        name: "FK_DokumanSablonlari_DokumanTipleri_DokumanTipiId",
                        column: x => x.DokumanTipiId,
                        principalTable: "DokumanTipleri",
                        principalColumn: "DokumanTipiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DokumanSablonlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DokumanSablonlari_DokumanTipiId",
                table: "DokumanSablonlari",
                column: "DokumanTipiId");

            migrationBuilder.CreateIndex(
                name: "IX_DokumanSablonlari_OlusturanKullaniciId",
                table: "DokumanSablonlari",
                column: "OlusturanKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DokumanSablonlari");
        }
    }
}
