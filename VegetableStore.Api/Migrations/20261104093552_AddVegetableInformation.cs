using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VegetableStore.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddVegetableInformation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Benefits",
                table: "Vegetables",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Vegetables",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Disadvantages",
                table: "Vegetables",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Vegetables",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NutritionalInfo",
                table: "Vegetables",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StorageTips",
                table: "Vegetables",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Benefits",
                table: "Vegetables");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Vegetables");

            migrationBuilder.DropColumn(
                name: "Disadvantages",
                table: "Vegetables");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Vegetables");

            migrationBuilder.DropColumn(
                name: "NutritionalInfo",
                table: "Vegetables");

            migrationBuilder.DropColumn(
                name: "StorageTips",
                table: "Vegetables");
        }
    }
}
