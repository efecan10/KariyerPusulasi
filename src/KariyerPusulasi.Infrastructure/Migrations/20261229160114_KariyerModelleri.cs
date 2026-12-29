using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KariyerPusulasi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class KariyerModelleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "Surum",
                table: "Kategoriler",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            // Eski örnekte kullanıcı Staj eklemiş olabilir; aynı adı ikinci kez ekleme.
            migrationBuilder.Sql("UPDATE Kategoriler SET Surum = Id WHERE Surum = '00000000-0000-0000-0000-000000000000';");
            migrationBuilder.Sql("""
                INSERT INTO Kategoriler (Id, Ad, NormalizeAd, Surum)
                SELECT '11111111-1111-4111-8111-111111111111', 'Staj', 'STAJ', '11111111-1111-4111-8111-111111111111'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE NormalizeAd = 'STAJ');
                INSERT INTO Kategoriler (Id, Ad, NormalizeAd, Surum)
                SELECT '22222222-2222-4222-8222-222222222222', 'Burs', 'BURS', '22222222-2222-4222-8222-222222222222'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE NormalizeAd = 'BURS');
                INSERT INTO Kategoriler (Id, Ad, NormalizeAd, Surum)
                SELECT '33333333-3333-4333-8333-333333333333', 'İş', 'IŞ', '33333333-3333-4333-8333-333333333333'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE NormalizeAd = 'IŞ');
                INSERT INTO Kategoriler (Id, Ad, NormalizeAd, Surum)
                SELECT '44444444-4444-4444-8444-444444444444', 'Eğitim', 'EĞITIM', '44444444-4444-4444-8444-444444444444'
                WHERE NOT EXISTS (SELECT 1 FROM Kategoriler WHERE NormalizeAd = 'EĞITIM');
                """);

            migrationBuilder.CreateTable(
                name: "Firsatlar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    KategoriId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Baslik = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Kurum = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Sehir = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "TEXT", maxLength: 5000, nullable: false),
                    SonBasvuruTarihi = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    KaynakBaglantisi = table.Column<string>(type: "TEXT", maxLength: 2048, nullable: false),
                    AramaMetni = table.Column<string>(type: "TEXT", nullable: false),
                    NormalizeKurum = table.Column<string>(type: "TEXT", nullable: false),
                    NormalizeSehir = table.Column<string>(type: "TEXT", nullable: false),
                    Surum = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Firsatlar", x => x.Id);
                    table.CheckConstraint("CK_Firsat_Alanlar", "length(trim(Baslik)) BETWEEN 1 AND 150 AND length(trim(Kurum)) BETWEEN 1 AND 150 AND length(trim(Sehir)) BETWEEN 1 AND 100 AND length(trim(Aciklama)) BETWEEN 1 AND 5000 AND length(KaynakBaglantisi) BETWEEN 1 AND 2048");
                    table.ForeignKey(
                        name: "FK_Firsatlar_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ogrenciler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    OgrenciNo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    NormalizeOgrenciNo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Bolum = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Sinif = table.Column<int>(type: "INTEGER", nullable: false),
                    Eposta = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                    IlgiAlanlari = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    TercihSehir = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Surum = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogrenciler", x => x.Id);
                    table.CheckConstraint("CK_Ogrenci_Alanlar", "length(trim(OgrenciNo)) BETWEEN 1 AND 30 AND length(trim(AdSoyad)) BETWEEN 1 AND 100 AND length(trim(Bolum)) BETWEEN 1 AND 100 AND length(Eposta) <= 254 AND length(IlgiAlanlari) <= 1000 AND length(TercihSehir) <= 100");
                    table.CheckConstraint("CK_Ogrenci_Sinif", "Sinif BETWEEN 1 AND 6");
                });

            migrationBuilder.CreateTable(
                name: "Basvurular",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    OgrenciId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FirsatId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    BasvuruTarihi = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Notlar = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    GuncellenmeZamaniUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Surum = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Basvurular", x => x.Id);
                    table.CheckConstraint("CK_Basvuru_Durum", "Durum BETWEEN 0 AND 5");
                    table.CheckConstraint("CK_Basvuru_Not", "length(Notlar) <= 2000");
                    table.CheckConstraint("CK_Basvuru_Tarih", "Durum NOT IN (1,2,3,4) OR BasvuruTarihi IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_Basvurular_Firsatlar_FirsatId",
                        column: x => x.FirsatId,
                        principalTable: "Firsatlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Basvurular_Ogrenciler_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrenciler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favoriler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    OgrenciId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FirsatId = table.Column<Guid>(type: "TEXT", nullable: false),
                    EklenmeZamaniUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Surum = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favoriler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favoriler_Firsatlar_FirsatId",
                        column: x => x.FirsatId,
                        principalTable: "Firsatlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Favoriler_Ogrenciler_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrenciler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_FirsatId",
                table: "Basvurular",
                column: "FirsatId");

            migrationBuilder.CreateIndex(
                name: "IX_Basvurular_OgrenciId_FirsatId",
                table: "Basvurular",
                columns: new[] { "OgrenciId", "FirsatId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Favoriler_FirsatId",
                table: "Favoriler",
                column: "FirsatId");

            migrationBuilder.CreateIndex(
                name: "IX_Favoriler_OgrenciId_FirsatId",
                table: "Favoriler",
                columns: new[] { "OgrenciId", "FirsatId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Firsatlar_KategoriId_SonBasvuruTarihi",
                table: "Firsatlar",
                columns: new[] { "KategoriId", "SonBasvuruTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_Firsatlar_KaynakBaglantisi",
                table: "Firsatlar",
                column: "KaynakBaglantisi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Firsatlar_SonBasvuruTarihi",
                table: "Firsatlar",
                column: "SonBasvuruTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Ogrenciler_NormalizeOgrenciNo",
                table: "Ogrenciler",
                column: "NormalizeOgrenciNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Basvurular");

            migrationBuilder.DropTable(
                name: "Favoriler");

            migrationBuilder.DropTable(
                name: "Firsatlar");

            migrationBuilder.DropTable(
                name: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "Surum",
                table: "Kategoriler");
        }
    }
}
