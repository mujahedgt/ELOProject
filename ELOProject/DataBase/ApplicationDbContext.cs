using Microsoft.EntityFrameworkCore;
using ELOProject.Models;

namespace ELOProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for each table
        public DbSet<School> Schools { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure School entity
            modelBuilder.Entity<School>(entity =>
            {
                entity.HasKey(e => e.SchoolId);
                entity.Property(e => e.SchoolName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.City).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Region).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ContactPerson).IsRequired().HasMaxLength(150);
                entity.Property(e => e.ContactEmail).IsRequired().HasMaxLength(150);
                entity.Property(e => e.ContactPhone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.RegistrationDate).HasDefaultValueSql("GETDATE()");

                // Index for faster searches
                entity.HasIndex(e => e.SchoolName);
                entity.HasIndex(e => e.ContactEmail);
            });

            // Configure Team entity
            modelBuilder.Entity<Team>(entity =>
            {
                entity.HasKey(e => e.TeamId);
                entity.Property(e => e.TeamName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.RegistrationDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                // Relationship: One School has many Teams
                entity.HasOne(e => e.School)
                    .WithMany(s => s.Teams)
                    .HasForeignKey(e => e.SchoolId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Index for team name searches
                entity.HasIndex(e => e.TeamName);
            });

            // Configure Student entity
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Grade).IsRequired().HasMaxLength(20);
                entity.Property(e => e.AssignedSkill).IsRequired().HasMaxLength(50);

                // Relationship: One Team has many Students
                entity.HasOne(e => e.Team)
                    .WithMany(t => t.Students)
                    .HasForeignKey(e => e.TeamId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Index for faster booth queries
                entity.HasIndex(e => new { e.TeamId, e.BoothNumber, e.OrderInBooth });

                // Check constraint for booth number
                entity.HasCheckConstraint("CK_Student_BoothNumber", "[BoothNumber] >= 1 AND [BoothNumber] <= 4");

                // Check constraint for age
                entity.HasCheckConstraint("CK_Student_Age", "[Age] >= 10 AND [Age] <= 18");
            });

            // Configure AdminUser entity
            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.HasKey(e => e.AdminId);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Role).HasMaxLength(50).HasDefaultValue("Admin");
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);

                // Unique username and email
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Seed data for AssignedSkill values
            // These values should match the booth assignments
        }
    }
}