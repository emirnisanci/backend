using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanIn.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddEventPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Create EventPlatforms Table First
            migrationBuilder.CreateTable(
                name: "EventPlatforms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IconUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Created_user = table.Column<int>(type: "int", nullable: true),
                    Updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Updated_user = table.Column<int>(type: "int", nullable: true),
                    Deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Deleted_user = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventPlatforms", x => x.Id);
                });

            // 2. Add PlatformId Column (Nullable)
            migrationBuilder.AddColumn<int>(
                name: "PlatformId",
                table: "Events",
                type: "int",
                nullable: true);

            // 3. Migrate Data (Raw SQL)
            // Insert unique platforms from Events into EventPlatforms
            migrationBuilder.Sql(@"
                INSERT INTO EventPlatforms (Name, Created_at, IsActive)
                SELECT DISTINCT Platform, GETDATE(), 1 
                FROM Events 
                WHERE Platform IS NOT NULL AND Platform <> ''
            ");

            // Update Events.PlatformId matching EventPlatforms.Name
            migrationBuilder.Sql(@"
                UPDATE e
                SET e.PlatformId = p.Id
                FROM Events e
                JOIN EventPlatforms p ON e.Platform = p.Name
            ");

            // 4. Create Index & FK
            migrationBuilder.CreateIndex(
                name: "IX_Events_PlatformId",
                table: "Events",
                column: "PlatformId");

            migrationBuilder.AddForeignKey(
                name: "FK_Events_EventPlatforms_PlatformId",
                table: "Events",
                column: "PlatformId",
                principalTable: "EventPlatforms",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            // 5. Finally Drop the Old Platform Column
            migrationBuilder.DropColumn(
                name: "Platform",
                table: "Events");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_EventPlatforms_PlatformId",
                table: "Events");

            migrationBuilder.DropTable(
                name: "EventPlatforms");

            migrationBuilder.DropIndex(
                name: "IX_Events_PlatformId",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "PlatformId",
                table: "Events");

            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "Events",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
