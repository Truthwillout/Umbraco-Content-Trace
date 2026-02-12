using Microsoft.EntityFrameworkCore.Migrations;

#nullable enable

namespace Umbraco.Content.Trace.Migrations;

/// <inheritdoc />
public partial class AddContentNodeKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "content_node_key",
            table: "activity_log",
            type: "TEXT",
            maxLength: 36,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "content_node_key",
            table: "activity_log");
    }
}
