using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migictetkik : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IcTetkikBelgeleri",
                columns: table => new
                {
                    BelgeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BelgeAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcTetkikBelgeleri", x => x.BelgeId);
                });

            migrationBuilder.CreateTable(
                name: "IcTetkikGorevlileri",
                columns: table => new
                {
                    IcTetkikGorevlisiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Soyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Unvan = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcTetkikGorevlileri", x => x.IcTetkikGorevlisiId);
                    table.ForeignKey(
                        name: "FK_IcTetkikGorevlileri_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IcTetkikGorevlisiAtamalari",
                columns: table => new
                {
                    AtamaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    IcTetkikGorevlisiId = table.Column<int>(type: "int", nullable: false),
                    AtamaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AtayanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcTetkikGorevlisiAtamalari", x => x.AtamaId);
                    table.ForeignKey(
                        name: "FK_IcTetkikGorevlisiAtamalari_IcTetkikGorevlileri_IcTetkikGorevlisiId",
                        column: x => x.IcTetkikGorevlisiId,
                        principalTable: "IcTetkikGorevlileri",
                        principalColumn: "IcTetkikGorevlisiId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IcTetkikGorevlisiAtamalari_Kullanicilar_AtayanKullaniciId",
                        column: x => x.AtayanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_IcTetkikGorevlisiAtamalari_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IcTetkikGorevlisiBelgeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IcTetkikGorevlisiId = table.Column<int>(type: "int", nullable: false),
                    BelgeId = table.Column<int>(type: "int", nullable: false),
                    BelgeNo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BelgeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BelgeVerenKurum = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IcTetkikGorevlisiBelgeleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IcTetkikGorevlisiBelgeleri_IcTetkikBelgeleri_BelgeId",
                        column: x => x.BelgeId,
                        principalTable: "IcTetkikBelgeleri",
                        principalColumn: "BelgeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IcTetkikGorevlisiBelgeleri_IcTetkikGorevlileri_IcTetkikGorevlisiId",
                        column: x => x.IcTetkikGorevlisiId,
                        principalTable: "IcTetkikGorevlileri",
                        principalColumn: "IcTetkikGorevlisiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_IcTetkikGorevlileri_KullaniciId",
                table: "IcTetkikGorevlileri",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_IcTetkikGorevlisiAtamalari_AtayanKullaniciId",
                table: "IcTetkikGorevlisiAtamalari",
                column: "AtayanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_IcTetkikGorevlisiAtamalari_IcTetkikGorevlisiId",
                table: "IcTetkikGorevlisiAtamalari",
                column: "IcTetkikGorevlisiId");

            migrationBuilder.CreateIndex(
                name: "IX_IcTetkikGorevlisiAtamalari_OkulId",
                table: "IcTetkikGorevlisiAtamalari",
                column: "OkulId");

            migrationBuilder.CreateIndex(
                name: "IX_IcTetkikGorevlisiBelgeleri_BelgeId",
                table: "IcTetkikGorevlisiBelgeleri",
                column: "BelgeId");

            migrationBuilder.CreateIndex(
                name: "IX_IcTetkikGorevlisiBelgeleri_IcTetkikGorevlisiId",
                table: "IcTetkikGorevlisiBelgeleri",
                column: "IcTetkikGorevlisiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IcTetkikGorevlisiAtamalari");

            migrationBuilder.DropTable(
                name: "IcTetkikGorevlisiBelgeleri");

            migrationBuilder.DropTable(
                name: "IcTetkikBelgeleri");

            migrationBuilder.DropTable(
                name: "IcTetkikGorevlileri");
        }
    }
}
