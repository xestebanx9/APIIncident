using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIIncidente.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Incidents",
                columns: table => new
                {
                    IdIncident = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    dDateSolution = table.Column<DateTime>(type: "datetime2", nullable: false),
                    cStatus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incidents", x => x.IdIncident);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Incidents");
        }
    }
}
