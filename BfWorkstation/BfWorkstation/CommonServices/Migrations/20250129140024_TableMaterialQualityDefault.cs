using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class TableMaterialQualityDefault : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaterialQualities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DateStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MaterialCode = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_MaterialQualities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialQualities_Materials_MaterialCode",
                        column: x => x.MaterialCode,
                        principalTable: "Materials",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialQualities_MaterialCode",
                table: "MaterialQualities",
                column: "MaterialCode");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialQualities");
        }
    }
}
