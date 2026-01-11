using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migstanadtdelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dokumanlar_StandartMaddeler_StandartMaddeId",
                table: "Dokumanlar");

            migrationBuilder.DropTable(
                name: "StandartMaddeler");

            migrationBuilder.DropTable(
                name: "Standartlar");

            migrationBuilder.DropIndex(
                name: "IX_Dokumanlar_StandartMaddeId",
                table: "Dokumanlar");

            migrationBuilder.DropColumn(
                name: "StandartMaddeId",
                table: "Dokumanlar");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StandartMaddeId",
                table: "Dokumanlar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Standartlar",
                columns: table => new
                {
                    StandartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    StandartAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StandartKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Standartlar", x => x.StandartId);
                });

            migrationBuilder.CreateTable(
                name: "StandartMaddeler",
                columns: table => new
                {
                    StandartMaddeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StandartId = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    MaddeBasligi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MaddeNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StandartMaddeler", x => x.StandartMaddeId);
                    table.ForeignKey(
                        name: "FK_StandartMaddeler_Standartlar_StandartId",
                        column: x => x.StandartId,
                        principalTable: "Standartlar",
                        principalColumn: "StandartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dokumanlar_StandartMaddeId",
                table: "Dokumanlar",
                column: "StandartMaddeId");

            migrationBuilder.CreateIndex(
                name: "IX_StandartMaddeler_StandartId",
                table: "StandartMaddeler",
                column: "StandartId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dokumanlar_StandartMaddeler_StandartMaddeId",
                table: "Dokumanlar",
                column: "StandartMaddeId",
                principalTable: "StandartMaddeler",
                principalColumn: "StandartMaddeId");
        }
    }
}
