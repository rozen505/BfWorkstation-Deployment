using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class TableHotBlastRashod : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Count",
                table: "CastIronOutputs");

            migrationBuilder.AddColumn<double>(
                name: "HotBlastRashod",
                table: "AvgFurnancesData",
                type: "double precision",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HotBlastRashod",
                table: "AvgFurnancesData");

            migrationBuilder.AddColumn<int>(
                name: "Count",
                table: "CastIronOutputs",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
