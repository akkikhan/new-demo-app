using Microsoft.EntityFrameworkCore;
using TechCorp.ProjectManager.Domain.Entities;

namespace TechCorp.ProjectManager.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<ProjectTask> Tasks { get; set; }
        public DbSet<TaskAssignment> TaskAssignments { get; set; }
        public DbSet<TaskComment> TaskComments { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure entity relationships and constraints
            ConfigureUserEntity(modelBuilder);
            ConfigureRoleEntity(modelBuilder);
            ConfigureUserRoleEntity(modelBuilder);
            ConfigurePermissionEntity(modelBuilder);
            ConfigureRolePermissionEntity(modelBuilder);
            ConfigureProjectEntity(modelBuilder);
            ConfigureProjectMemberEntity(modelBuilder);
            ConfigureTaskEntity(modelBuilder);
            ConfigureTaskAssignmentEntity(modelBuilder);
            ConfigureDocumentEntity(modelBuilder);
            ConfigureAuditLogEntity(modelBuilder);
            ConfigureNotificationEntity(modelBuilder);
        }

        private void ConfigureUserEntity(ModelBuilder modelBuilder)
        {
            var user = modelBuilder.Entity<User>();
            
            user.HasKey(u => u.Id);
            user.Property(u => u.Email).IsRequired().HasMaxLength(255);
            user.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
            user.Property(u => u.LastName).IsRequired().HasMaxLength(100);
            user.Property(u => u.AzureAdId).HasMaxLength(100);
            user.Property(u => u.AzureAdTenantId).HasMaxLength(100);
            
            user.HasIndex(u => u.Email).IsUnique();
            user.HasIndex(u => u.AzureAdId);
        }

        private void ConfigureRoleEntity(ModelBuilder modelBuilder)
        {
            var role = modelBuilder.Entity<Role>();
            
            role.HasKey(r => r.Id);
            role.Property(r => r.Name).IsRequired().HasMaxLength(100);
            role.Property(r => r.NormalizedName).HasMaxLength(100);
            
            role.HasIndex(r => r.Name).IsUnique();
        }

        private void ConfigureUserRoleEntity(ModelBuilder modelBuilder)
        {
            var userRole = modelBuilder.Entity<UserRole>();
            
            userRole.HasKey(ur => ur.Id);
            
            userRole.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            userRole.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
                
            userRole.HasIndex(ur => new { ur.UserId, ur.RoleId })
                .IsUnique();
        }

        private void ConfigurePermissionEntity(ModelBuilder modelBuilder)
        {
            var permission = modelBuilder.Entity<Permission>();
            
            permission.HasKey(p => p.Id);
            permission.Property(p => p.Name).IsRequired().HasMaxLength(100);
            
            permission.HasIndex(p => p.Name).IsUnique();
        }

        private void ConfigureRolePermissionEntity(ModelBuilder modelBuilder)
        {
            var rolePermission = modelBuilder.Entity<RolePermission>();
            
            rolePermission.HasKey(rp => rp.Id);
            
            rolePermission.HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
            
            rolePermission.HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
                
            rolePermission.HasIndex(rp => new { rp.RoleId, rp.PermissionId })
                .IsUnique();
        }

        private void ConfigureProjectEntity(ModelBuilder modelBuilder)
        {
            var project = modelBuilder.Entity<Project>();
            
            project.HasKey(p => p.Id);
            project.Property(p => p.Name).IsRequired().HasMaxLength(200);
            
            // Configure relationships
            project.HasOne(p => p.ProjectManager)
                .WithMany(u => u.ManagedProjects)
                .HasForeignKey(p => p.ProjectManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigureProjectMemberEntity(ModelBuilder modelBuilder)
        {
            var projectMember = modelBuilder.Entity<ProjectMember>();
            
            projectMember.HasKey(pm => pm.Id);
            
            projectMember.HasOne(pm => pm.Project)
                .WithMany(p => p.ProjectMembers)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            projectMember.HasOne(pm => pm.User)
                .WithMany()
                .HasForeignKey(pm => pm.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureTaskEntity(ModelBuilder modelBuilder)
        {
            var task = modelBuilder.Entity<ProjectTask>();
            
            task.HasKey(t => t.Id);
            task.Property(t => t.Title).IsRequired().HasMaxLength(200);
            
            task.HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        private void ConfigureTaskAssignmentEntity(ModelBuilder modelBuilder)
        {
            var taskAssignment = modelBuilder.Entity<TaskAssignment>();
            
            taskAssignment.HasKey(ta => ta.Id);
            
            taskAssignment.HasOne(ta => ta.Task)
                .WithMany(t => t.TaskAssignments)
                .HasForeignKey(ta => ta.TaskId)
                .OnDelete(DeleteBehavior.Cascade);
            
            taskAssignment.HasOne(ta => ta.AssignedTo)
                .WithMany()
                .HasForeignKey(ta => ta.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            taskAssignment.HasOne(ta => ta.AssignedBy)
                .WithMany()
                .HasForeignKey(ta => ta.AssignedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            taskAssignment.Property(ta => ta.AssignedDate)
                .IsRequired();
                
            taskAssignment.HasIndex(ta => new { ta.TaskId, ta.AssignedToUserId })
                .IsUnique();
        }

        private void ConfigureDocumentEntity(ModelBuilder modelBuilder)
        {
            var document = modelBuilder.Entity<Document>();
            
            document.HasKey(d => d.Id);
            document.Property(d => d.FileName).IsRequired().HasMaxLength(255);
            document.Property(d => d.FilePath).IsRequired().HasMaxLength(500);
            
            document.HasOne(d => d.UploadedBy)
                .WithMany()
                .HasForeignKey(d => d.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigureAuditLogEntity(ModelBuilder modelBuilder)
        {
            var auditLog = modelBuilder.Entity<AuditLog>();
            
            auditLog.HasKey(a => a.Id);
            auditLog.Property(a => a.Action).IsRequired().HasMaxLength(100);
            auditLog.Property(a => a.TableName).IsRequired().HasMaxLength(100);
            auditLog.Property(a => a.UserEmail).IsRequired().HasMaxLength(255);
            
            auditLog.HasOne(a => a.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private void ConfigureNotificationEntity(ModelBuilder modelBuilder)
        {
            var notification = modelBuilder.Entity<Notification>();
            
            notification.HasKey(n => n.Id);
            notification.Property(n => n.Title).IsRequired().HasMaxLength(200);
            notification.Property(n => n.Message).IsRequired().HasMaxLength(1000);
            
            notification.HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        public async Task SeedDefaultDataAsync()
        {
            if (!Users.Any())
            {
                // Create default admin user
                var adminUser = new User
                {
                    Id = Guid.NewGuid(),
                    Email = "admin@techcorp.com",
                    FirstName = "System",
                    LastName = "Administrator",
                    Department = "IT",
                    JobTitle = "System Administrator",
                    IsActive = true,
                    Status = Domain.Enums.UserStatus.Active,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Create default roles
                var adminRole = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    Description = "System Administrator",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var managerRole = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = "Manager",
                    NormalizedName = "MANAGER",
                    Description = "Project Manager",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var userRole = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = "User",
                    NormalizedName = "USER",
                    Description = "Regular User",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Create default permissions
                var permissions = new[]
                {
                    new Permission { Id = Guid.NewGuid(), Name = "users.read", Description = "Read users", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new Permission { Id = Guid.NewGuid(), Name = "users.write", Description = "Write users", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new Permission { Id = Guid.NewGuid(), Name = "projects.read", Description = "Read projects", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new Permission { Id = Guid.NewGuid(), Name = "projects.write", Description = "Write projects", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new Permission { Id = Guid.NewGuid(), Name = "tasks.read", Description = "Read tasks", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new Permission { Id = Guid.NewGuid(), Name = "tasks.write", Description = "Write tasks", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
                };

                await Users.AddAsync(adminUser);
                await Roles.AddRangeAsync(adminRole, managerRole, userRole);
                await Permissions.AddRangeAsync(permissions);

                // Assign admin role to admin user
                await UserRoles.AddAsync(new UserRole
                {
                    Id = Guid.NewGuid(),
                    UserId = adminUser.Id,
                    RoleId = adminRole.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });

                // Assign all permissions to admin role
                foreach (var permission in permissions)
                {
                    await RolePermissions.AddAsync(new RolePermission
                    {
                        Id = Guid.NewGuid(),
                        RoleId = adminRole.Id,
                        PermissionId = permission.Id,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                await SaveChangesAsync();
            }
        }
    }
}
