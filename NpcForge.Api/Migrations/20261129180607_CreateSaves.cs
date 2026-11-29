using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NpcForge.Api.Migrations
{
    /// <inheritdoc />
    public partial class CreateSaves : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "saves",
                columns: table => new
                {
                    person = table.Column<string>(type: "text", nullable: false),
                    number = table.Column<int>(type: "integer", nullable: false),
                    brief = table.Column<string>(type: "text", nullable: false),
                    syllables = table.Column<string[]>(type: "text[]", nullable: true),
                    family = table.Column<string>(type: "text", nullable: true),
                    text = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_saves", x => new { x.person, x.number });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "saves");
        }
    }
}
