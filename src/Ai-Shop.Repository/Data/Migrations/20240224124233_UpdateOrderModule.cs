using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ai_Shop.Repository.Data.Migrations
{
    public partial class UpdateOrderModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Colors_Product_ColorId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Sizes_Product_SizeId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_Product_ColorId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_Product_SizeId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "Product_ColorId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "Product_SizeId",
                table: "OrderItems");

            migrationBuilder.AddColumn<string>(
                name: "Product_Color",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Product_Size",
                table: "OrderItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Product_Color",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "Product_Size",
                table: "OrderItems");

            migrationBuilder.AddColumn<int>(
                name: "Product_ColorId",
                table: "OrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Product_SizeId",
                table: "OrderItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_Product_ColorId",
                table: "OrderItems",
                column: "Product_ColorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_Product_SizeId",
                table: "OrderItems",
                column: "Product_SizeId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Colors_Product_ColorId",
                table: "OrderItems",
                column: "Product_ColorId",
                principalTable: "Colors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Sizes_Product_SizeId",
                table: "OrderItems",
                column: "Product_SizeId",
                principalTable: "Sizes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
