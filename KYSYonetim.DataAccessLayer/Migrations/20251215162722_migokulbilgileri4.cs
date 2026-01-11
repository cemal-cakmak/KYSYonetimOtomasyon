using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migokulbilgileri4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulDisPaydaslar",
                columns: table => new
                {
                    OkulDisPaydasId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDisPaydaslar", x => x.OkulDisPaydasId);
                    table.ForeignKey(
                        name: "FK_OkulDisPaydaslar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulFizikiYapilari",
                columns: table => new
                {
                    OkulFizikiYapiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    BinaSayisi = table.Column<int>(type: "int", nullable: true),
                    KatSayisi = table.Column<int>(type: "int", nullable: true),
                    SinifSayisi = table.Column<int>(type: "int", nullable: true),
                    YemekhaneVarMi = table.Column<bool>(type: "bit", nullable: true),
                    KantinVarMi = table.Column<bool>(type: "bit", nullable: true),
                    SporSalonuVarMi = table.Column<bool>(type: "bit", nullable: true),
                    OtoparkKapasitesi = table.Column<int>(type: "int", nullable: true),
                    BahceAlani = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    LaboratuvarSayisi = table.Column<int>(type: "int", nullable: true),
                    KutuphaneSayisi = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulFizikiYapilari", x => x.OkulFizikiYapiId);
                    table.ForeignKey(
                        name: "FK_OkulFizikiYapilari_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIcPaydaslar",
                columns: table => new
                {
                    OkulIcPaydasId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcPaydaslar", x => x.OkulIcPaydasId);
                    table.ForeignKey(
                        name: "FK_OkulIcPaydaslar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulİSGAlanlari",
                columns: table => new
                {
                    OkulİSGAlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulİSGAlanlari", x => x.OkulİSGAlanId);
                    table.ForeignKey(
                        name: "FK_OkulİSGAlanlari_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulPersonelBilgileri",
                columns: table => new
                {
                    OkulPersonelBilgisiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OgretmenSayisi = table.Column<int>(type: "int", nullable: true),
                    IdareciSayisi = table.Column<int>(type: "int", nullable: true),
                    HizmetliSayisi = table.Column<int>(type: "int", nullable: true),
                    MemurSayisi = table.Column<int>(type: "int", nullable: true),
                    GuvenlikGorevlisiSayisi = table.Column<int>(type: "int", nullable: true),
                    PsikologSayisi = table.Column<int>(type: "int", nullable: true),
                    RehberOgretmenSayisi = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulPersonelBilgileri", x => x.OkulPersonelBilgisiId);
                    table.ForeignKey(
                        name: "FK_OkulPersonelBilgileri_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulYasalSartlar",
                columns: table => new
                {
                    OkulYasalSartlarId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulYasalSartlar", x => x.OkulYasalSartlarId);
                    table.ForeignKey(
                        name: "FK_OkulYasalSartlar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulDisPaydasDetaylari",
                columns: table => new
                {
                    OkulDisPaydasDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulDisPaydasId = table.Column<int>(type: "int", nullable: false),
                    PaydasAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PaydasTipi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IletisimBilgisi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulDisPaydasDetaylari", x => x.OkulDisPaydasDetayId);
                    table.ForeignKey(
                        name: "FK_OkulDisPaydasDetaylari_OkulDisPaydaslar_OkulDisPaydasId",
                        column: x => x.OkulDisPaydasId,
                        principalTable: "OkulDisPaydaslar",
                        principalColumn: "OkulDisPaydasId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulIcPaydasDetaylari",
                columns: table => new
                {
                    OkulIcPaydasDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulIcPaydasId = table.Column<int>(type: "int", nullable: false),
                    PaydasAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PaydasTipi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulIcPaydasDetaylari", x => x.OkulIcPaydasDetayId);
                    table.ForeignKey(
                        name: "FK_OkulIcPaydasDetaylari_OkulIcPaydaslar_OkulIcPaydasId",
                        column: x => x.OkulIcPaydasId,
                        principalTable: "OkulIcPaydaslar",
                        principalColumn: "OkulIcPaydasId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulİSGAlanAcilDurumlar",
                columns: table => new
                {
                    OkulİSGAlanAcilDurumId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulİSGAlanId = table.Column<int>(type: "int", nullable: false),
                    AcilDurumAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    YapilacakIslemler = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IletisimBilgisi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulİSGAlanAcilDurumlar", x => x.OkulİSGAlanAcilDurumId);
                    table.ForeignKey(
                        name: "FK_OkulİSGAlanAcilDurumlar_OkulİSGAlanlari_OkulİSGAlanId",
                        column: x => x.OkulİSGAlanId,
                        principalTable: "OkulİSGAlanlari",
                        principalColumn: "OkulİSGAlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulİSGAlanIlkyardimcilar",
                columns: table => new
                {
                    OkulİSGAlanIlkyardimciId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulİSGAlanId = table.Column<int>(type: "int", nullable: false),
                    Adi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Soyadi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Unvani = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SertifikaNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SertifikaGecerlilikTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulİSGAlanIlkyardimcilar", x => x.OkulİSGAlanIlkyardimciId);
                    table.ForeignKey(
                        name: "FK_OkulİSGAlanIlkyardimcilar_OkulİSGAlanlari_OkulİSGAlanId",
                        column: x => x.OkulİSGAlanId,
                        principalTable: "OkulİSGAlanlari",
                        principalColumn: "OkulİSGAlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulİSGAlanRiskliAlanlar",
                columns: table => new
                {
                    OkulİSGAlanRiskliAlanId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulİSGAlanId = table.Column<int>(type: "int", nullable: false),
                    AlanAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RiskSeviyesi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AlinacakOnlemler = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulİSGAlanRiskliAlanlar", x => x.OkulİSGAlanRiskliAlanId);
                    table.ForeignKey(
                        name: "FK_OkulİSGAlanRiskliAlanlar_OkulİSGAlanlari_OkulİSGAlanId",
                        column: x => x.OkulİSGAlanId,
                        principalTable: "OkulİSGAlanlari",
                        principalColumn: "OkulİSGAlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OkulYasalSartlarDetaylari",
                columns: table => new
                {
                    OkulYasalSartlarDetayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OkulYasalSartlarId = table.Column<int>(type: "int", nullable: false),
                    MevzuatAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MevzuatNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GecerlilikTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MevzuatTipi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulYasalSartlarDetaylari", x => x.OkulYasalSartlarDetayId);
                    table.ForeignKey(
                        name: "FK_OkulYasalSartlarDetaylari_OkulYasalSartlar_OkulYasalSartlarId",
                        column: x => x.OkulYasalSartlarId,
                        principalTable: "OkulYasalSartlar",
                        principalColumn: "OkulYasalSartlarId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OkulDisPaydasDetaylari_OkulDisPaydasId",
                table: "OkulDisPaydasDetaylari",
                column: "OkulDisPaydasId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulDisPaydaslar_OkulId",
                table: "OkulDisPaydaslar",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulFizikiYapilari_OkulId",
                table: "OkulFizikiYapilari",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcPaydasDetaylari_OkulIcPaydasId",
                table: "OkulIcPaydasDetaylari",
                column: "OkulIcPaydasId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulIcPaydaslar_OkulId",
                table: "OkulIcPaydaslar",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulİSGAlanAcilDurumlar_OkulİSGAlanId",
                table: "OkulİSGAlanAcilDurumlar",
                column: "OkulİSGAlanId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulİSGAlanIlkyardimcilar_OkulİSGAlanId",
                table: "OkulİSGAlanIlkyardimcilar",
                column: "OkulİSGAlanId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulİSGAlanlari_OkulId",
                table: "OkulİSGAlanlari",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulİSGAlanRiskliAlanlar_OkulİSGAlanId",
                table: "OkulİSGAlanRiskliAlanlar",
                column: "OkulİSGAlanId");

            migrationBuilder.CreateIndex(
                name: "IX_OkulPersonelBilgileri_OkulId",
                table: "OkulPersonelBilgileri",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulYasalSartlar_OkulId",
                table: "OkulYasalSartlar",
                column: "OkulId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OkulYasalSartlarDetaylari_OkulYasalSartlarId",
                table: "OkulYasalSartlarDetaylari",
                column: "OkulYasalSartlarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulDisPaydasDetaylari");

            migrationBuilder.DropTable(
                name: "OkulFizikiYapilari");

            migrationBuilder.DropTable(
                name: "OkulIcPaydasDetaylari");

            migrationBuilder.DropTable(
                name: "OkulİSGAlanAcilDurumlar");

            migrationBuilder.DropTable(
                name: "OkulİSGAlanIlkyardimcilar");

            migrationBuilder.DropTable(
                name: "OkulİSGAlanRiskliAlanlar");

            migrationBuilder.DropTable(
                name: "OkulPersonelBilgileri");

            migrationBuilder.DropTable(
                name: "OkulYasalSartlarDetaylari");

            migrationBuilder.DropTable(
                name: "OkulDisPaydaslar");

            migrationBuilder.DropTable(
                name: "OkulIcPaydaslar");

            migrationBuilder.DropTable(
                name: "OkulİSGAlanlari");

            migrationBuilder.DropTable(
                name: "OkulYasalSartlar");
        }
    }
}
