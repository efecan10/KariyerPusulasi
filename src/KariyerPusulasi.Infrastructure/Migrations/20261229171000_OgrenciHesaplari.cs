using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KariyerPusulasi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OgrenciHesaplari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OgrenciHesaplari",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    OgrenciId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ParolaOzeti = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    HataliGirisSayisi = table.Column<int>(type: "INTEGER", nullable: false),
                    KilitBitisUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Surum = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OgrenciHesaplari", x => x.Id);
                    table.CheckConstraint("CK_Hesap_Alanlar", "length(ParolaOzeti) BETWEEN 1 AND 1000 AND HataliGirisSayisi >= 0");
                    table.ForeignKey(
                        name: "FK_OgrenciHesaplari_Ogrenciler_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrenciler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciHesaplari_OgrenciId",
                table: "OgrenciHesaplari",
                column: "OgrenciId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OgrenciHesaplari");
        }
    }
}
