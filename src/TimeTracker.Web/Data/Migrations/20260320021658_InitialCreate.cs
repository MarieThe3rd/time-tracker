using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TimeTracker.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JournalCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Color = table.Column<string>(type: "TEXT", nullable: false),
                    Icon = table.Column<string>(type: "TEXT", nullable: false),
                    IsSystem = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JournalTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Color = table.Column<string>(type: "TEXT", nullable: false),
                    Icon = table.Column<string>(type: "TEXT", nullable: false),
                    IsSystem = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reminders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    RemindOn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Repeat = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reminders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VaultRootPath = table.Column<string>(type: "TEXT", nullable: true),
                    DailyNotesSubfolder = table.Column<string>(type: "TEXT", nullable: false),
                    WeeklyNotesSubfolder = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Color = table.Column<string>(type: "TEXT", nullable: false),
                    Icon = table.Column<string>(type: "TEXT", nullable: false),
                    IsSystem = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaskItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    AssignedBy = table.Column<string>(type: "TEXT", nullable: true),
                    DeliverableTo = table.Column<string>(type: "TEXT", nullable: true),
                    WorkCategoryId = table.Column<int>(type: "INTEGER", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskItems_WorkCategories_WorkCategoryId",
                        column: x => x.WorkCategoryId,
                        principalTable: "WorkCategories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TimeEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StartTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    WorkCategoryId = table.Column<int>(type: "INTEGER", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    ProductivityRating = table.Column<int>(type: "INTEGER", nullable: true),
                    ValueAdded = table.Column<string>(type: "TEXT", nullable: true),
                    IsBreak = table.Column<bool>(type: "INTEGER", nullable: false),
                    AiUsed = table.Column<bool>(type: "INTEGER", nullable: false),
                    AiTimeSavedMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                    AiNotes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeEntries_WorkCategories_WorkCategoryId",
                        column: x => x.WorkCategoryId,
                        principalTable: "WorkCategories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "JournalEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Date = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    JournalTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    JournalCategoryId = table.Column<int>(type: "INTEGER", nullable: true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Body = table.Column<string>(type: "TEXT", nullable: false),
                    LinkedTimeEntryId = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JournalEntries_JournalCategories_JournalCategoryId",
                        column: x => x.JournalCategoryId,
                        principalTable: "JournalCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_JournalEntries_JournalTypes_JournalTypeId",
                        column: x => x.JournalTypeId,
                        principalTable: "JournalTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JournalEntries_TimeEntries_LinkedTimeEntryId",
                        column: x => x.LinkedTimeEntryId,
                        principalTable: "TimeEntries",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TimeEntryTags",
                columns: table => new
                {
                    TimeEntryId = table.Column<int>(type: "INTEGER", nullable: false),
                    TagId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeEntryTags", x => new { x.TimeEntryId, x.TagId });
                    table.ForeignKey(
                        name: "FK_TimeEntryTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeEntryTags_TimeEntries_TimeEntryId",
                        column: x => x.TimeEntryId,
                        principalTable: "TimeEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "JournalCategories",
                columns: new[] { "Id", "Color", "Icon", "IsSystem", "Name" },
                values: new object[,]
                {
                    { 1, "#0d6efd", "bi-briefcase", true, "Work" },
                    { 2, "#6f42c1", "bi-person", true, "Personal" },
                    { 3, "#198754", "bi-book", true, "Learning" },
                    { 4, "#dc3545", "bi-heart", true, "Health" }
                });

            migrationBuilder.InsertData(
                table: "JournalTypes",
                columns: new[] { "Id", "Color", "Icon", "IsSystem", "Name" },
                values: new object[,]
                {
                    { 1, "#ffc107", "bi-lightning-charge", true, "Challenge" },
                    { 2, "#0dcaf0", "bi-mortarboard", true, "Learning" },
                    { 3, "#198754", "bi-trophy", true, "Success" }
                });

            migrationBuilder.InsertData(
                table: "UserSettings",
                columns: new[] { "Id", "DailyNotesSubfolder", "VaultRootPath", "WeeklyNotesSubfolder" },
                values: new object[] { 1, "Journal\\Daily", null, "Journal\\Weekly" });

            migrationBuilder.InsertData(
                table: "WorkCategories",
                columns: new[] { "Id", "Color", "Icon", "IsSystem", "Name" },
                values: new object[,]
                {
                    { 1, "#0d6efd", "bi-code-slash", true, "Development" },
                    { 2, "#6f42c1", "bi-people", true, "Team Leadership" },
                    { 3, "#0dcaf0", "bi-kanban", true, "Board & Planning" },
                    { 4, "#ffc107", "bi-calendar-event", true, "Business Meetings" },
                    { 5, "#fd7e14", "bi-bar-chart", true, "Leadership Reporting" },
                    { 6, "#20c997", "bi-diagram-3", true, "Cross-Team / External" },
                    { 7, "#6c757d", "bi-inbox", true, "Admin / Other" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_JournalCategoryId",
                table: "JournalEntries",
                column: "JournalCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_JournalTypeId",
                table: "JournalEntries",
                column: "JournalTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_LinkedTimeEntryId",
                table: "JournalEntries",
                column: "LinkedTimeEntryId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_WorkCategoryId",
                table: "TaskItems",
                column: "WorkCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeEntries_WorkCategoryId",
                table: "TimeEntries",
                column: "WorkCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeEntryTags_TagId",
                table: "TimeEntryTags",
                column: "TagId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JournalEntries");

            migrationBuilder.DropTable(
                name: "Reminders");

            migrationBuilder.DropTable(
                name: "TaskItems");

            migrationBuilder.DropTable(
                name: "TimeEntryTags");

            migrationBuilder.DropTable(
                name: "UserSettings");

            migrationBuilder.DropTable(
                name: "JournalCategories");

            migrationBuilder.DropTable(
                name: "JournalTypes");

            migrationBuilder.DropTable(
                name: "Tags");

            migrationBuilder.DropTable(
                name: "TimeEntries");

            migrationBuilder.DropTable(
                name: "WorkCategories");
        }
    }
}
