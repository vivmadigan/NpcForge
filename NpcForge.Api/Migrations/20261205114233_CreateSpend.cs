using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NpcForge.Api.Migrations
{
    /// <inheritdoc />
    public partial class CreateSpend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "spend",
                columns: table => new
                {
                    month = table.Column<DateOnly>(type: "date", nullable: false),
                    person = table.Column<string>(type: "text", nullable: false),
                    dollars = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_spend", x => new { x.month, x.person });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "spend");
        }
    }
}
