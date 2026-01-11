using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migilgilitarafanketi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulIlgiliTarafAnalizleri",
                columns: table => new
                {
                    OkulIlgiliTarafAnaliziId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIlgiliTarafAnalizleri", x => x.OkulIlgiliTarafAnaliziId);
                    table.ForeignKey(
                        name: "FK_OkulIlgiliTarafAnalizleri_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIlgiliTarafAnaliziDetaylari",
                columns: table => new
                {
                    OkulIlgiliTarafAnaliziDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulIlgiliTarafAnaliziId = table.Column<int>(type: "int", nullable: false),
                    IlgiliTaraf = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Beklentiler = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Etkisi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IzlemeYontemi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Siklik = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Sorumlu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IlgiliStandartlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIlgiliTarafAnaliziDetaylari", x => x.OkulIlgiliTarafAnaliziDetayId);
                    table.ForeignKey(
                        name: "FK_OkulIlgiliTarafAnaliziDetaylari_OkulIlgiliTarafAnalizleri_OkulIlgiliTarafAnaliziId",
                        column: x => x.OkulIlgiliTarafAnaliziId,
                        principalTable: "OkulIlgiliTarafAnalizleri",
                        principalColumn: "OkulIlgiliTarafAnaliziId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulIlgiliTarafAnaliziDetaylari_OkulIlgiliTarafAnaliziId",
                table: "OkulIlgiliTarafAnaliziDetaylari",
                column: "OkulIlgiliTarafAnaliziId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulIlgiliTarafAnalizleri_OkulId",
                table: "OkulIlgiliTarafAnalizleri",
                column: "OkulId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulIlgiliTarafAnaliziDetaylari");

            migrationBuilder.DropTable(
                name: "OkulIlgiliTarafAnalizleri");
        }
    }
}
