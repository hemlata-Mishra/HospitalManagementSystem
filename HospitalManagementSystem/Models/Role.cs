using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required, MaxLength(50)]
        public string RoleName { get; set; } = string.Empty; // Admin, Doctor, Receptionist, Pharmacist, Nurse, LabTech

        // Navigation Property
        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}