using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migegitimihtiyac : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulEgitimIhtiyaclari",
                columns: table => new
                {
                    OkulEgitimIhtiyacId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulEgitimIhtiyaclari", x => x.OkulEgitimIhtiyacId);
                    table.ForeignKey(
                        name: "FK_OkulEgitimIhtiyaclari_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulEgitimIhtiyacDetaylari",
                columns: table => new
                {
                    OkulEgitimIhtiyacDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulEgitimIhtiyacId = table.Column<int>(type: "int", nullable: false),
                    EgitimKitlesi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    GorevTanimi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AlinacakEgitim = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EgitimTuru = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Oncelik = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SorumluKisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulEgitimIhtiyacDetaylari", x => x.OkulEgitimIhtiyacDetayId);
                    table.ForeignKey(
                        name: "FK_OkulEgitimIhtiyacDetaylari_OkulEgitimIhtiyaclari_OkulEgitimIhtiyacId",
                        column: x => x.OkulEgitimIhtiyacId,
                        principalTable: "OkulEgitimIhtiyaclari",
                        principalColumn: "OkulEgitimIhtiyacId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulEgitimIhtiyacDetaylari_OkulEgitimIhtiyacId",
                table: "OkulEgitimIhtiyacDetaylari",
                column: "OkulEgitimIhtiyacId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulEgitimIhtiyaclari_OkulId",
                table: "OkulEgitimIhtiyaclari",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulEgitimIhtiyacDetaylari");

            migrationBuilder.DropTable(
                name: "OkulEgitimIhtiyaclari");
        }
    }
}
