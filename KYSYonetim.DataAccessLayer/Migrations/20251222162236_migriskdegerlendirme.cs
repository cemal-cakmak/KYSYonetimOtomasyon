using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migriskdegerlendirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulRiskDegerlendirmeleri",
                columns: table => new
                {
                    OkulRiskDegerlendirmeId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulRiskDegerlendirmeleri", x => x.OkulRiskDegerlendirmeId);
                    table.ForeignKey(
                        name: "FK_OkulRiskDegerlendirmeleri_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulRiskDegerlendirmeDetaylari",
                columns: table => new
                {
                    OkulRiskDegerlendirmeDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulRiskDegerlendirmeId = table.Column<int>(type: "int", nullable: false),
                    RiskNo = table.Column<int>(type: "int", nullable: false),
                    BolumBirim = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TehlikeKaynagi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Tehlike = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TespitEdilenRisk = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Olasilik = table.Column<int>(type: "int", nullable: false),
                    Siddet = table.Column<int>(type: "int", nullable: false),
                    RiskPuani = table.Column<int>(type: "int", nullable: false),
                    AlinacakOnlemler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulRiskDegerlendirmeDetaylari", x => x.OkulRiskDegerlendirmeDetayId);
                    table.ForeignKey(
                        name: "FK_OkulRiskDegerlendirmeDetaylari_OkulRiskDegerlendirmeleri_OkulRiskDegerlendirmeId",
                        column: x => x.OkulRiskDegerlendirmeId,
                        principalTable: "OkulRiskDegerlendirmeleri",
                        principalColumn: "OkulRiskDegerlendirmeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulRiskDegerlendirmeDetaylari_OkulRiskDegerlendirmeId",
                table: "OkulRiskDegerlendirmeDetaylari",
                column: "OkulRiskDegerlendirmeId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulRiskDegerlendirmeleri_OkulId",
                table: "OkulRiskDegerlendirmeleri",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulRiskDegerlendirmeDetaylari");

            migrationBuilder.DropTable(
                name: "OkulRiskDegerlendirmeleri");
        }
    }
}
