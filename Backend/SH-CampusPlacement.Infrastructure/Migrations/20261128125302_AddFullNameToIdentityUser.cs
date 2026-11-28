using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SH_CampusPlacement.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261128125302_AddFullNameToIdentityUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "FullName",
            table: "AspNetUsers",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FullName",
            table: "AspNetUsers");
    }
}
