using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webProg_kolok.Migrations
{
    /// <inheritdoc />
    public partial class KnjigaGotova : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Knjiga",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naslov = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    imeAutora = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    godinaIzd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    nazivizdavaca = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Knjiga", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Knjiga");
        }
    }
}
