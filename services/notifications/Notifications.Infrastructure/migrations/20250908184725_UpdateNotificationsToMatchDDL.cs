using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notifications.Infrastructure.migrations
{
    /// <inheritdoc />
    public partial class UpdateNotificationsToMatchDDL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_notification_preferences",
                table: "notification_preferences");

            migrationBuilder.EnsureSchema(
                name: "notifications");

            migrationBuilder.RenameTable(
                name: "notifications",
                newName: "notifications",
                newSchema: "notifications");

            migrationBuilder.RenameTable(
                name: "notification_preferences",
                newName: "preferences",
                newSchema: "notifications");

            migrationBuilder.RenameColumn(
                name: "Status",
                schema: "notifications",
                table: "notifications",
                newName: "status");

            migrationBuilder.RenameColumn(
                name: "Channel",
                schema: "notifications",
                table: "notifications",
                newName: "channel");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "notifications",
                table: "notifications",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "UserId",
                schema: "notifications",
                table: "notifications",
                newName: "patient_id");

            migrationBuilder.RenameColumn(
                name: "Title",
                schema: "notifications",
                table: "notifications",
                newName: "type");

            migrationBuilder.RenameColumn(
                name: "ReadAt",
                schema: "notifications",
                table: "notifications",
                newName: "send_at");

            migrationBuilder.RenameColumn(
                name: "Metadata",
                schema: "notifications",
                table: "notifications",
                newName: "template_version");

            migrationBuilder.RenameColumn(
                name: "Message",
                schema: "notifications",
                table: "notifications",
                newName: "template_key");

            migrationBuilder.RenameColumn(
                name: "Category",
                schema: "notifications",
                table: "notifications",
                newName: "provider_message_id");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "notifications",
                table: "notifications",
                newName: "notif_id");

            migrationBuilder.AddColumn<string>(
                name: "content",
                schema: "notifications",
                table: "notifications",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "entity_id",
                schema: "notifications",
                table: "notifications",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "entity_type",
                schema: "notifications",
                table: "notifications",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "priority",
                schema: "notifications",
                table: "notifications",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "provider_response",
                schema: "notifications",
                table: "notifications",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "request_id",
                schema: "notifications",
                table: "notifications",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "template_data",
                schema: "notifications",
                table: "notifications",
                type: "jsonb",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "updated_at",
                schema: "notifications",
                table: "notifications",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_preferences",
                schema: "notifications",
                table: "preferences",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_preferences",
                schema: "notifications",
                table: "preferences");

            migrationBuilder.DropColumn(
                name: "content",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "entity_id",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "entity_type",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "priority",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "provider_response",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "request_id",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "template_data",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "updated_at",
                schema: "notifications",
                table: "notifications");

            migrationBuilder.RenameTable(
                name: "notifications",
                schema: "notifications",
                newName: "notifications");

            migrationBuilder.RenameTable(
                name: "preferences",
                schema: "notifications",
                newName: "notification_preferences");

            migrationBuilder.RenameColumn(
                name: "status",
                table: "notifications",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "channel",
                table: "notifications",
                newName: "Channel");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "notifications",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "type",
                table: "notifications",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "template_version",
                table: "notifications",
                newName: "Metadata");

            migrationBuilder.RenameColumn(
                name: "template_key",
                table: "notifications",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "send_at",
                table: "notifications",
                newName: "ReadAt");

            migrationBuilder.RenameColumn(
                name: "provider_message_id",
                table: "notifications",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "patient_id",
                table: "notifications",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "notif_id",
                table: "notifications",
                newName: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_notification_preferences",
                table: "notification_preferences",
                column: "Id");
        }
    }
}
