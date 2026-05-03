using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ontrak.PO.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTaxBreakdownFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisbursementDetails",
                table: "TaxRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FreightBreakdown",
                table: "TaxRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxBreakdown",
                table: "TaxRecords",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DomesticTax",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HsCode",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ImportTax",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LocalTax",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisbursementDetails",
                table: "TaxRecords");

            migrationBuilder.DropColumn(
                name: "FreightBreakdown",
                table: "TaxRecords");

            migrationBuilder.DropColumn(
                name: "TaxBreakdown",
                table: "TaxRecords");

            migrationBuilder.DropColumn(
                name: "DomesticTax",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "HsCode",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ImportTax",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "LocalTax",
                table: "Products");
        }
    }
}
