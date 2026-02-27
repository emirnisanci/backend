using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanIn.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "EventReviews",
                newName: "Created_at");

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "UserNotifications",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "UserNotifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "UserNotifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "UserNotifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "UserNotifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "UserNotifications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Themes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Themes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Themes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Themes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Themes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Themes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Suggestions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Suggestions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Suggestions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Suggestions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Suggestions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Suggestions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Participants",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Participants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Participants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Participants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Participants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Participants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "OTPRecords",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "OTPRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "OTPRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "OTPRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "OTPRecords",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "OTPRecords",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Follows",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Follows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Follows",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Follows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Follows",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Follows",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Events",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Events",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Events",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Events",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Events",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Events",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "EventRules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "EventRules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "EventRules",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "EventRules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "EventRules",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "EventRules",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "EventReviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "EventReviews",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "EventReviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "EventReviews",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "EventReviews",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "EventPhotos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "EventPhotos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "EventPhotos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "EventPhotos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "EventPhotos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "EventPhotos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Countries",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Countries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Countries",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Countries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Countries",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Countries",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Cities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Cities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Cities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Cities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Cities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Cities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "ChatRooms",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "ChatRooms",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "ChatRooms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "ChatRooms",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "ChatRooms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "ChatRooms",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "ChatRoomMembers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "ChatRoomMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "ChatRoomMembers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "ChatRoomMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "ChatRoomMembers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "ChatRoomMembers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "ChatMessages",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "ChatMessages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "ChatMessages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "ChatMessages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "ChatMessages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "ChatMessages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Created_at",
                table: "Categories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Created_user",
                table: "Categories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deleted_at",
                table: "Categories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Deleted_user",
                table: "Categories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Updated_at",
                table: "Categories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Updated_user",
                table: "Categories",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Cities",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Countries",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created_at", "Created_user", "Deleted_at", "Deleted_user", "Updated_at", "Updated_user" },
                values: new object[] { new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "UserNotifications");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Themes");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Themes");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Themes");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Themes");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Themes");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Themes");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Suggestions");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Suggestions");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Suggestions");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Suggestions");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Suggestions");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Suggestions");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Participants");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Participants");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Participants");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Participants");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Participants");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Participants");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "OTPRecords");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "OTPRecords");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "OTPRecords");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "OTPRecords");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "OTPRecords");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "OTPRecords");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Follows");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Follows");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Follows");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Follows");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Follows");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Follows");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "EventRules");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "EventRules");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "EventRules");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "EventRules");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "EventRules");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "EventRules");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "EventReviews");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "EventReviews");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "EventReviews");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "EventReviews");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "EventReviews");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "EventPhotos");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "EventPhotos");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "EventPhotos");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "EventPhotos");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "EventPhotos");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "EventPhotos");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "ChatRooms");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "ChatRoomMembers");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "ChatRoomMembers");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "ChatRoomMembers");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "ChatRoomMembers");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "ChatRoomMembers");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "ChatRoomMembers");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "Created_at",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Created_user",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Deleted_at",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Deleted_user",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Updated_at",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "Updated_user",
                table: "Categories");

            migrationBuilder.RenameColumn(
                name: "Created_at",
                table: "EventReviews",
                newName: "CreatedAt");
        }
    }
}
