using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class Init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ovens",
                columns: table => new
                {
                    OvenNumber = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OvenName = table.Column<string>(type: "text", nullable: false),
                    UnitNumber = table.Column<int>(type: "integer", nullable: false),
                    UnitNumberFe = table.Column<int>(type: "integer", nullable: false),
                    Resourse = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ovens", x => x.OvenNumber);
                });

            migrationBuilder.CreateTable(
                name: "CastIronOutputs",
                columns: table => new
                {
                    OutputNumber = table.Column<int>(type: "integer", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OvenNumber = table.Column<int>(type: "integer", nullable: false),
                    Count = table.Column<int>(type: "integer", nullable: false),
                    StoppedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Si = table.Column<double>(type: "double precision", nullable: false),
                    Mn = table.Column<double>(type: "double precision", nullable: false),
                    S = table.Column<double>(type: "double precision", nullable: false),
                    P = table.Column<double>(type: "double precision", nullable: false),
                    C = table.Column<double>(type: "double precision", nullable: false),
                    Cr = table.Column<double>(type: "double precision", nullable: false),
                    Ti = table.Column<double>(type: "double precision", nullable: false),
                    V = table.Column<double>(type: "double precision", nullable: false),
                    Ni = table.Column<double>(type: "double precision", nullable: false),
                    Cu = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CastIronOutputs", x => new { x.OutputNumber, x.StartedAt });
                    table.ForeignKey(
                        name: "FK_CastIronOutputs_Ovens_OvenNumber",
                        column: x => x.OvenNumber,
                        principalTable: "Ovens",
                        principalColumn: "OvenNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SlagOutputs",
                columns: table => new
                {
                    OutputNumber = table.Column<int>(type: "integer", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OvenNumber = table.Column<int>(type: "integer", nullable: false),
                    Count = table.Column<int>(type: "integer", nullable: false),
                    StoppedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    S = table.Column<double>(type: "double precision", nullable: false),
                    SiO2 = table.Column<double>(type: "double precision", nullable: false),
                    TiO2 = table.Column<double>(type: "double precision", nullable: false),
                    Al2O3 = table.Column<double>(type: "double precision", nullable: false),
                    CaO = table.Column<double>(type: "double precision", nullable: false),
                    FeO = table.Column<double>(type: "double precision", nullable: false),
                    K2O = table.Column<double>(type: "double precision", nullable: false),
                    MgO = table.Column<double>(type: "double precision", nullable: false),
                    MnO = table.Column<double>(type: "double precision", nullable: false),
                    NaO = table.Column<double>(type: "double precision", nullable: false),
                    Base1 = table.Column<double>(type: "double precision", nullable: false),
                    Base2 = table.Column<double>(type: "double precision", nullable: false),
                    Base3 = table.Column<double>(type: "double precision", nullable: false),
                    TiO2_Ti = table.Column<double>(type: "double precision", nullable: false),
                    NaO_And_K2O = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlagOutputs", x => new { x.OutputNumber, x.StartedAt });
                    table.ForeignKey(
                        name: "FK_SlagOutputs_Ovens_OvenNumber",
                        column: x => x.OvenNumber,
                        principalTable: "Ovens",
                        principalColumn: "OvenNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CastIronOutputs_OutputNumber_StartedAt",
                table: "CastIronOutputs",
                columns: new[] { "OutputNumber", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CastIronOutputs_OvenNumber",
                table: "CastIronOutputs",
                column: "OvenNumber");

            migrationBuilder.CreateIndex(
                name: "IX_SlagOutputs_OutputNumber_StartedAt",
                table: "SlagOutputs",
                columns: new[] { "OutputNumber", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SlagOutputs_OvenNumber",
                table: "SlagOutputs",
                column: "OvenNumber");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CastIronOutputs");

            migrationBuilder.DropTable(
                name: "SlagOutputs");

            migrationBuilder.DropTable(
                name: "Ovens");
        }
    }
}
