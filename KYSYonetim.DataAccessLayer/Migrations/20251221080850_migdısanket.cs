using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migdısanket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulDisPaydasAnketler",
                columns: table => new
                {
                    OkulDisPaydasAnketId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDisPaydasAnketler", x => x.OkulDisPaydasAnketId);
                    table.ForeignKey(
                        name: "FK_OkulDisPaydasAnketler_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulDisPaydasAnketSorular",
                columns: table => new
                {
                    OkulDisPaydasAnketSoruId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulDisPaydasAnketId = table.Column<int>(type: "int", nullable: false),
                    SoruMetni = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDisPaydasAnketSorular", x => x.OkulDisPaydasAnketSoruId);
                    table.ForeignKey(
                        name: "FK_OkulDisPaydasAnketSorular_OkulDisPaydasAnketler_OkulDisPaydasAnketId",
                        column: x => x.OkulDisPaydasAnketId,
                        principalTable: "OkulDisPaydasAnketler",
                        principalColumn: "OkulDisPaydasAnketId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulDisPaydasAnketCevaplar",
                columns: table => new
                {
                    OkulDisPaydasAnketCevapId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulDisPaydasAnketSoruId = table.Column<int>(type: "int", nullable: false),
                    CevapDegeri = table.Column<int>(type: "int", nullable: false),
                    CevaplayanAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CevaplayanTipi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDisPaydasAnketCevaplar", x => x.OkulDisPaydasAnketCevapId);
                    table.ForeignKey(
                        name: "FK_OkulDisPaydasAnketCevaplar_OkulDisPaydasAnketSorular_OkulDisPaydasAnketSoruId",
                        column: x => x.OkulDisPaydasAnketSoruId,
                        principalTable: "OkulDisPaydasAnketSorular",
                        principalColumn: "OkulDisPaydasAnketSoruId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulDisPaydasAnketCevaplar_OkulDisPaydasAnketSoruId",
                table: "OkulDisPaydasAnketCevaplar",
                column: "OkulDisPaydasAnketSoruId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulDisPaydasAnketler_OkulId",
                table: "OkulDisPaydasAnketler",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulDisPaydasAnketSorular_OkulDisPaydasAnketId",
                table: "OkulDisPaydasAnketSorular",
                column: "OkulDisPaydasAnketId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulDisPaydasAnketCevaplar");

            migrationBuilder.DropTable(
                name: "OkulDisPaydasAnketSorular");

            migrationBuilder.DropTable(
                name: "OkulDisPaydasAnketler");
        }
    }
}
