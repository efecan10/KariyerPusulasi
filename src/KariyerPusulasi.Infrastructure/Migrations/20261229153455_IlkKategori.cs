using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KariyerPusulasi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IlkKategori : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    NormalizeAd = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                    table.CheckConstraint("CK_Kategori_Ad", "length(trim(Ad)) BETWEEN 1 AND 50");
                    table.CheckConstraint("CK_Kategori_NormalizeAd", "length(NormalizeAd) BETWEEN 1 AND 50");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_NormalizeAd",
                table: "Kategoriler",
                column: "NormalizeAd",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kategoriler");
        }
    }
}
