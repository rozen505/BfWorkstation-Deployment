using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CommonServices.Migrations
{
    /// <inheritdoc />
    public partial class Added3newparametersforasutp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "GasSharePercent",
                table: "AsutpPredictions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "HearthGasOutput",
                table: "AsutpPredictions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "HeatIndex",
                table: "AsutpPredictions",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GasSharePercent",
                table: "AsutpPredictions");

            migrationBuilder.DropColumn(
                name: "HearthGasOutput",
                table: "AsutpPredictions");

            migrationBuilder.DropColumn(
                name: "HeatIndex",
                table: "AsutpPredictions");
        }
    }
}
