using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migekipmanenvanteri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulEkipmanEnvanterleri",
                columns: table => new
                {
                    OkulEkipmanEnvanteriId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulEkipmanEnvanterleri", x => x.OkulEkipmanEnvanteriId);
                    table.ForeignKey(
                        name: "FK_OkulEkipmanEnvanterleri_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulEkipmanEnvanteriDetaylari",
                columns: table => new
                {
                    OkulEkipmanEnvanteriDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulEkipmanEnvanteriId = table.Column<int>(type: "int", nullable: false),
                    EnvanterNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EkipmanDonanimAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MarkaModel = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Adet = table.Column<int>(type: "int", nullable: true),
                    KullanimYeri = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SorumluBirimKisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BakimPeriyodu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SonBakimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulEkipmanEnvanteriDetaylari", x => x.OkulEkipmanEnvanteriDetayId);
                    table.ForeignKey(
                        name: "FK_OkulEkipmanEnvanteriDetaylari_OkulEkipmanEnvanterleri_OkulEkipmanEnvanteriId",
                        column: x => x.OkulEkipmanEnvanteriId,
                        principalTable: "OkulEkipmanEnvanterleri",
                        principalColumn: "OkulEkipmanEnvanteriId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulEkipmanEnvanteriDetaylari_OkulEkipmanEnvanteriId",
                table: "OkulEkipmanEnvanteriDetaylari",
                column: "OkulEkipmanEnvanteriId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulEkipmanEnvanterleri_OkulId",
                table: "OkulEkipmanEnvanterleri",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulEkipmanEnvanteriDetaylari");

            migrationBuilder.DropTable(
                name: "OkulEkipmanEnvanterleri");
        }
    }
}
