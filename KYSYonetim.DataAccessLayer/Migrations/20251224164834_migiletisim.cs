using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migiletisim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulIletisimleri",
                columns: table => new
                {
                    OkulIletisimId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulIletisimleri", x => x.OkulIletisimId);
                    table.ForeignKey(
                        name: "FK_OkulIletisimleri_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIletisimDetaylari",
                columns: table => new
                {
                    OkulIletisimDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulIletisimId = table.Column<int>(type: "int", nullable: false),
                    KayitNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IletisimTuru = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    KonuIcerik = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GondericiAlici = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IletisimKanali = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SorumluBirimKisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IzlemeYontemi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIletisimDetaylari", x => x.OkulIletisimDetayId);
                    table.ForeignKey(
                        name: "FK_OkulIletisimDetaylari_OkulIletisimleri_OkulIletisimId",
                        column: x => x.OkulIletisimId,
                        principalTable: "OkulIletisimleri",
                        principalColumn: "OkulIletisimId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulIletisimDetaylari_OkulIletisimId",
                table: "OkulIletisimDetaylari",
                column: "OkulIletisimId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulIletisimleri_OkulId",
                table: "OkulIletisimleri",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulIletisimDetaylari");

            migrationBuilder.DropTable(
                name: "OkulIletisimleri");
        }
    }
}
