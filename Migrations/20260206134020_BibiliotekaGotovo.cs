using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webProg_kolok.Migrations
{
    /// <inheritdoc />
    public partial class BibiliotekaGotovo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BibliotekaId",
                table: "Knjiga",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Bibliotejka",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    adresa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bibliotejka", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Knjiga_BibliotekaId",
                table: "Knjiga",
                column: "BibliotekaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Knjiga_Bibliotejka_BibliotekaId",
                table: "Knjiga",
                column: "BibliotekaId",
                principalTable: "Bibliotejka",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Knjiga_Bibliotejka_BibliotekaId",
                table: "Knjiga");

            migrationBuilder.DropTable(
                name: "Bibliotejka");

            migrationBuilder.DropIndex(
                name: "IX_Knjiga_BibliotekaId",
                table: "Knjiga");

            migrationBuilder.DropColumn(
                name: "BibliotekaId",
                table: "Knjiga");
        }
    }
}
