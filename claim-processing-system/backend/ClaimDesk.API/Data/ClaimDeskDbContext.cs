using Microsoft.EntityFrameworkCore;
using ClaimDesk.API.Models;

namespace ClaimDesk.API.Data
{
    public class ClaimDeskDbContext : DbContext
    {
        public ClaimDeskDbContext(DbContextOptions<ClaimDeskDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimDocument> ClaimDocuments { get; set; }
        public DbSet<ClaimComment> ClaimComments { get; set; }
        public DbSet<ClaimStatusHistory> ClaimStatusHistories { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configurations
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.AzureAdObjectId).IsUnique();
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.AzureAdObjectId).HasMaxLength(50);
            });

            // Role configurations
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(255);
            });

            // Permission configurations
            modelBuilder.Entity<Permission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.Name, e.Module }).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(255);
                entity.Property(e => e.Module).IsRequired().HasMaxLength(50);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // UserRole configurations
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();
                
                entity.HasOne(e => e.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // RolePermission configurations
            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.RoleId, e.PermissionId }).IsUnique();
                
                entity.HasOne(e => e.Role)
                    .WithMany(r => r.RolePermissions)
                    .HasForeignKey(e => e.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Permission)
                    .WithMany(p => p.RolePermissions)
                    .HasForeignKey(e => e.PermissionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Claim configurations
            modelBuilder.Entity<Claim>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ClaimNumber).IsUnique();
                entity.Property(e => e.ClaimNumber).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.CreatedByUser)
                    .WithMany(u => u.CreatedClaims)
                    .HasForeignKey(e => e.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.AssignedToUser)
                    .WithMany(u => u.AssignedClaims)
                    .HasForeignKey(e => e.AssignedToUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ClaimDocument configurations
            modelBuilder.Entity<ClaimDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ContentType).HasMaxLength(100);
                
                entity.HasOne(e => e.Claim)
                    .WithMany(c => c.Documents)
                    .HasForeignKey(e => e.ClaimId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.UploadedBy)
                    .WithMany()
                    .HasForeignKey(e => e.UploadedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ClaimComment configurations
            modelBuilder.Entity<ClaimComment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Comment).IsRequired().HasMaxLength(2000);
                
                entity.HasOne(e => e.Claim)
                    .WithMany(c => c.Comments)
                    .HasForeignKey(e => e.ClaimId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.CreatedBy)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // AuditLog configurations
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TableName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Module).HasMaxLength(50);
                entity.Property(e => e.Details).HasMaxLength(2000);
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                
                entity.HasOne(e => e.User)
                    .WithMany(u => u.AuditLogs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Notification configurations
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Subject).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Recipient).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Module).HasMaxLength(50);
                entity.Property(e => e.ErrorMessage).HasMaxLength(500);
                
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasOne(e => e.Claim)
                    .WithMany()
                    .HasForeignKey(e => e.ClaimId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed initial data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Permissions
            var permissions = new List<Permission>
            {
                // Auth module permissions
                new Permission { Id = 1, Name = "auth.login", Description = "Login to system", Module = "auth" },
                new Permission { Id = 2, Name = "auth.logout", Description = "Logout from system", Module = "auth" },
                new Permission { Id = 3, Name = "auth.profile.view", Description = "View own profile", Module = "auth" },
                new Permission { Id = 4, Name = "auth.profile.edit", Description = "Edit own profile", Module = "auth" },

                // RBAC module permissions
                new Permission { Id = 5, Name = "rbac.users.view", Description = "View users", Module = "rbac" },
                new Permission { Id = 6, Name = "rbac.users.create", Description = "Create users", Module = "rbac" },
                new Permission { Id = 7, Name = "rbac.users.edit", Description = "Edit users", Module = "rbac" },
                new Permission { Id = 8, Name = "rbac.users.delete", Description = "Delete users", Module = "rbac" },
                new Permission { Id = 9, Name = "rbac.roles.view", Description = "View roles", Module = "rbac" },
                new Permission { Id = 10, Name = "rbac.roles.create", Description = "Create roles", Module = "rbac" },
                new Permission { Id = 11, Name = "rbac.roles.edit", Description = "Edit roles", Module = "rbac" },
                new Permission { Id = 12, Name = "rbac.roles.delete", Description = "Delete roles", Module = "rbac" },

                // Logging module permissions
                new Permission { Id = 13, Name = "logging.audit.view", Description = "View audit logs", Module = "logging" },
                new Permission { Id = 14, Name = "logging.audit.export", Description = "Export audit logs", Module = "logging" },

                // Notifications module permissions
                new Permission { Id = 15, Name = "notifications.send", Description = "Send notifications", Module = "notifications" },
                new Permission { Id = 16, Name = "notifications.view", Description = "View notifications", Module = "notifications" },
                new Permission { Id = 17, Name = "notifications.manage", Description = "Manage notification settings", Module = "notifications" },

                // Claims processing permissions
                new Permission { Id = 18, Name = "claims.view", Description = "View claims", Module = "claims" },
                new Permission { Id = 19, Name = "claims.create", Description = "Create claims", Module = "claims" },
                new Permission { Id = 20, Name = "claims.edit", Description = "Edit claims", Module = "claims" },
                new Permission { Id = 21, Name = "claims.delete", Description = "Delete claims", Module = "claims" },
                new Permission { Id = 22, Name = "claims.approve", Description = "Approve claims", Module = "claims" },
                new Permission { Id = 23, Name = "claims.assign", Description = "Assign claims", Module = "claims" }
            };

            modelBuilder.Entity<Permission>().HasData(permissions);

            // Seed Roles (renamed to simple set)
            var roles = new List<Role>
            {
                new Role { Id = 1, Name = "Administrator", Description = "Administrator with full access" },
                new Role { Id = 2, Name = "Claims Adjuster", Description = "Adjuster handling claims" },
                new Role { Id = 3, Name = "Customer", Description = "Customer submitting claims" }
            };

            modelBuilder.Entity<Role>().HasData(roles);

            // Seed default admin user
            var adminUser = new User
            {
                Id = "1",
                Email = "admin@techcorp.com",
                Name = "System Administrator",
                AzureAdObjectId = null,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            modelBuilder.Entity<User>().HasData(adminUser);

            // Assign Administrator role to admin user
            modelBuilder.Entity<UserRole>().HasData(new UserRole
            {
                Id = 1,
                UserId = "1",
                RoleId = 1,
                AssignedAt = DateTime.UtcNow,
                IsActive = true
            });

            // ClaimStatusHistory configurations
            modelBuilder.Entity<ClaimStatusHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ReasonCode).HasMaxLength(100);
                entity.Property(e => e.Comment).HasMaxLength(2000);

                entity.HasOne(e => e.Claim)
                    .WithMany()
                    .HasForeignKey(e => e.ClaimId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ChangedBy)
                    .WithMany()
                    .HasForeignKey(e => e.ChangedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Seed Role-Permission mappings
            var rolePermissions = new List<RolePermission>();
            int rpId = 1;

            // Administrator gets all permissions
            for (int permId = 1; permId <= 23; permId++)
            {
                rolePermissions.Add(new RolePermission
                {
                    Id = rpId++,
                    RoleId = 1,
                    PermissionId = permId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }

            // Claims Adjuster permissions
            var adjusterPermissions = new[] { 13, 16, 18, 20, 22, 23 };
            foreach (var permId in adjusterPermissions)
            {
                rolePermissions.Add(new RolePermission
                {
                    Id = rpId++,
                    RoleId = 2,
                    PermissionId = permId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }

            // Customer permissions
            var customerPermissions = new[] { 3, 4, 16, 18, 19 };
            foreach (var permId in customerPermissions)
            {
                rolePermissions.Add(new RolePermission
                {
                    Id = rpId++,
                    RoleId = 3,
                    PermissionId = permId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                });
            }

            modelBuilder.Entity<RolePermission>().HasData(rolePermissions);
        }
    }
}
