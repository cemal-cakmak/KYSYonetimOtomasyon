using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migsablonetkisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Etkisi",
                table: "OkulIcPaydasDetaylari",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IlgiliStandart",
                table: "OkulIcPaydasDetaylari",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Etkisi",
                table: "OkulDisPaydasDetaylari",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IlgiliStandart",
                table: "OkulDisPaydasDetaylari",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Etkisi",
                table: "OkulIcPaydasDetaylari");

            migrationBuilder.DropColumn(
                name: "IlgiliStandart",
                table: "OkulIcPaydasDetaylari");

            migrationBuilder.DropColumn(
                name: "Etkisi",
                table: "OkulDisPaydasDetaylari");

            migrationBuilder.DropColumn(
                name: "IlgiliStandart",
                table: "OkulDisPaydasDetaylari");
        }
    }
}
