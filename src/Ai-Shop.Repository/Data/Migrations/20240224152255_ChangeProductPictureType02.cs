using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ai_Shop.Repository.Data.Migrations
{
    public partial class ChangeProductPictureType02 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderItemId",
                table: "Pictures",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pictures_OrderItemId",
                table: "Pictures",
                column: "OrderItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pictures_OrderItems_OrderItemId",
                table: "Pictures",
                column: "OrderItemId",
                principalTable: "OrderItems",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pictures_OrderItems_OrderItemId",
                table: "Pictures");

            migrationBuilder.DropIndex(
                name: "IX_Pictures_OrderItemId",
                table: "Pictures");

            migrationBuilder.DropColumn(
                name: "OrderItemId",
                table: "Pictures");
        }
    }
}
