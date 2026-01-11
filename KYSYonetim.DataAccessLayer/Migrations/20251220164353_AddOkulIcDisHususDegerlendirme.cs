using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddOkulIcDisHususDegerlendirme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulIcDisHususDegerlendirmeler",
                columns: table => new
                {
                    OkulIcDisHususDegerlendirmeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcDisHususDegerlendirmeler", x => x.OkulIcDisHususDegerlendirmeId);
                    table.ForeignKey(
                        name: "FK_OkulIcDisHususDegerlendirmeler_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIcDisHususDegerlendirmeDetaylari",
                columns: table => new
                {
                    OkulIcDisHususDegerlendirmeDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulIcDisHususDegerlendirmeId = table.Column<int>(type: "int", nullable: false),
                    PaydasAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PaydasTipi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Etkisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OnemDerecesi = table.Column<int>(type: "int", nullable: true),
                    RiskFirsat = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AlinacakAksiyon = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Sorumlu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IlgiliStandart = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcDisHususDegerlendirmeDetaylari", x => x.OkulIcDisHususDegerlendirmeDetayId);
                    table.ForeignKey(
                        name: "FK_OkulIcDisHususDegerlendirmeDetaylari_OkulIcDisHususDegerlendirmeler_OkulIcDisHususDegerlendirmeId",
                        column: x => x.OkulIcDisHususDegerlendirmeId,
                        principalTable: "OkulIcDisHususDegerlendirmeler",
                        principalColumn: "OkulIcDisHususDegerlendirmeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcDisHususDegerlendirmeDetaylari_OkulIcDisHususDegerlendirmeId",
                table: "OkulIcDisHususDegerlendirmeDetaylari",
                column: "OkulIcDisHususDegerlendirmeId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcDisHususDegerlendirmeler_OkulId",
                table: "OkulIcDisHususDegerlendirmeler",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulIcDisHususDegerlendirmeDetaylari");

            migrationBuilder.DropTable(
                name: "OkulIcDisHususDegerlendirmeler");
        }
    }
}
