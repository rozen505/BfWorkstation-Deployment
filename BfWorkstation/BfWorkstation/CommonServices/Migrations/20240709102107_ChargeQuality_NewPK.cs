using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CommonServices.Migrations
{
    public partial class ChargeQuality_NewPK : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ChargeQualities",
                table: "ChargeQualities");

            migrationBuilder.AddColumn<int>(
                name: "ID",
                table: "ChargeQualities",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChargeQualities",
                table: "ChargeQualities",
                column: "ID");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ChargeQualities",
                table: "ChargeQualities");

            migrationBuilder.DropColumn(
                name: "ID",
                table: "ChargeQualities");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChargeQualities",
                table: "ChargeQualities",
                columns: new[] { "Date", "MaterialCode" });
        }
    }
}
