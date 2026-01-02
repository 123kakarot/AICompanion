using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AICompanion.App.Data.Migrations;

/// <summary>
/// Migration to add Project Management functionality.
/// Adds Projects table and links tasks to projects.
/// </summary>
public partial class AddProjectManagement : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Create Projects table
        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                RepositoryUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                LocalCodePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                TeamName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                Priority = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
            });

        // Add ProjectId column to tasks table
        migrationBuilder.AddColumn<int>(
            name: "ProjectId",
            table: "tasks",
            type: "int",
            nullable: true);

        // Create foreign key
        migrationBuilder.CreateIndex(
            name: "IX_tasks_ProjectId",
            table: "tasks",
            column: "ProjectId");

        migrationBuilder.AddForeignKey(
            name: "FK_tasks_Projects_ProjectId",
            table: "tasks",
            column: "ProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);

        // Create indexes for Projects table
        migrationBuilder.CreateIndex(
            name: "IX_Projects_Status",
            table: "Projects",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_TeamName",
            table: "Projects",
            column: "TeamName");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_Priority",
            table: "Projects",
            column: "Priority");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_DeletedAt",
            table: "Projects",
            column: "DeletedAt");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Drop foreign key
        migrationBuilder.DropForeignKey(
            name: "FK_tasks_Projects_ProjectId",
            table: "tasks");

        // Drop index
        migrationBuilder.DropIndex(
            name: "IX_tasks_ProjectId",
            table: "tasks");

        // Drop ProjectId column
        migrationBuilder.DropColumn(
            name: "ProjectId",
            table: "tasks");

        // Drop Projects table
        migrationBuilder.DropTable(
            name: "Projects");
    }
}
