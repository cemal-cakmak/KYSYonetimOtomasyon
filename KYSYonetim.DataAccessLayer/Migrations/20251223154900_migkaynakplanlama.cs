using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migkaynakplanlama : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulKaynakPlanlamalari",
                columns: table => new
                {
                    OkulKaynakPlanlamaId = table.Column<int>(type: "int", nullable: false)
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
                    table.PrimaryKey("PK_OkulKaynakPlanlamalari", x => x.OkulKaynakPlanlamaId);
                    table.ForeignKey(
                        name: "FK_OkulKaynakPlanlamalari_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulKaynakPlanlamaDetaylari",
                columns: table => new
                {
                    OkulKaynakPlanlamaDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulKaynakPlanlamaId = table.Column<int>(type: "int", nullable: false),
                    KaynakTuru = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IhtiyacTanimi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Sorumlu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IzlemeYontemi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulKaynakPlanlamaDetaylari", x => x.OkulKaynakPlanlamaDetayId);
                    table.ForeignKey(
                        name: "FK_OkulKaynakPlanlamaDetaylari_OkulKaynakPlanlamalari_OkulKaynakPlanlamaId",
                        column: x => x.OkulKaynakPlanlamaId,
                        principalTable: "OkulKaynakPlanlamalari",
                        principalColumn: "OkulKaynakPlanlamaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulKaynakPlanlamaDetaylari_OkulKaynakPlanlamaId",
                table: "OkulKaynakPlanlamaDetaylari",
                column: "OkulKaynakPlanlamaId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulKaynakPlanlamalari_OkulId",
                table: "OkulKaynakPlanlamalari",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulKaynakPlanlamaDetaylari");

            migrationBuilder.DropTable(
                name: "OkulKaynakPlanlamalari");
        }
    }
}
