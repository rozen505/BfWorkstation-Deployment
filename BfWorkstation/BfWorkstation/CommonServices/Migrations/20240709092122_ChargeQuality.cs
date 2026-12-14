using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class ChargeQuality : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChargeQualities",
                columns: table => new
                {
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MaterialCode = table.Column<short>(type: "smallint", nullable: false),
                    Fe = table.Column<double>(type: "double precision", nullable: false),
                    FeO = table.Column<double>(type: "double precision", nullable: true),
                    S = table.Column<double>(type: "double precision", nullable: true),
                    SiO2 = table.Column<double>(type: "double precision", nullable: true),
                    CaO = table.Column<double>(type: "double precision", nullable: true),
                    MgO = table.Column<double>(type: "double precision", nullable: true),
                    Al2O3 = table.Column<double>(type: "double precision", nullable: true),
                    TiO2 = table.Column<double>(type: "double precision", nullable: true),
                    Osn = table.Column<double>(type: "double precision", nullable: true),
                    P = table.Column<double>(type: "double precision", nullable: true),
                    Zn = table.Column<double>(type: "double precision", nullable: true),
                    Cr = table.Column<double>(type: "double precision", nullable: true),
                    CaF2 = table.Column<double>(type: "double precision", nullable: true),
                    MnO = table.Column<double>(type: "double precision", nullable: true),
                    Mn = table.Column<double>(type: "double precision", nullable: true),
                    H2O = table.Column<double>(type: "double precision", nullable: true),
                    P_15 = table.Column<double>(type: "double precision", nullable: true),
                    P_10_15 = table.Column<double>(type: "double precision", nullable: true),
                    P_5_10 = table.Column<double>(type: "double precision", nullable: true),
                    P_0_5 = table.Column<double>(type: "double precision", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChargeQualities", x => new { x.Date, x.MaterialCode });
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChargeQualities_Date_MaterialCode",
                table: "ChargeQualities",
                columns: new[] { "Date", "MaterialCode" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChargeQualities");
        }
    }
}
