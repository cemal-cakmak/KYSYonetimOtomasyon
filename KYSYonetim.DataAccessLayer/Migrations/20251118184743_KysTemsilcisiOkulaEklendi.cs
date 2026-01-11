using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class KysTemsilcisiOkulaEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KysTemsilcisi",
                table: "Dokumanlar");

            migrationBuilder.DropColumn(
                name: "OkulMuduru",
                table: "Dokumanlar");

            migrationBuilder.AddColumn<string>(
                name: "KysTemsilcisi",
                table: "Okullar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KysTemsilcisi",
                table: "Okullar");

            migrationBuilder.AddColumn<string>(
                name: "KysTemsilcisi",
                table: "Dokumanlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OkulMuduru",
                table: "Dokumanlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
