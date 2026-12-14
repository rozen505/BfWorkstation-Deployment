using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class TableChargeQualityZolaLetuchAdded : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "C",
                table: "ChargeQualities",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Letuch",
                table: "ChargeQualities",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Zola",
                table: "ChargeQualities",
                type: "double precision",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "C",
                table: "ChargeQualities");

            migrationBuilder.DropColumn(
                name: "Letuch",
                table: "ChargeQualities");

            migrationBuilder.DropColumn(
                name: "Zola",
                table: "ChargeQualities");
        }
    }
}
