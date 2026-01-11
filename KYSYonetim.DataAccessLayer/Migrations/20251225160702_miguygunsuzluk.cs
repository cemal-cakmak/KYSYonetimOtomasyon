using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class miguygunsuzluk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulUygunsuzluklar",
                columns: table => new
                {
                    OkulUygunsuzlukId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulUygunsuzluklar", x => x.OkulUygunsuzlukId);
                    table.ForeignKey(
                        name: "FK_OkulUygunsuzluklar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulUygunsuzlukDetaylari",
                columns: table => new
                {
                    OkulUygunsuzlukDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulUygunsuzlukId = table.Column<int>(type: "int", nullable: false),
                    FormNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UygunsuzlukTanimi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TespitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TespitEden = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    KokNedenAnalizi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DuzelticiFaaliyetler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SorumluBirimKisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TamamlanmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EtkinlikKontrolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulUygunsuzlukDetaylari", x => x.OkulUygunsuzlukDetayId);
                    table.ForeignKey(
                        name: "FK_OkulUygunsuzlukDetaylari_OkulUygunsuzluklar_OkulUygunsuzlukId",
                        column: x => x.OkulUygunsuzlukId,
                        principalTable: "OkulUygunsuzluklar",
                        principalColumn: "OkulUygunsuzlukId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulUygunsuzlukDetaylari_OkulUygunsuzlukId",
                table: "OkulUygunsuzlukDetaylari",
                column: "OkulUygunsuzlukId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulUygunsuzluklar_OkulId",
                table: "OkulUygunsuzluklar",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulUygunsuzlukDetaylari");

            migrationBuilder.DropTable(
                name: "OkulUygunsuzluklar");
        }
    }
}
