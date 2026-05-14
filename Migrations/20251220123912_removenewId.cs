using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrudWithAjax2.Migrations
{
    /// <inheritdoc />
    public partial class removenewId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NewId",
                table: "User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
