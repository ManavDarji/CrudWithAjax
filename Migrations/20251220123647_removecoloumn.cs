using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrudWithAjax2.Migrations
{
    /// <inheritdoc />
    public partial class removecoloumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
       name: "PK_User_1",
       table: "User");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
       name: "Id",
       table: "User",
       nullable: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Id");
        }
    }
}
