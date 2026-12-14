using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    /// <inheritdoc />
    public partial class migrationFuranceVpolAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "VPol",
                table: "Furnances",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateBeg",
                table: "AsutpPredictions",
                type: "timestamp without time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VPol",
                table: "Furnances");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateBeg",
                table: "AsutpPredictions",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "timestamp without time zone");
        }
    }
}
