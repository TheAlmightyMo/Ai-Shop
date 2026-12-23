using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ai_Shop.Repository.Identity.Migrations
{
    public partial class UpdateAddressMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Address",
                newName: "LName");

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "Address",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "Address");

            migrationBuilder.RenameColumn(
                name: "LName",
                table: "Address",
                newName: "LastName");
        }
    }
}
