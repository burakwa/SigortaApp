using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SigortaApp.Migrations
{
    /// <inheritdoc />
    public partial class KurumProvizyonSaglikBeyani : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kurumlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    Tur = table.Column<int>(type: "INTEGER", nullable: false),
                    Sehir = table.Column<string>(type: "TEXT", nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", nullable: false),
                    IndirimOrani = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    SozlesmeBaslangic = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SozlesmeBitis = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Aktif = table.Column<bool>(type: "INTEGER", nullable: false),
                    Notlar = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kurumlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaglikBeyanlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: false),
                    BoyCm = table.Column<int>(type: "INTEGER", nullable: false),
                    KiloKg = table.Column<decimal>(type: "TEXT", precision: 6, scale: 2, nullable: false),
                    SigaraKullaniyor = table.Column<bool>(type: "INTEGER", nullable: false),
                    KronikHastalikVar = table.Column<bool>(type: "INTEGER", nullable: false),
                    DuzenliIlacKullaniyor = table.Column<bool>(type: "INTEGER", nullable: false),
                    GecirilmisAmeliyatVar = table.Column<bool>(type: "INTEGER", nullable: false),
                    AlerjiVar = table.Column<bool>(type: "INTEGER", nullable: false),
                    AileGecmisiVar = table.Column<bool>(type: "INTEGER", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: true),
                    GuncellemeTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaglikBeyanlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaglikBeyanlari_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Provizyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProvizyonNo = table.Column<string>(type: "TEXT", nullable: false),
                    PoliceId = table.Column<int>(type: "INTEGER", nullable: false),
                    PoliceTeminatiId = table.Column<int>(type: "INTEGER", nullable: false),
                    KurumId = table.Column<int>(type: "INTEGER", nullable: true),
                    TalepTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GecerlilikBitis = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TahminiTutar = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    OnaylananTutar = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Provizyonlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Provizyonlar_Kurumlar_KurumId",
                        column: x => x.KurumId,
                        principalTable: "Kurumlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Provizyonlar_PoliceTeminatlari_PoliceTeminatiId",
                        column: x => x.PoliceTeminatiId,
                        principalTable: "PoliceTeminatlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Provizyonlar_Policeler_PoliceId",
                        column: x => x.PoliceId,
                        principalTable: "Policeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Provizyonlar_KurumId",
                table: "Provizyonlar",
                column: "KurumId");

            migrationBuilder.CreateIndex(
                name: "IX_Provizyonlar_PoliceId",
                table: "Provizyonlar",
                column: "PoliceId");

            migrationBuilder.CreateIndex(
                name: "IX_Provizyonlar_PoliceTeminatiId",
                table: "Provizyonlar",
                column: "PoliceTeminatiId");

            migrationBuilder.CreateIndex(
                name: "IX_Provizyonlar_ProvizyonNo",
                table: "Provizyonlar",
                column: "ProvizyonNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaglikBeyanlari_MusteriId",
                table: "SaglikBeyanlari",
                column: "MusteriId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Provizyonlar");

            migrationBuilder.DropTable(
                name: "SaglikBeyanlari");

            migrationBuilder.DropTable(
                name: "Kurumlar");
        }
    }
}
