using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migotomatikalan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OTOMATIKALANLAR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OkulAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MudurAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MudurSoyadi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IlceAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Kaymakamlik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KurumKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OkulAdres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DokumanAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KYSTemsilcisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Tarih = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OTOMATIKALANLAR", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OTOMATIKALANLAR_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OTOMATIKALANLAR_OkulId",
                table: "OTOMATIKALANLAR",
                column: "OkulId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OTOMATIKALANLAR");
        }
    }
}
