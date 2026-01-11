using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migdegisklikdegerlendirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulDegisiklikDegerlendirmeleri",
                columns: table => new
                {
                    OkulDegisiklikDegerlendirmeId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulDegisiklikDegerlendirmeleri", x => x.OkulDegisiklikDegerlendirmeId);
                    table.ForeignKey(
                        name: "FK_OkulDegisiklikDegerlendirmeleri_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulDegisiklikDegerlendirmeDetaylari",
                columns: table => new
                {
                    OkulDegisiklikDegerlendirmeDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulDegisiklikDegerlendirmeId = table.Column<int>(type: "int", nullable: false),
                    TalepTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DegerlendirmeKriterleri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RiskFirsatAnalizi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OnayDurumu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SorumluKisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UygulamaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IzlemeSonucu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDegisiklikDegerlendirmeDetaylari", x => x.OkulDegisiklikDegerlendirmeDetayId);
                    table.ForeignKey(
                        name: "FK_OkulDegisiklikDegerlendirmeDetaylari_OkulDegisiklikDegerlendirmeleri_OkulDegisiklikDegerlendirmeId",
                        column: x => x.OkulDegisiklikDegerlendirmeId,
                        principalTable: "OkulDegisiklikDegerlendirmeleri",
                        principalColumn: "OkulDegisiklikDegerlendirmeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulDegisiklikDegerlendirmeDetaylari_OkulDegisiklikDegerlendirmeId",
                table: "OkulDegisiklikDegerlendirmeDetaylari",
                column: "OkulDegisiklikDegerlendirmeId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulDegisiklikDegerlendirmeleri_OkulId",
                table: "OkulDegisiklikDegerlendirmeleri",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulDegisiklikDegerlendirmeDetaylari");

            migrationBuilder.DropTable(
                name: "OkulDegisiklikDegerlendirmeleri");
        }
    }
}
