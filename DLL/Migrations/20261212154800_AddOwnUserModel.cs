using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DLL.Migrations;

/// <inheritdoc />
public partial class _20261212154800_AddOwnUserModel : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AccessLevel",
            table: "AspNetUsers",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AccessLevel",
            table: "AspNetUsers");
    }
}
