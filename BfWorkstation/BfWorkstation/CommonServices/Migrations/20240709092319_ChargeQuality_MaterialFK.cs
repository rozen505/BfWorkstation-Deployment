using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class ChargeQuality_MaterialFK : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "MaterialCode",
                table: "ChargeQualities",
                type: "integer",
                nullable: false,
                oldClrType: typeof(short),
                oldType: "smallint");

            migrationBuilder.CreateIndex(
                name: "IX_ChargeQualities_MaterialCode",
                table: "ChargeQualities",
                column: "MaterialCode");

            migrationBuilder.AddForeignKey(
                name: "FK_ChargeQualities_Materials_MaterialCode",
                table: "ChargeQualities",
                column: "MaterialCode",
                principalTable: "Materials",
                principalColumn: "Code",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChargeQualities_Materials_MaterialCode",
                table: "ChargeQualities");

            migrationBuilder.DropIndex(
                name: "IX_ChargeQualities_MaterialCode",
                table: "ChargeQualities");

            migrationBuilder.AlterColumn<short>(
                name: "MaterialCode",
                table: "ChargeQualities",
                type: "smallint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
