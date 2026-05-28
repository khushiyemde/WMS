using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using WMS.Domain.Entities;

namespace WMS.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(WMSDbContext context)
        {
            // -- Roles -----------------------------------------
            if (!await context.Roles.AnyAsync())
            {
                context.Roles.AddRange(
                    new Role { RoleId = 1, RoleName = "Admin",    Description = "System Administrator" },
                    new Role { RoleId = 2, RoleName = "Manager",  Description = "Department Manager"   },
                    new Role { RoleId = 3, RoleName = "Employee", Description = "Regular Employee"      }
                );
                await context.SaveChangesAsync();
                Console.WriteLine("[Seeder] Roles seeded.");
            }
            else
            {
                Console.WriteLine("[Seeder] Roles already exist. Skipping.");
            }

            // -- Departments -----------------------------------
            if (!await context.Departments.AnyAsync())
            {
                context.Departments.AddRange(
                    new Department { DepartmentId = 1, DepartmentName = "HR",         Description = "Human Resources",        CreatedOn = DateTime.Now },
                    new Department { DepartmentId = 2, DepartmentName = "IT",         Description = "Information Technology", CreatedOn = DateTime.Now },
                    new Department { DepartmentId = 3, DepartmentName = "Finance",    Description = "Finance Department",     CreatedOn = DateTime.Now },
                    new Department { DepartmentId = 4, DepartmentName = "Operations", Description = "Operations Department",  CreatedOn = DateTime.Now }
                );
                await context.SaveChangesAsync();
                Console.WriteLine("[Seeder] Departments seeded.");
            }
            else
            {
                Console.WriteLine("[Seeder] Departments already exist. Skipping.");
            }

            // -- Default Admin User ----------------------------
            if (!await context.UserLogins.AnyAsync(u => u.Username == "admin"))
            {
                context.UserLogins.Add(new UserLogin
                {
                    Username     = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    RoleId       = 1,
                    EmployeeId   = null
                });
                await context.SaveChangesAsync();
                Console.WriteLine("[Seeder] Default admin user seeded. Username: admin | Password: Admin@123");
            }
            else
            {
                Console.WriteLine("[Seeder] Admin user already exists. Skipping.");
            }

            // -- Default Manager User --------------------------
            if (!await context.UserLogins.AnyAsync(u => u.Username == "manager"))
            {
                context.UserLogins.Add(new UserLogin
                {
                    Username     = "manager",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager@123"),
                    RoleId       = 2,
                    EmployeeId   = null
                });
                await context.SaveChangesAsync();
                Console.WriteLine("[Seeder] Default manager user seeded. Username: manager | Password: Manager@123");
            }
            else
            {
                Console.WriteLine("[Seeder] Manager user already exists. Skipping.");
            }
        }
    }
}
