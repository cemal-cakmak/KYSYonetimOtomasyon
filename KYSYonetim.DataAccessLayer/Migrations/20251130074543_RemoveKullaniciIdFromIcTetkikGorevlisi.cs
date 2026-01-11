using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class RemoveKullaniciIdFromIcTetkikGorevlisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IcTetkikGorevlileri_Kullanicilar_KullaniciId",
                table: "IcTetkikGorevlileri");

            migrationBuilder.DropIndex(
                name: "IX_IcTetkikGorevlileri_KullaniciId",
                table: "IcTetkikGorevlileri");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "IcTetkikGorevlileri");

            migrationBuilder.AlterColumn<string>(
                name: "Soyad",
                table: "IcTetkikGorevlileri",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "IcTetkikGorevlileri",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "IcTetkikGorevlileri",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Soyad",
                table: "IcTetkikGorevlileri",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "IcTetkikGorevlileri",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Ad",
                table: "IcTetkikGorevlileri",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<int>(
                name: "KullaniciId",
                table: "IcTetkikGorevlileri",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_IcTetkikGorevlileri_KullaniciId",
                table: "IcTetkikGorevlileri",
                column: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_IcTetkikGorevlileri_Kullanicilar_KullaniciId",
                table: "IcTetkikGorevlileri",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
