using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class Oven_Furnance : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CastIronOutputs_Ovens_OvenNumber",
                table: "CastIronOutputs");

            migrationBuilder.DropForeignKey(
                name: "FK_SlagOutputs_Ovens_OvenNumber",
                table: "SlagOutputs");

            migrationBuilder.DropTable(
                name: "Ovens");

            migrationBuilder.RenameColumn(
                name: "OvenNumber",
                table: "SlagOutputs",
                newName: "FurnanceNumber");

            migrationBuilder.RenameIndex(
                name: "IX_SlagOutputs_OvenNumber",
                table: "SlagOutputs",
                newName: "IX_SlagOutputs_FurnanceNumber");

            migrationBuilder.RenameColumn(
                name: "OvenNumber",
                table: "CastIronOutputs",
                newName: "FurnanceNumber");

            migrationBuilder.RenameIndex(
                name: "IX_CastIronOutputs_OvenNumber",
                table: "CastIronOutputs",
                newName: "IX_CastIronOutputs_FurnanceNumber");

            migrationBuilder.CreateTable(
                name: "Furnances",
                columns: table => new
                {
                    FurnanceNumber = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FurnanceName = table.Column<string>(type: "text", nullable: false),
                    UnitNumber = table.Column<int>(type: "integer", nullable: false),
                    UnitNumberFe = table.Column<int>(type: "integer", nullable: false),
                    Resource = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Furnances", x => x.FurnanceNumber);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_CastIronOutputs_Furnances_FurnanceNumber",
                table: "CastIronOutputs",
                column: "FurnanceNumber",
                principalTable: "Furnances",
                principalColumn: "FurnanceNumber",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SlagOutputs_Furnances_FurnanceNumber",
                table: "SlagOutputs",
                column: "FurnanceNumber",
                principalTable: "Furnances",
                principalColumn: "FurnanceNumber",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CastIronOutputs_Furnances_FurnanceNumber",
                table: "CastIronOutputs");

            migrationBuilder.DropForeignKey(
                name: "FK_SlagOutputs_Furnances_FurnanceNumber",
                table: "SlagOutputs");

            migrationBuilder.DropTable(
                name: "Furnances");

            migrationBuilder.RenameColumn(
                name: "FurnanceNumber",
                table: "SlagOutputs",
                newName: "OvenNumber");

            migrationBuilder.RenameIndex(
                name: "IX_SlagOutputs_FurnanceNumber",
                table: "SlagOutputs",
                newName: "IX_SlagOutputs_OvenNumber");

            migrationBuilder.RenameColumn(
                name: "FurnanceNumber",
                table: "CastIronOutputs",
                newName: "OvenNumber");

            migrationBuilder.RenameIndex(
                name: "IX_CastIronOutputs_FurnanceNumber",
                table: "CastIronOutputs",
                newName: "IX_CastIronOutputs_OvenNumber");

            migrationBuilder.CreateTable(
                name: "Ovens",
                columns: table => new
                {
                    OvenNumber = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OvenName = table.Column<string>(type: "text", nullable: false),
                    Resource = table.Column<string>(type: "text", nullable: false),
                    UnitNumber = table.Column<int>(type: "integer", nullable: false),
                    UnitNumberFe = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ovens", x => x.OvenNumber);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_CastIronOutputs_Ovens_OvenNumber",
                table: "CastIronOutputs",
                column: "OvenNumber",
                principalTable: "Ovens",
                principalColumn: "OvenNumber",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SlagOutputs_Ovens_OvenNumber",
                table: "SlagOutputs",
                column: "OvenNumber",
                principalTable: "Ovens",
                principalColumn: "OvenNumber",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
