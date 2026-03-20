using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stock_management.Migrations
{
    /// <inheritdoc />
    public partial class RenameStockTypeToUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "type",
                table: "stock",
                newName: "unit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "unit",
                table: "stock",
                newName: "type");
        }
    }
}
