using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Weltrettung_1.Migrations
{
    /// <inheritdoc />
    public partial class initialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aggressor",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vorname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nachname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Spezialgebiet = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aggressor", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Weltenretter",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Vorname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nachname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fähigkeit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weltenretter", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Bedrohung",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BedrohungsName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Existiert = table.Column<bool>(type: "bit", nullable: false),
                    AggressorID = table.Column<int>(type: "int", nullable: false),
                    HeldID = table.Column<int>(type: "int", nullable: true),
                    BedrohungID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bedrohung", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Bedrohung_Aggressor_AggressorID",
                        column: x => x.AggressorID,
                        principalTable: "Aggressor",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bedrohung_Bedrohung_BedrohungID",
                        column: x => x.BedrohungID,
                        principalTable: "Bedrohung",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bedrohung_AggressorID",
                table: "Bedrohung",
                column: "AggressorID");

            migrationBuilder.CreateIndex(
                name: "IX_Bedrohung_BedrohungID",
                table: "Bedrohung",
                column: "BedrohungID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bedrohung");

            migrationBuilder.DropTable(
                name: "Weltenretter");

            migrationBuilder.DropTable(
                name: "Aggressor");
        }
    }
}
