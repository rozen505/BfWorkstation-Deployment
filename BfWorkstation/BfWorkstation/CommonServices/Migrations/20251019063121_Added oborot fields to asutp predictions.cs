using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    /// <inheritdoc />
    public partial class Addedoborotfieldstoasutppredictions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateBegOborot",
                table: "AsutpPredictions",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DateEndOborot",
                table: "AsutpPredictions",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Oborot",
                table: "AsutpPredictions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OborotMinutes",
                table: "AsutpPredictions",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateBegOborot",
                table: "AsutpPredictions");

            migrationBuilder.DropColumn(
                name: "DateEndOborot",
                table: "AsutpPredictions");

            migrationBuilder.DropColumn(
                name: "Oborot",
                table: "AsutpPredictions");

            migrationBuilder.DropColumn(
                name: "OborotMinutes",
                table: "AsutpPredictions");
        }
    }
}
