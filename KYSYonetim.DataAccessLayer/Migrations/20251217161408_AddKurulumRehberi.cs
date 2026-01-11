using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddKurulumRehberi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KurulumRehberi",
                columns: table => new
                {
                    KurulumRehberiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AltAciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HeroIcerik = table.Column<string>(type: "ntext", nullable: true),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KurulumRehberi", x => x.KurulumRehberiId);
                });

            migrationBuilder.CreateTable(
                name: "KurulumRehberiAdimlar",
                columns: table => new
                {
                    KurulumRehberiAdimId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KurulumRehberiId = table.Column<int>(type: "int", nullable: false),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Icerik = table.Column<string>(type: "ntext", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Renk = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TamamlanmaKurallari = table.Column<string>(type: "ntext", nullable: true),
                    Sira = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KurulumRehberiAdimlar", x => x.KurulumRehberiAdimId);
                    table.ForeignKey(
                        name: "FK_KurulumRehberiAdimlar_KurulumRehberi_KurulumRehberiId",
                        column: x => x.KurulumRehberiId,
                        principalTable: "KurulumRehberi",
                        principalColumn: "KurulumRehberiId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KurulumRehberiAdimlar_KurulumRehberiId",
                table: "KurulumRehberiAdimlar",
                column: "KurulumRehberiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KurulumRehberiAdimlar");

            migrationBuilder.DropTable(
                name: "KurulumRehberi");
        }
    }
}
