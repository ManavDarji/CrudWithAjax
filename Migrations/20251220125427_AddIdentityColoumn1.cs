using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrudWithAjax2.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityColoumn1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewId",
                table: "User");
            migrationBuilder.DropColumn(
                name: "Id",
                table: "User");
            migrationBuilder.AddColumn<int>(
    name: "Id",
    table: "User",
    type: "int",
    nullable: false)
    .Annotation("SqlServer:Identity", "1, 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
