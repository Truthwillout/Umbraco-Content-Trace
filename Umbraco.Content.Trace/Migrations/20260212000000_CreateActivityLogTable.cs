using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable enable

namespace Umbraco.Content.Trace.Migrations;

/// <inheritdoc />
public partial class CreateActivityLogTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "activity_log",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                user_id = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                user_name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                content_node_id = table.Column<int>(type: "INTEGER", nullable: false),
                content_node_key = table.Column<string>(type: "TEXT", maxLength: 36, nullable: false),
                content_node_name = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                action = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                timestamp = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_activity_log", x => x.id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_activity_log_user_id",
            table: "activity_log",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_activity_log_timestamp",
            table: "activity_log",
            column: "timestamp");

        migrationBuilder.CreateIndex(
            name: "IX_activity_log_content_node_id",
            table: "activity_log",
            column: "content_node_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "activity_log");
    }
}
