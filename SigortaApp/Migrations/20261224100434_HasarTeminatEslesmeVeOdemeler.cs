using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SigortaApp.Migrations
{
    /// <inheritdoc />
    public partial class HasarTeminatEslesmeVeOdemeler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PoliceTeminatiId",
                table: "Hasarlar",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PoliceId = table.Column<int>(type: "INTEGER", nullable: false),
                    TaksitNo = table.Column<int>(type: "INTEGER", nullable: false),
                    VadeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Tutar = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    OdendiMi = table.Column<bool>(type: "INTEGER", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Policeler_PoliceId",
                        column: x => x.PoliceId,
                        principalTable: "Policeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hasarlar_PoliceTeminatiId",
                table: "Hasarlar",
                column: "PoliceTeminatiId");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_PoliceId_TaksitNo",
                table: "Odemeler",
                columns: new[] { "PoliceId", "TaksitNo" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Hasarlar_PoliceTeminatlari_PoliceTeminatiId",
                table: "Hasarlar",
                column: "PoliceTeminatiId",
                principalTable: "PoliceTeminatlari",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hasarlar_PoliceTeminatlari_PoliceTeminatiId",
                table: "Hasarlar");

            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DropIndex(
                name: "IX_Hasarlar_PoliceTeminatiId",
                table: "Hasarlar");

            migrationBuilder.DropColumn(
                name: "PoliceTeminatiId",
                table: "Hasarlar");
        }
    }
}
