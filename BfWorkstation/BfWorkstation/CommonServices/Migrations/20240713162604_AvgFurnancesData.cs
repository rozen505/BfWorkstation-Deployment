using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class AvgFurnancesData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AvgFurnancesData",
                columns: table => new
                {
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FurnanceID = table.Column<int>(type: "integer", nullable: false),
                    Period = table.Column<byte>(type: "smallint", nullable: false),
                    PeripheralGas1Temp = table.Column<double>(type: "double precision", nullable: false),
                    PeripheralGas2Temp = table.Column<double>(type: "double precision", nullable: false),
                    PeripheralGas3Temp = table.Column<double>(type: "double precision", nullable: false),
                    PeripheralGas4Temp = table.Column<double>(type: "double precision", nullable: false),
                    PeripheralGas5Temp = table.Column<double>(type: "double precision", nullable: false),
                    PeripheralGas6Temp = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGas1Flow = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGas2Flow = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGas3Flow = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGas4Flow = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGasCO = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGasCO2 = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGasH2 = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGasPres = table.Column<double>(type: "double precision", nullable: false),
                    CoulterGasOutput = table.Column<double>(type: "double precision", nullable: false),
                    HotBlastTemp = table.Column<double>(type: "double precision", nullable: false),
                    HotBlastO2 = table.Column<double>(type: "double precision", nullable: false),
                    HotBlastSteamFlow = table.Column<double>(type: "double precision", nullable: false),
                    HotBlastPres = table.Column<double>(type: "double precision", nullable: false),
                    NaturalGasFlow = table.Column<double>(type: "double precision", nullable: false),
                    CommonPresDiff = table.Column<double>(type: "double precision", nullable: false),
                    FillLevelWest = table.Column<double>(type: "double precision", nullable: false),
                    FillLevelEast = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvgFurnancesData", x => new { x.FurnanceID, x.StartedAt, x.Period });
                    table.ForeignKey(
                        name: "FK_AvgFurnancesData_Furnances_FurnanceID",
                        column: x => x.FurnanceID,
                        principalTable: "Furnances",
                        principalColumn: "FurnanceNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AvgFurnancesData_FurnanceID_StartedAt_Period",
                table: "AvgFurnancesData",
                columns: new[] { "FurnanceID", "StartedAt", "Period" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AvgFurnancesData");
        }
    }
}
