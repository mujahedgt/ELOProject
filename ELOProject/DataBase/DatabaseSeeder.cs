using ELOProject.Data;
using ELOProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ELOProject.Helpers
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAdminUser(ApplicationDbContext context)
        {
            // Check if any admin users exist
            if (!await context.AdminUsers.AnyAsync())
            {
                var defaultAdmin = new AdminUser
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), // Default password
                    FullName = "System Administrator",
                    Email = "admin@eloproject.com",
                    CreatedDate = DateTime.Now,
                    IsActive = true,
                    Role = "SuperAdmin"
                };

                context.AdminUsers.Add(defaultAdmin);
                await context.SaveChangesAsync();

                Console.WriteLine("✓ Default admin user created successfully!");
                Console.WriteLine("Username: admin");
                Console.WriteLine("Password: Admin@123");
                Console.WriteLine("Please change the password after first login!");
            }
        }
    }
}