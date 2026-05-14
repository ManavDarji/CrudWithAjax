using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrudWithAjax2.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserTable1 : Migration
    {
        /// <inheritdoc />  
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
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

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Id");
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1️⃣ Drop Primary Key (INT)
            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            // 2️⃣ Drop INT Identity column
            migrationBuilder.DropColumn(
                name: "Id",
                table: "User");

            // 3️⃣ Recreate GUID column
            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "User",
                type: "uniqueidentifier",
                nullable: false);

            // 4️⃣ Re-add Primary Key (GUID)
            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Id");
        }
    }
}
