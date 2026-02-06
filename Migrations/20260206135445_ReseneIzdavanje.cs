using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webProg_kolok.Migrations
{
    /// <inheritdoc />
    public partial class ReseneIzdavanje : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "izdavanje",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    datumIzdavanja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    datumVracanja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BibliotekaId = table.Column<int>(type: "int", nullable: false),
                    KnjigaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_izdavanje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_izdavanje_Bibliotejka_BibliotekaId",
                        column: x => x.BibliotekaId,
                        principalTable: "Bibliotejka",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_izdavanje_Knjiga_KnjigaId",
                        column: x => x.KnjigaId,
                        principalTable: "Knjiga",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_izdavanje_BibliotekaId",
                table: "izdavanje",
                column: "BibliotekaId");

            migrationBuilder.CreateIndex(
                name: "IX_izdavanje_KnjigaId",
                table: "izdavanje",
                column: "KnjigaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "izdavanje");
        }
    }
}
