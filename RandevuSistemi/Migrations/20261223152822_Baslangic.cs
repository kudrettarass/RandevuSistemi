using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class Baslangic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", nullable: false),
                    SureDakika = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Uzmanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", nullable: false),
                    Unvan = table.Column<string>(type: "TEXT", nullable: false),
                    Alan = table.Column<string>(type: "TEXT", nullable: false),
                    BaslangicSaati = table.Column<int>(type: "INTEGER", nullable: false),
                    BitisSaati = table.Column<int>(type: "INTEGER", nullable: false),
                    OgleArasiBaslangic = table.Column<int>(type: "INTEGER", nullable: false),
                    OgleArasiBitis = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uzmanlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kod = table.Column<string>(type: "TEXT", nullable: false),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", nullable: false),
                    Not = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    UzmanId = table.Column<int>(type: "INTEGER", nullable: false),
                    HizmetId = table.Column<int>(type: "INTEGER", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Bitis = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Durum = table.Column<string>(type: "TEXT", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Uzmanlar_UzmanId",
                        column: x => x.UzmanId,
                        principalTable: "Uzmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Hizmetler",
                columns: new[] { "Id", "Aciklama", "Ad", "SureDakika" },
                values: new object[,]
                {
                    { 1, "Ayrıntılı değerlendirme ve ilk görüşme", "İlk Muayene", 30 },
                    { 2, "Önceki muayene sonrası takip", "Kontrol Muayenesi", 30 },
                    { 3, "Uzun süreli plan ve değerlendirme", "Detaylı Danışmanlık", 60 }
                });

            migrationBuilder.InsertData(
                table: "Uzmanlar",
                columns: new[] { "Id", "AdSoyad", "Alan", "BaslangicSaati", "BitisSaati", "OgleArasiBaslangic", "OgleArasiBitis", "Unvan" },
                values: new object[,]
                {
                    { 1, "Dr. Elif Aydın", "Dahiliye", 9, 17, 12, 13, "Uzman Doktor" },
                    { 2, "Dr. Mert Kaya", "Ortopedi", 9, 17, 12, 13, "Uzman Doktor" },
                    { 3, "Dyt. Zeynep Arslan", "Beslenme ve Diyet", 9, 17, 12, 13, "Diyetisyen" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_Kod",
                table: "Randevular",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_UzmanId_Baslangic",
                table: "Randevular",
                columns: new[] { "UzmanId", "Baslangic" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "Hizmetler");

            migrationBuilder.DropTable(
                name: "Uzmanlar");
        }
    }
}
