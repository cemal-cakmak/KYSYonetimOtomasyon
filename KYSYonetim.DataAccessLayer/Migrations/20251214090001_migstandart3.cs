using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KYSYonetim.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migstandart3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DokumanSablonOkullar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SablonId = table.Column<int>(type: "int", nullable: false),
                    OkulId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DokumanSablonOkullar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DokumanSablonOkullar_DokumanSablonlari_SablonId",
                        column: x => x.SablonId,
                        principalTable: "DokumanSablonlari",
                        principalColumn: "SablonId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DokumanSablonOkullar_Okullar_OkulId",
                        column: x => x.OkulId,
                        principalTable: "Okullar",
                        principalColumn: "OkulId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DokumanSablonOkullar_OkulId",
                table: "DokumanSablonOkullar",
                column: "OkulId");

            migrationBuilder.CreateIndex(
                name: "IX_DokumanSablonOkullar_SablonId",
                table: "DokumanSablonOkullar",
                column: "SablonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DokumanSablonOkullar");
        }
    }
}
