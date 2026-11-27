using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SH_CampusPlacement.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261127192659_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Recruiters",
            columns: table => new
            {
                RecruiterId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Website = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recruiters", x => x.RecruiterId);
            });

        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                StudentId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                UID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CGPA = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                GraduationYear = table.Column<int>(type: "int", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.StudentId);
            });

        migrationBuilder.CreateTable(
            name: "Jobs",
            columns: table => new
            {
                JobId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                EligibilityCriteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RecruiterId = table.Column<int>(type: "int", nullable: false),
                Deadline = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Jobs", x => x.JobId);
                table.ForeignKey(
                    name: "FK_Jobs_Recruiters_RecruiterId",
                    column: x => x.RecruiterId,
                    principalTable: "Recruiters",
                    principalColumn: "RecruiterId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Applications",
            columns: table => new
            {
                ApplicationId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                JobId = table.Column<int>(type: "int", nullable: false),
                AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Applications", x => x.ApplicationId);
                table.ForeignKey(
                    name: "FK_Applications_Jobs_JobId",
                    column: x => x.JobId,
                    principalTable: "Jobs",
                    principalColumn: "JobId",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Applications_Students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "Students",
                    principalColumn: "StudentId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Applications_JobId",
            table: "Applications",
            column: "JobId");

        migrationBuilder.CreateIndex(
            name: "IX_Applications_StudentId",
            table: "Applications",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_RecruiterId",
            table: "Jobs",
            column: "RecruiterId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Applications");

        migrationBuilder.DropTable(
            name: "Jobs");

        migrationBuilder.DropTable(
            name: "Students");

        migrationBuilder.DropTable(
            name: "Recruiters");
    }
}
