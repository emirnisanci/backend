using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanIn.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Events_Created_user",
                table: "Events",
                column: "Created_user");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Users_Created_user",
                table: "Events",
                column: "Created_user",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_Users_Created_user",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_Events_Created_user",
                table: "Events");
        }
    }
}
