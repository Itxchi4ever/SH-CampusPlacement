using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SH_CampusPlacement.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261128130637_LinkIdentityToStudentAndRecruiter : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "IdentityUserId",
            table: "Students",
            type: "nvarchar(450)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "IdentityUserId",
            table: "Recruiters",
            type: "nvarchar(450)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Students_IdentityUserId",
            table: "Students",
            column: "IdentityUserId",
            unique: true,
            filter: "[IdentityUserId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Recruiters_IdentityUserId",
            table: "Recruiters",
            column: "IdentityUserId",
            unique: true,
            filter: "[IdentityUserId] IS NOT NULL");

        migrationBuilder.AddForeignKey(
            name: "FK_Recruiters_AspNetUsers_IdentityUserId",
            table: "Recruiters",
            column: "IdentityUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Students_AspNetUsers_IdentityUserId",
            table: "Students",
            column: "IdentityUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Recruiters_AspNetUsers_IdentityUserId",
            table: "Recruiters");

        migrationBuilder.DropForeignKey(
            name: "FK_Students_AspNetUsers_IdentityUserId",
            table: "Students");

        migrationBuilder.DropIndex(
            name: "IX_Students_IdentityUserId",
            table: "Students");

        migrationBuilder.DropIndex(
            name: "IX_Recruiters_IdentityUserId",
            table: "Recruiters");

        migrationBuilder.DropColumn(
            name: "IdentityUserId",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "IdentityUserId",
            table: "Recruiters");
    }
}
