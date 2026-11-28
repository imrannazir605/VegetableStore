using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VegetableStore.Api.Migrations
{
    /// <inheritdoc />
    public partial class ChangeVegetablePriceAndQuantityToDecimal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SubTotall",
                table: "OrderItems",
                newName: "Subtotal");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "Vegetables",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "OrderItems",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Subtotal",
                table: "OrderItems",
                newName: "SubTotall");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "Vegetables",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "OrderItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
