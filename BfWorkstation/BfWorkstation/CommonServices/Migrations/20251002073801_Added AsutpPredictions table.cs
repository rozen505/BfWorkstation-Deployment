using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CommonServices.Migrations
{
    /// <inheritdoc />
    public partial class AddedAsutpPredictionstable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AsutpPredictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DateBeg = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FurnaceId = table.Column<int>(type: "integer", nullable: false),
                    BlastFlowRate = table.Column<double>(type: "double precision", nullable: false),
                    BlastOxygenContent = table.Column<double>(type: "double precision", nullable: false),
                    BlastTemperature = table.Column<double>(type: "double precision", nullable: false),
                    NaturalGasFlow = table.Column<double>(type: "double precision", nullable: false),
                    BlastHumidity = table.Column<double>(type: "double precision", nullable: false),
                    OreLoad = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsutpPredictions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsutpPredictions_FurnaceId_DateBeg",
                table: "AsutpPredictions",
                columns: new[] { "FurnaceId", "DateBeg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsutpPredictions");
        }
    }
}
