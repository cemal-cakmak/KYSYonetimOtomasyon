using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddIlceAndKurumKoduToOkul : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IlceId",
                table: "Okullar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KurumKodu",
                table: "Okullar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Ilceler",
                columns: table => new
                {
                    IlceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IlceAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ilceler", x => x.IlceId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Okullar_IlceId",
                table: "Okullar",
                column: "IlceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Okullar_Ilceler_IlceId",
                table: "Okullar",
                column: "IlceId",
                principalTable: "Ilceler",
                principalColumn: "IlceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Okullar_Ilceler_IlceId",
                table: "Okullar");

            migrationBuilder.DropTable(
                name: "Ilceler");

            migrationBuilder.DropIndex(
                name: "IX_Okullar_IlceId",
                table: "Okullar");

            migrationBuilder.DropColumn(
                name: "IlceId",
                table: "Okullar");

            migrationBuilder.DropColumn(
                name: "KurumKodu",
                table: "Okullar");
        }
    }
}
