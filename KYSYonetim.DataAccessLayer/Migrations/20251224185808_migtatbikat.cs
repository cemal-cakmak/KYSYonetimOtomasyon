using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migtatbikat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulTatbikatlar",
                columns: table => new
                {
                    OkulTatbikatId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulTatbikatlar", x => x.OkulTatbikatId);
                    table.ForeignKey(
                        name: "FK_OkulTatbikatlar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulTatbikatDetaylari",
                columns: table => new
                {
                    OkulTatbikatDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulTatbikatId = table.Column<int>(type: "int", nullable: false),
                    TatbikatNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TatbikatTuru = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KatilanOgretmenSayisi = table.Column<int>(type: "int", nullable: true),
                    KatilanOgrenciSayisi = table.Column<int>(type: "int", nullable: true),
                    BirimGorev = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KatilimDurumu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TatbikatSonucu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SorumluBirimKisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TatbikatNotlari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulTatbikatDetaylari", x => x.OkulTatbikatDetayId);
                    table.ForeignKey(
                        name: "FK_OkulTatbikatDetaylari_OkulTatbikatlar_OkulTatbikatId",
                        column: x => x.OkulTatbikatId,
                        principalTable: "OkulTatbikatlar",
                        principalColumn: "OkulTatbikatId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulTatbikatDetaylari_OkulTatbikatId",
                table: "OkulTatbikatDetaylari",
                column: "OkulTatbikatId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulTatbikatlar_OkulId",
                table: "OkulTatbikatlar",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulTatbikatDetaylari");

            migrationBuilder.DropTable(
                name: "OkulTatbikatlar");
        }
    }
}
