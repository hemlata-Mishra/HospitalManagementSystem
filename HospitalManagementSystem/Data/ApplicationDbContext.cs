using Microsoft.EntityFrameworkCore;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Bed> Beds { get; set; }
        public DbSet<Billing> Billings { get; set; }
        public DbSet<BillingItem> BillingItems { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<LabTest> LabTests { get; set; }
        public DbSet<LabReport> LabReports { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PatientVitals> PatientVitals { get; set; }

        // Newly added IPD Management DbSets
        public DbSet<IPDAdmission> IPDAdmissions { get; set; }
        public DbSet<IPDNote> IPDNotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Initial Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "Doctor" },
                new Role { RoleId = 3, RoleName = "Receptionist" },
                new Role { RoleId = 4, RoleName = "Pharmacist" },
                new Role { RoleId = 5, RoleName = "LabTechnician" }
            );

            // Decimal Precision Configurations for SQL Server Warnings Fix
            modelBuilder.Entity<Bed>()
                .Property(b => b.PricePerDay)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PatientVitals>()
                .Property(v => v.BloodSugar)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PatientVitals>()
                .Property(v => v.SpO2)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PatientVitals>()
                .Property(v => v.Temperature)
                .HasColumnType("decimal(18,2)");
        }
    }
}