using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class AvgFurnancesData_CoulterFlow_CoulterTemp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CoulterGas4Flow",
                table: "AvgFurnancesData",
                newName: "CoulterGas4Temp");

            migrationBuilder.RenameColumn(
                name: "CoulterGas3Flow",
                table: "AvgFurnancesData",
                newName: "CoulterGas3Temp");

            migrationBuilder.RenameColumn(
                name: "CoulterGas2Flow",
                table: "AvgFurnancesData",
                newName: "CoulterGas2Temp");

            migrationBuilder.RenameColumn(
                name: "CoulterGas1Flow",
                table: "AvgFurnancesData",
                newName: "CoulterGas1Temp");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CoulterGas4Temp",
                table: "AvgFurnancesData",
                newName: "CoulterGas4Flow");

            migrationBuilder.RenameColumn(
                name: "CoulterGas3Temp",
                table: "AvgFurnancesData",
                newName: "CoulterGas3Flow");

            migrationBuilder.RenameColumn(
                name: "CoulterGas2Temp",
                table: "AvgFurnancesData",
                newName: "CoulterGas2Flow");

            migrationBuilder.RenameColumn(
                name: "CoulterGas1Temp",
                table: "AvgFurnancesData",
                newName: "CoulterGas1Flow");
        }
    }
}
