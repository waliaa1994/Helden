using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Weltrettung_1.Migrations
{
    /// <inheritdoc />
    public partial class initialCrea : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IstVollJährig",
                table: "Weltenretter",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IstVollJährig",
                table: "Weltenretter");
        }
    }
}
