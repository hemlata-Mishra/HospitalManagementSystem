using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Bed
    {
        [Key] // Primary Key Marker
        public int BedId { get; set; }

        [Required]
        public string BedNumber { get; set; } = string.Empty;

        [Required]
        public string WardType { get; set; } = string.Empty; // General, Semi-Private, Deluxe, ICU, Emergency

        public bool IsAvailable { get; set; } = true; // Tracks real-time availability

        public int? PatientId { get; set; } // Tracks assigned patient

        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PricePerDay { get; set; }

        [StringLength(255)]
        public string? ImageUrl { get; set; } // Stores bed/ward image path
    }
}