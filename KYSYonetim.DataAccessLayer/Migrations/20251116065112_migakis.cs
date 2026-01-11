using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migakis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "Dokumanlar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "OnayTarihi",
                table: "Dokumanlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OnaylayanKullaniciId",
                table: "Dokumanlar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "YayinaAlinmaTarihi",
                table: "Dokumanlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DokumanOnayGecmisleri",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DokumanId = table.Column<int>(type: "int", nullable: false),
                    EskiDurum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    YeniDurum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DegisiklikTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IslemTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DokumanOnayGecmisleri", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_DokumanOnayGecmisleri_Dokumanlar_DokumanId",
                        column: x => x.DokumanId,
                        principalTable: "Dokumanlar",
                        principalColumn: "DokumanId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DokumanOnayGecmisleri_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dokumanlar_OnaylayanKullaniciId",
                table: "Dokumanlar",
                column: "OnaylayanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DokumanOnayGecmisleri_DokumanId",
                table: "DokumanOnayGecmisleri",
                column: "DokumanId");

            migrationBuilder.CreateIndex(
                name: "IX_DokumanOnayGecmisleri_KullaniciId",
                table: "DokumanOnayGecmisleri",
                column: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dokumanlar_Kullanicilar_OnaylayanKullaniciId",
                table: "Dokumanlar",
                column: "OnaylayanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dokumanlar_Kullanicilar_OnaylayanKullaniciId",
                table: "Dokumanlar");

            migrationBuilder.DropTable(
                name: "DokumanOnayGecmisleri");

            migrationBuilder.DropIndex(
                name: "IX_Dokumanlar_OnaylayanKullaniciId",
                table: "Dokumanlar");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Dokumanlar");

            migrationBuilder.DropColumn(
                name: "OnayTarihi",
                table: "Dokumanlar");

            migrationBuilder.DropColumn(
                name: "OnaylayanKullaniciId",
                table: "Dokumanlar");

            migrationBuilder.DropColumn(
                name: "YayinaAlinmaTarihi",
                table: "Dokumanlar");
        }
    }
}
