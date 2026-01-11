using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migıcdısizleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulIcDisHususIzlemeler",
                columns: table => new
                {
                    OkulIcDisHususIzlemeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcDisHususIzlemeler", x => x.OkulIcDisHususIzlemeId);
                    table.ForeignKey(
                        name: "FK_OkulIcDisHususIzlemeler_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIcDisHususIzlemeDetaylari",
                columns: table => new
                {
                    OkulIcDisHususIzlemeDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulIcDisHususIzlemeId = table.Column<int>(type: "int", nullable: false),
                    PaydasAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PaydasTipi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IzlemeYontemi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    GozdenGecirmeSikligi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Sorumlu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IlgiliStandartlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcDisHususIzlemeDetaylari", x => x.OkulIcDisHususIzlemeDetayId);
                    table.ForeignKey(
                        name: "FK_OkulIcDisHususIzlemeDetaylari_OkulIcDisHususIzlemeler_OkulIcDisHususIzlemeId",
                        column: x => x.OkulIcDisHususIzlemeId,
                        principalTable: "OkulIcDisHususIzlemeler",
                        principalColumn: "OkulIcDisHususIzlemeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcDisHususIzlemeDetaylari_OkulIcDisHususIzlemeId",
                table: "OkulIcDisHususIzlemeDetaylari",
                column: "OkulIcDisHususIzlemeId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcDisHususIzlemeler_OkulId",
                table: "OkulIcDisHususIzlemeler",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulIcDisHususIzlemeDetaylari");

            migrationBuilder.DropTable(
                name: "OkulIcDisHususIzlemeler");
        }
    }
}
