using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KlasorYapilari",
                columns: table => new
                {
                    KlasorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KlasorAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    UstKlasorId = table.Column<int>(type: "int", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlasorYapilari", x => x.KlasorId);
                    table.ForeignKey(
                        name: "FK_KlasorYapilari_KlasorYapilari_UstKlasorId",
                        column: x => x.UstKlasorId,
                        principalTable: "KlasorYapilari",
                        principalColumn: "KlasorId");
                });

            migrationBuilder.CreateTable(
                name: "Okullar",
                columns: table => new
                {
                    OkulId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CalisanSayisi = table.Column<int>(type: "int", nullable: true),
                    MudurAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MudurSoyadi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Durum = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Okullar", x => x.OkulId);
                });

            migrationBuilder.CreateTable(
                name: "Sablonlar",
                columns: table => new
                {
                    SablonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SablonAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SablonDosyaYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SablonTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sablonlar", x => x.SablonId);
                });

            migrationBuilder.CreateTable(
                name: "Sorular",
                columns: table => new
                {
                    SoruId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoruMetni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SoruTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ZorunluMu = table.Column<bool>(type: "bit", nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sorular", x => x.SoruId);
                });

            migrationBuilder.CreateTable(
                name: "Basvurular",
                columns: table => new
                {
                    BasvuruId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    BasvuruNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BasvuruTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basvurular", x => x.BasvuruId);
                    table.ForeignKey(
                        name: "FK_Basvurular_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DinamikAlanlar",
                columns: table => new
                {
                    DinamikAlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SablonId = table.Column<int>(type: "int", nullable: false),
                    AlanAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AlanTipi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinamikAlanlar", x => x.DinamikAlanId);
                    table.ForeignKey(
                        name: "FK_DinamikAlanlar_Sablonlar_SablonId",
                        column: x => x.SablonId,
                        principalTable: "Sablonlar",
                        principalColumn: "SablonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cevaplar",
                columns: table => new
                {
                    CevapId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    SoruId = table.Column<int>(type: "int", nullable: false),
                    CevapMetni = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cevaplar", x => x.CevapId);
                    table.ForeignKey(
                        name: "FK_Cevaplar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cevaplar_Sorular_SoruId",
                        column: x => x.SoruId,
                        principalTable: "Sorular",
                        principalColumn: "SoruId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BasvuruDurumLoglar",
                columns: table => new
                {
                    LogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BasvuruId = table.Column<int>(type: "int", nullable: false),
                    EskiDurum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    YeniDurum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DegisiklikTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Kullanici = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BasvuruDurumLoglar", x => x.LogId);
                    table.ForeignKey(
                        name: "FK_BasvuruDurumLoglar_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "BasvuruId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OlusturulanDokumanlar",
                columns: table => new
                {
                    DokumanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BasvuruId = table.Column<int>(type: "int", nullable: false),
                    SablonId = table.Column<int>(type: "int", nullable: false),
                    DosyaAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DosyaYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KlasorYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OlusturulanDokumanlar", x => x.DokumanId);
                    table.ForeignKey(
                        name: "FK_OlusturulanDokumanlar_Basvurular_BasvuruId",
                        column: x => x.BasvuruId,
                        principalTable: "Basvurular",
                        principalColumn: "BasvuruId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OlusturulanDokumanlar_Sablonlar_SablonId",
                        column: x => x.SablonId,
                        principalTable: "Sablonlar",
                        principalColumn: "SablonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BasvuruDurumLoglar_BasvuruId",
                table: "BasvuruDurumLoglar",
                column: "BasvuruId");

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_OkulId",
                table: "Basvurular",
                column: "OkulId");

            migrationBuilder.CreateIndex(
                name: "IX_Cevaplar_OkulId",
                table: "Cevaplar",
                column: "OkulId");

            migrationBuilder.CreateIndex(
                name: "IX_Cevaplar_SoruId",
                table: "Cevaplar",
                column: "SoruId");

            migrationBuilder.CreateIndex(
                name: "IX_DinamikAlanlar_SablonId",
                table: "DinamikAlanlar",
                column: "SablonId");

            migrationBuilder.CreateIndex(
                name: "IX_KlasorYapilari_UstKlasorId",
                table: "KlasorYapilari",
                column: "UstKlasorId");

            migrationBuilder.CreateIndex(
                name: "IX_OlusturulanDokumanlar_BasvuruId",
                table: "OlusturulanDokumanlar",
                column: "BasvuruId");

            migrationBuilder.CreateIndex(
                name: "IX_OlusturulanDokumanlar_SablonId",
                table: "OlusturulanDokumanlar",
                column: "SablonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BasvuruDurumLoglar");

            migrationBuilder.DropTable(
                name: "Cevaplar");

            migrationBuilder.DropTable(
                name: "DinamikAlanlar");

            migrationBuilder.DropTable(
                name: "KlasorYapilari");

            migrationBuilder.DropTable(
                name: "OlusturulanDokumanlar");

            migrationBuilder.DropTable(
                name: "Sorular");

            migrationBuilder.DropTable(
                name: "Basvurular");

            migrationBuilder.DropTable(
                name: "Sablonlar");

            migrationBuilder.DropTable(
                name: "Okullar");
        }
    }
}
