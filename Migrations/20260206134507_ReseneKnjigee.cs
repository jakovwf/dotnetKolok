using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webProg_kolok.Migrations
{
    /// <inheritdoc />
    public partial class ReseneKnjigee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fkBib",
                table: "Knjiga");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "fkBib",
                table: "Knjiga",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
