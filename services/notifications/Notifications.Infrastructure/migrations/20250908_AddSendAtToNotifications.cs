using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Notifications.Infrastructure.Migrations
{
    public partial class AddSendAtToNotifications : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SendAt",
                table: "notifications",
                type: "timestamp with time zone",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SendAt",
                table: "notifications");
        }
    }
}
