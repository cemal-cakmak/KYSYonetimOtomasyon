using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migyenozellk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mesajlar_Kullanicilar_AliciId",
                table: "Mesajlar");

            migrationBuilder.DropForeignKey(
                name: "FK_Mesajlar_Kullanicilar_GondericiId",
                table: "Mesajlar");

            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Kullanicilar",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AvatarYolu",
                table: "Kullanicilar",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GuncellemeTarihi",
                table: "Kullanicilar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Hakkinda",
                table: "Kullanicilar",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Kullanicilar",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Unvan",
                table: "Kullanicilar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Mesajlar_Kullanicilar_AliciId",
                table: "Mesajlar",
                column: "AliciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Mesajlar_Kullanicilar_GondericiId",
                table: "Mesajlar",
                column: "GondericiId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Mesajlar_Kullanicilar_AliciId",
                table: "Mesajlar");

            migrationBuilder.DropForeignKey(
                name: "FK_Mesajlar_Kullanicilar_GondericiId",
                table: "Mesajlar");

            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "AvatarYolu",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "GuncellemeTarihi",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "Hakkinda",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Kullanicilar");

            migrationBuilder.DropColumn(
                name: "Unvan",
                table: "Kullanicilar");

            migrationBuilder.AddForeignKey(
                name: "FK_Mesajlar_Kullanicilar_AliciId",
                table: "Mesajlar",
                column: "AliciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Mesajlar_Kullanicilar_GondericiId",
                table: "Mesajlar",
                column: "GondericiId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
