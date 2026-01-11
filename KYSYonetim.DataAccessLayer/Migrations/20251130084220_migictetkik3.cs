using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migictetkik3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SifreHash",
                table: "IcTetkikGorevlileri",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DokumanDegerlendirmeleri",
                columns: table => new
                {
                    DegerlendirmeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DokumanId = table.Column<int>(type: "int", nullable: false),
                    IcTetkikGorevlisiId = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(MAX)", nullable: true),
                    DuzeltmeNotlari = table.Column<string>(type: "nvarchar(MAX)", nullable: true),
                    IncelemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OnayTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RedTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DokumanDegerlendirmeleri", x => x.DegerlendirmeId);
                    table.ForeignKey(
                        name: "FK_DokumanDegerlendirmeleri_Dokumanlar_DokumanId",
                        column: x => x.DokumanId,
                        principalTable: "Dokumanlar",
                        principalColumn: "DokumanId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DokumanDegerlendirmeleri_IcTetkikGorevlileri_IcTetkikGorevlisiId",
                        column: x => x.IcTetkikGorevlisiId,
                        principalTable: "IcTetkikGorevlileri",
                        principalColumn: "IcTetkikGorevlisiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DokumanDegerlendirmeleri_DokumanId",
                table: "DokumanDegerlendirmeleri",
                column: "DokumanId");

            migrationBuilder.CreateIndex(
                name: "IX_DokumanDegerlendirmeleri_IcTetkikGorevlisiId",
                table: "DokumanDegerlendirmeleri",
                column: "IcTetkikGorevlisiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DokumanDegerlendirmeleri");

            migrationBuilder.DropColumn(
                name: "SifreHash",
                table: "IcTetkikGorevlileri");
        }
    }
}
