using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class PatientVitals
    {
        [Key]
        public int VitalId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

        [Required]
        [StringLength(20)]
        public string BloodPressure { get; set; } = string.Empty; // e.g., "120/80"

        [Required]
        public decimal Temperature { get; set; } // in Fahrenheit or Celsius (e.g., 98.6)

        [Required]
        public int HeartRate { get; set; } // Beats per minute (BPM)

        [Required]
        public int RespiratoryRate { get; set; } // Breaths per minute

        [Required]
        public decimal SpO2 { get; set; } // Oxygen saturation percentage (e.g., 98)

        public decimal BloodSugar { get; set; } // mg/dL (Optional / Regular check)

        [StringLength(500)]
        public string Notes { get; set; } = string.Empty; // Additional observations

        public DateTime RecordedAt { get; set; } = DateTime.Now;
    }
}