using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migokulicanket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulIcPaydasAnketler",
                columns: table => new
                {
                    OkulIcPaydasAnketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcPaydasAnketler", x => x.OkulIcPaydasAnketId);
                    table.ForeignKey(
                        name: "FK_OkulIcPaydasAnketler_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIcPaydasAnketSorular",
                columns: table => new
                {
                    OkulIcPaydasAnketSoruId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulIcPaydasAnketId = table.Column<int>(type: "int", nullable: false),
                    SoruMetni = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcPaydasAnketSorular", x => x.OkulIcPaydasAnketSoruId);
                    table.ForeignKey(
                        name: "FK_OkulIcPaydasAnketSorular_OkulIcPaydasAnketler_OkulIcPaydasAnketId",
                        column: x => x.OkulIcPaydasAnketId,
                        principalTable: "OkulIcPaydasAnketler",
                        principalColumn: "OkulIcPaydasAnketId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIcPaydasAnketCevaplar",
                columns: table => new
                {
                    OkulIcPaydasAnketCevapId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulIcPaydasAnketSoruId = table.Column<int>(type: "int", nullable: false),
                    CevapDegeri = table.Column<int>(type: "int", nullable: false),
                    CevaplayanAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CevaplayanTipi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcPaydasAnketCevaplar", x => x.OkulIcPaydasAnketCevapId);
                    table.ForeignKey(
                        name: "FK_OkulIcPaydasAnketCevaplar_OkulIcPaydasAnketSorular_OkulIcPaydasAnketSoruId",
                        column: x => x.OkulIcPaydasAnketSoruId,
                        principalTable: "OkulIcPaydasAnketSorular",
                        principalColumn: "OkulIcPaydasAnketSoruId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcPaydasAnketCevaplar_OkulIcPaydasAnketSoruId",
                table: "OkulIcPaydasAnketCevaplar",
                column: "OkulIcPaydasAnketSoruId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcPaydasAnketler_OkulId",
                table: "OkulIcPaydasAnketler",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcPaydasAnketSorular_OkulIcPaydasAnketId",
                table: "OkulIcPaydasAnketSorular",
                column: "OkulIcPaydasAnketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulIcPaydasAnketCevaplar");

            migrationBuilder.DropTable(
                name: "OkulIcPaydasAnketSorular");

            migrationBuilder.DropTable(
                name: "OkulIcPaydasAnketler");
        }
    }
}
