using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CommonServices.Migrations
{
    /// <inheritdoc />
    public partial class SiPredictions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SiPredictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DateBeg = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    FurnaceId = table.Column<int>(type: "integer", nullable: false),
                    CaOMass = table.Column<double>(type: "double precision", nullable: false),
                    SiO2Mass = table.Column<double>(type: "double precision", nullable: false),
                    Al2O3Mass = table.Column<double>(type: "double precision", nullable: false),
                    MgOMass = table.Column<double>(type: "double precision", nullable: false),
                    SiContents = table.Column<double>(type: "double precision", nullable: false),
                    CaOContents = table.Column<double>(type: "double precision", nullable: false),
                    SiO2Contents = table.Column<double>(type: "double precision", nullable: false),
                    Al2O3Contents = table.Column<double>(type: "double precision", nullable: false),
                    MgOContents = table.Column<double>(type: "double precision", nullable: false),
                    DateBegOborot = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DateEndOborot = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Oborot = table.Column<int>(type: "integer", nullable: false),
                    OborotMinutes = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiPredictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiPredictions_Furnances_FurnaceId",
                        column: x => x.FurnaceId,
                        principalTable: "Furnances",
                        principalColumn: "FurnanceNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SiPredictions_FurnaceId",
                table: "SiPredictions",
                column: "FurnaceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SiPredictions");
        }
    }
}
