using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechCorp.ProjectManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateSQLite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    IsSystemPermission = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsSystemRole = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    AzureAdObjectId = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    Department = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    JobTitle = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ProfileImageUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Action = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EntityId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Details = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    IpAddress = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    UserAgent = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Severity = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    IsRead = table.Column<bool>(type: "INTEGER", nullable: false),
                    ReadAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ActionUrl = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    RelatedEntityId = table.Column<Guid>(type: "TEXT", nullable: true),
                    RelatedEntityType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ActualEndDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ProjectManagerId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompletionPercentage = table.Column<decimal>(type: "TEXT", precision: 5, scale: 2, nullable: false),
                    Budget = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    ActualCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Priority = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Color = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    IsPublic = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_Users_ProjectManagerId",
                        column: x => x.ProjectManagerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PermissionId = table.Column<Guid>(type: "TEXT", nullable: false),
                    GrantedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    GrantedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    GrantedByUserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Users_GrantedByUserId",
                        column: x => x.GrantedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AssignedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    AssignedByUserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectMembers",
                columns: table => new
                {
                    ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LeftAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectMembers", x => new { x.ProjectId, x.UserId });
                    table.ForeignKey(
                        name: "FK_ProjectMembers_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProjectMembers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Priority = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CompletedDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EstimatedHours = table.Column<int>(type: "INTEGER", precision: 8, scale: 2, nullable: false),
                    ActualHours = table.Column<int>(type: "INTEGER", precision: 8, scale: 2, nullable: false),
                    ProgressPercentage = table.Column<int>(type: "INTEGER", nullable: false),
                    ProjectId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AssignedTo = table.Column<Guid>(type: "TEXT", nullable: true),
                    ParentTaskId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    IsArchived = table.Column<bool>(type: "INTEGER", nullable: false),
                    AssignedUserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tasks_Tasks_ParentTaskId",
                        column: x => x.ParentTaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tasks_Users_AssignedUserId",
                        column: x => x.AssignedUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    OriginalFileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    FilePath = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    FileSize = table.Column<long>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    ProjectId = table.Column<Guid>(type: "TEXT", nullable: true),
                    TaskId = table.Column<Guid>(type: "TEXT", nullable: true),
                    UploadedBy = table.Column<Guid>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    AccessLevel = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Documents_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Documents_Users_UploadedBy",
                        column: x => x.UploadedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TaskAssignments",
                columns: table => new
                {
                    TaskId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AssignedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    AssignedByUserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskAssignments", x => new { x.TaskId, x.UserId });
                    table.ForeignKey(
                        name: "FK_TaskAssignments_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskAssignments_Users_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskAssignments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaskComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TaskId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Content = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    ParentCommentId = table.Column<Guid>(type: "TEXT", nullable: true),
                    IsEdited = table.Column<bool>(type: "INTEGER", nullable: false),
                    EditedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskComments_TaskComments_ParentCommentId",
                        column: x => x.ParentCommentId,
                        principalTable: "TaskComments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskComments_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TaskComments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Category", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "IsDeleted", "IsSystemPermission", "Name", "NormalizedName", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f501"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(3891), null, null, null, "View users", false, false, "Users.View", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f502"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(5935), null, null, null, "Create users", false, false, "Users.Create", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f503"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(5962), null, null, null, "Edit users", false, false, "Users.Edit", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f504"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(5996), null, null, null, "Delete users", false, false, "Users.Delete", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f505"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6002), null, null, null, "View projects", false, false, "Projects.View", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f506"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6009), null, null, null, "Create projects", false, false, "Projects.Create", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f507"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6015), null, null, null, "Edit projects", false, false, "Projects.Edit", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f508"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6021), null, null, null, "Delete projects", false, false, "Projects.Delete", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f509"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6027), null, null, null, "View tasks", false, false, "Tasks.View", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f510"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6032), null, null, null, "Create tasks", false, false, "Tasks.Create", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f511"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6038), null, null, null, "Edit tasks", false, false, "Tasks.Edit", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f512"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6049), null, null, null, "Delete tasks", false, false, "Tasks.Delete", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f513"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6055), null, null, null, "View documents", false, false, "Documents.View", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f514"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6060), null, null, null, "Upload documents", false, false, "Documents.Upload", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f515"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6065), null, null, null, "Download documents", false, false, "Documents.Download", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f516"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6070), null, null, null, "Delete documents", false, false, "Documents.Delete", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f517"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6075), null, null, null, "View reports", false, false, "Reports.View", "", null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f518"), null, new DateTime(2025, 8, 26, 18, 34, 44, 382, DateTimeKind.Utc).AddTicks(6080), null, null, null, "System administration", false, false, "System.Admin", "", null, null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "Description", "IsDeleted", "IsSystemRole", "Name", "NormalizedName", "Priority", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 384, DateTimeKind.Utc).AddTicks(2276), null, null, null, "Full system access with all permissions", false, true, "SuperAdmin", "SUPERADMIN", 100, null, null },
                    { new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 384, DateTimeKind.Utc).AddTicks(4234), null, null, null, "Manages projects and teams", false, true, "ProjectManager", "PROJECTMANAGER", 80, null, null },
                    { new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 384, DateTimeKind.Utc).AddTicks(4244), null, null, null, "Leads development teams", false, true, "TeamLead", "TEAMLEAD", 60, null, null },
                    { new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a504"), new DateTime(2025, 8, 26, 18, 34, 44, 384, DateTimeKind.Utc).AddTicks(4252), null, null, null, "Develops and maintains applications", false, true, "Developer", "DEVELOPER", 40, null, null },
                    { new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a505"), new DateTime(2025, 8, 26, 18, 34, 44, 384, DateTimeKind.Utc).AddTicks(4258), null, null, null, "External client with limited access", false, true, "Client", "CLIENT", 20, null, null }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "PermissionId", "RoleId", "CreatedAt", "CreatedBy", "DeletedAt", "DeletedBy", "GrantedAt", "GrantedBy", "GrantedByUserId", "Id", "IsDeleted", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f501"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 384, DateTimeKind.Utc).AddTicks(9235), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 384, DateTimeKind.Utc).AddTicks(9220), null, null, new Guid("18b4a1f7-ffb0-4d1f-8778-69edd4e38bfc"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f502"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(553), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(535), null, null, new Guid("9d5e98be-4f1e-4bf3-a6f6-2de6ddf8bddc"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f503"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(559), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(557), null, null, new Guid("43efba79-2b7a-4dc1-bd20-459631a8422e"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f504"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(563), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(561), null, null, new Guid("539ad2f5-66df-4d3b-bcec-b4c4e90da139"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f505"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(579), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(565), null, null, new Guid("46bf5ede-4e3d-4a43-8fe6-79db4e8bd3fe"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f506"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(596), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(581), null, null, new Guid("da325b20-896c-4667-aacf-56ea1e70ba2e"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f507"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(600), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(597), null, null, new Guid("34f8392b-42e5-44e7-855a-3ad74c13084d"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f508"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(603), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(601), null, null, new Guid("3a7cb354-6a0e-4ba8-ba48-887125d59968"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f509"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(606), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(605), null, null, new Guid("082ee2ab-cb7c-4f90-8f6c-7b231f9cd45e"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f510"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(652), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(649), null, null, new Guid("dca5d447-375f-477f-b4c2-53fe9250a799"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f511"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(655), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(653), null, null, new Guid("1a022355-0542-42b6-a2f7-bd704cc52a4d"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f512"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(659), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(657), null, null, new Guid("16d69042-173f-4c7c-919e-eef8e13fabe3"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f513"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(668), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(661), null, null, new Guid("075e35be-8fd5-4ede-b10e-5e1d5bb938fe"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f514"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(671), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(669), null, null, new Guid("2e14d10d-c965-439a-a3d0-213279db5cbc"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f515"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(674), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(672), null, null, new Guid("951a2d6d-bed6-4b8f-a43d-4992194b5063"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f516"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(677), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(675), null, null, new Guid("c6bd01dc-1988-4d19-8360-923318030274"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f517"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(680), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(678), null, null, new Guid("2ab1c51f-d1f5-4cc6-8b07-c939197e8531"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f518"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a501"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(683), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(681), null, null, new Guid("bcf31c0d-d79a-4fb3-a86b-7cb4e63f234e"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f501"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9049), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9038), null, null, new Guid("91538ccd-8c50-40a7-aab2-c6964f9bb3f3"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f505"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9350), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9346), null, null, new Guid("597e296c-0836-47ea-a0b7-90c0177cb42e"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f506"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9373), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9357), null, null, new Guid("9c7f4b56-de0c-48b2-888b-21d12d4fb8de"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f507"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9377), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9375), null, null, new Guid("0bebdbf4-6c32-443c-b789-bb3f9a904090"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f508"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9383), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9380), null, null, new Guid("cc3bb22b-a2d2-4522-878e-11fb73e3e1bd"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f509"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9387), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9385), null, null, new Guid("6011d57b-8af5-4198-9908-0c3e5b4daf54"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f510"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9392), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9390), null, null, new Guid("9293bcd8-54bc-417d-ba7c-e46e63542ff5"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f511"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9396), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9394), null, null, new Guid("6d3759e9-33eb-4160-943a-9004d48342c5"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f512"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9400), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9398), null, null, new Guid("cc641bf1-a87b-41c7-a197-09dcc498ca38"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f513"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9404), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9402), null, null, new Guid("c4cb02f5-b1f4-43ca-aee0-1b13b6a2ebe9"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f514"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9413), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9406), null, null, new Guid("4f4016de-651c-4d59-a2a9-7e8c63a9a5c1"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f515"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9417), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9415), null, null, new Guid("3fcc7bdc-c1e0-4edc-aeaf-a98816d6e973"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f516"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9421), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9419), null, null, new Guid("4b0d8c0c-425f-4f51-aa11-15cea17f11a6"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f517"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a502"), new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9425), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 385, DateTimeKind.Utc).AddTicks(9423), null, null, new Guid("bcb54ca2-c5f4-4a32-ac19-b776b4cad3e1"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f501"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2686), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2667), null, null, new Guid("26cfda13-7a1d-42fe-9afa-48c729fdc677"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f505"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2704), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2702), null, null, new Guid("0227e82e-1fc5-4ebd-9810-e71df2a335d1"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f509"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2708), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2706), null, null, new Guid("0b671153-4a57-42de-a708-5f2aa917ee89"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f510"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2713), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2710), null, null, new Guid("98af8478-f059-4f17-b817-db8044fc55c8"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f511"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2731), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2715), null, null, new Guid("290d9898-7a5b-4bb9-b761-78ce714fb46f"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f512"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2776), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2774), null, null, new Guid("0665c1fd-01ef-47d5-92e6-f417cf4168dc"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f513"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2781), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2779), null, null, new Guid("2bcde3c8-0f76-493d-a303-6b00967765c0"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f514"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2785), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2783), null, null, new Guid("e5d012fc-82ac-44f9-a00e-86d0fae79475"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f515"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2789), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2787), null, null, new Guid("24d4782f-46e1-4740-b87e-d91b5d259171"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f516"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a503"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2793), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(2791), null, null, new Guid("c0172c88-07a9-467f-b71c-74c145e01e03"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f505"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a504"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5220), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5216), null, null, new Guid("ff6e8cdd-cbde-4e9f-bdda-3e005bb77871"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f509"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a504"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5231), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5228), null, null, new Guid("0c37bde4-35e1-459c-a550-3a8019b3e7e3"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f511"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a504"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5242), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5233), null, null, new Guid("3a6893a5-981c-4dc6-8ff7-f29e8df357bd"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f513"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a504"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5247), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5245), null, null, new Guid("71c552df-7f9c-438a-96ad-f36350997c19"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f514"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a504"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5251), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(5249), null, null, new Guid("5de86b46-26cd-45a7-b5ac-8ee025268834"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f505"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a505"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7128), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7124), null, null, new Guid("44f16731-6c25-45a4-8e98-b230ea4bc75f"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f509"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a505"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7140), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7137), null, null, new Guid("4639e55c-1672-4989-a5b9-7618656e983c"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f513"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a505"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7144), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7142), null, null, new Guid("4c0c0824-11e6-4889-8fbc-dd4d97bb5fc1"), false, null, null },
                    { new Guid("a1b2c3d4-e5f6-7788-99a0-b1c2d3e4f517"), new Guid("b1c2d3e4-f5a6-7788-99b0-c1d2e3f4a505"), new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7149), null, null, null, new DateTime(2025, 8, 26, 18, 34, 44, 386, DateTimeKind.Utc).AddTicks(7147), null, null, new Guid("199334c0-fd1c-4eb2-9d39-4d2c065cb663"), false, null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Action",
                table: "AuditLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityType",
                table: "AuditLogs",
                column: "EntityType");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_ProjectId",
                table: "Documents",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_TaskId",
                table: "Documents",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_UploadedBy",
                table: "Documents",
                column: "UploadedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Name",
                table: "Permissions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProjectMembers_UserId",
                table: "ProjectMembers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Name",
                table: "Projects",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ProjectManagerId",
                table: "Projects",
                column: "ProjectManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Status",
                table: "Projects",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_GrantedByUserId",
                table: "RolePermissions",
                column: "GrantedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_AssignedByUserId",
                table: "TaskAssignments",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskAssignments_UserId",
                table: "TaskAssignments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskComments_ParentCommentId",
                table: "TaskComments",
                column: "ParentCommentId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskComments_TaskId",
                table: "TaskComments",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskComments_UserId",
                table: "TaskComments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedUserId",
                table: "Tasks",
                column: "AssignedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_DueDate",
                table: "Tasks",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_ParentTaskId",
                table: "Tasks",
                column: "ParentTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Priority",
                table: "Tasks",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_ProjectId",
                table: "Tasks",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_Status",
                table: "Tasks",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_AssignedByUserId",
                table: "UserRoles",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_AzureAdObjectId",
                table: "Users",
                column: "AzureAdObjectId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "ProjectMembers");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "TaskAssignments");

            migrationBuilder.DropTable(
                name: "TaskComments");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
