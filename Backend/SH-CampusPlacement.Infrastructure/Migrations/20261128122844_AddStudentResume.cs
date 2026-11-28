using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SH_CampusPlacement.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261128122844_AddStudentResume : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ResumePath",
            table: "Students",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ResumePath",
            table: "Students");
    }
}
