using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher passwordHasher)
        {
            // Ensure Database is Created & Migrations Applied
            await context.Database.MigrateAsync();

            // 1. Seed Roles if Empty
            if (!await context.Roles.AnyAsync())
            {
                var roles = new List<Role>
                {
                    new Role { RoleName = "Admin" },
                    new Role { RoleName = "Doctor" },
                    new Role { RoleName = "Receptionist" },
                    new Role { RoleName = "Pharmacist" },
                    new Role { RoleName = "LabTechnician" }
                };
                await context.Roles.AddRangeAsync(roles);
                await context.SaveChangesAsync();
            }

            // 2. Seed Admin User if Empty
            if (!await context.Users.AnyAsync(u => u.Username == "admin"))
            {
                var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Admin");
                if (adminRole != null)
                {
                    var adminUser = new User
                    {
                        Username = "admin",
                        FullName = "System Administrator",
                        Email = "admin@lifecare.com",
                        Mobile = "9876543210",
                        PasswordHash = passwordHasher.HashPassword("Admin@123"),
                        RoleId = adminRole.RoleId,
                        IsActive = true
                    };
                    await context.Users.AddAsync(adminUser);
                    await context.SaveChangesAsync();
                }
            }

            // 3. Seed Sample Doctors if Empty
            if (!await context.Doctors.AnyAsync())
            {
                var doctors = new List<Doctor>
                {
                    new Doctor { FullName = "Dr. Amit Sharma", Department = "Cardiology", Qualification = "MBBS, MD (Cardio)", ConsultationFee = 800.00m, Phone = "9876500001", IsAvailable = true },
                    new Doctor { FullName = "Dr. Neha Verma", Department = "Neurology", Qualification = "MBBS, DM (Neuro)", ConsultationFee = 1000.00m, Phone = "9876500002", IsAvailable = true },
                    new Doctor { FullName = "Dr. Vivek Singh", Department = "Orthopedics", Qualification = "MBBS, MS (Ortho)", ConsultationFee = 700.00m, Phone = "9876500003", IsAvailable = true }
                };
                await context.Doctors.AddRangeAsync(doctors);
                await context.SaveChangesAsync();
            }
        }
    }
}