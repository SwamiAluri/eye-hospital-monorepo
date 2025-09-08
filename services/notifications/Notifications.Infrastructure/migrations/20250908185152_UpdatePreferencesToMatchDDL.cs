using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notifications.Infrastructure.migrations
{
    /// <inheritdoc />
    public partial class UpdatePreferencesToMatchDDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Locale",
                schema: "notifications",
                table: "preferences",
                newName: "locale");

            migrationBuilder.RenameColumn(
                name: "Enabled",
                schema: "notifications",
                table: "preferences",
                newName: "enabled");

            migrationBuilder.RenameColumn(
                name: "Channel",
                schema: "notifications",
                table: "preferences",
                newName: "channel");

            migrationBuilder.RenameColumn(
                name: "Category",
                schema: "notifications",
                table: "preferences",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "notifications",
                table: "preferences",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "notifications",
                table: "preferences",
                newName: "user_id");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                schema: "notifications",
                table: "preferences",
                newName: "updated_at");

            migrationBuilder.RenameColumn(
                name: "QuietHours",
                schema: "notifications",
                table: "preferences",
                newName: "quiet_hours");

            migrationBuilder.AlterColumn<string>(
                name: "quiet_hours",
                schema: "notifications",
                table: "preferences",
                type: "jsonb",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<DateTime>(
                name: "created_at",
                schema: "notifications",
                table: "preferences",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "dnd",
                schema: "notifications",
                table: "preferences",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "legal",
                schema: "notifications",
                table: "preferences",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "optin",
                schema: "notifications",
                table: "preferences",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_at",
                schema: "notifications",
                table: "preferences");

            migrationBuilder.DropColumn(
                name: "dnd",
                schema: "notifications",
                table: "preferences");

            migrationBuilder.DropColumn(
                name: "legal",
                schema: "notifications",
                table: "preferences");

            migrationBuilder.DropColumn(
                name: "optin",
                schema: "notifications",
                table: "preferences");

            migrationBuilder.RenameColumn(
                name: "locale",
                schema: "notifications",
                table: "preferences",
                newName: "Locale");

            migrationBuilder.RenameColumn(
                name: "enabled",
                schema: "notifications",
                table: "preferences",
                newName: "Enabled");

            migrationBuilder.RenameColumn(
                name: "channel",
                schema: "notifications",
                table: "preferences",
                newName: "Channel");

            migrationBuilder.RenameColumn(
                name: "category",
                schema: "notifications",
                table: "preferences",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "id",
                schema: "notifications",
                table: "preferences",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "user_id",
                schema: "notifications",
                table: "preferences",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "updated_at",
                schema: "notifications",
                table: "preferences",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "quiet_hours",
                schema: "notifications",
                table: "preferences",
                newName: "QuietHours");

            migrationBuilder.AlterColumn<string>(
                name: "QuietHours",
                schema: "notifications",
                table: "preferences",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "jsonb");
        }
    }
}
