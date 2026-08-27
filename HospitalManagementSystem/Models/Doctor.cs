using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        public int? UserId { get; set; } // Made nullable to prevent foreign key conflicts

        [ForeignKey("UserId")]
        public virtual User? User { get; set; } // Navigation property

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Department { get; set; } = string.Empty; // Cardiology, Neurology, etc.

        // Added/Mapped properties for Onboarding & UI Cards
        [MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [MaxLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Qualification { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ConsultationFee { get; set; } = 500.00m;

        [MaxLength(20)]
        public string CabinNumber { get; set; } = string.Empty;

        [MaxLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        // Navigation Property
        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}