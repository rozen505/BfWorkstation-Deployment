using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class Charge : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Charges",
                columns: table => new
                {
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FurnanceNumber = table.Column<int>(type: "integer", nullable: false),
                    MaterialCode = table.Column<int>(type: "integer", nullable: false),
                    Weight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Charges", x => new { x.Date, x.FurnanceNumber, x.MaterialCode });
                    table.ForeignKey(
                        name: "FK_Charges_Furnances_FurnanceNumber",
                        column: x => x.FurnanceNumber,
                        principalTable: "Furnances",
                        principalColumn: "FurnanceNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Charges_Materials_MaterialCode",
                        column: x => x.MaterialCode,
                        principalTable: "Materials",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Charges_Date_FurnanceNumber_MaterialCode",
                table: "Charges",
                columns: new[] { "Date", "FurnanceNumber", "MaterialCode" });

            migrationBuilder.CreateIndex(
                name: "IX_Charges_FurnanceNumber",
                table: "Charges",
                column: "FurnanceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Charges_MaterialCode",
                table: "Charges",
                column: "MaterialCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Charges");
        }
    }
}
