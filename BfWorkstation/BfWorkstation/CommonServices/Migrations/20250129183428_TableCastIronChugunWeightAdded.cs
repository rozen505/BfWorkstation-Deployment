using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class TableCastIronChugunWeightAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Count",
                table: "SlagOutputs");

            migrationBuilder.AddColumn<double>(
                name: "SlagWeight",
                table: "SlagOutputs",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "ChugunWeight",
                table: "CastIronOutputs",
                type: "double precision",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SlagWeight",
                table: "SlagOutputs");

            migrationBuilder.DropColumn(
                name: "ChugunWeight",
                table: "CastIronOutputs");

            migrationBuilder.AddColumn<int>(
                name: "Count",
                table: "SlagOutputs",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
