using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class Prescription
    {
        [Key]
        public int PrescriptionId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [ForeignKey("DoctorId")]
        public virtual Doctor? Doctor { get; set; }

        public DateTime DatePrescribed { get; set; } = DateTime.Now;

        public string Diagnosis { get; set; } = string.Empty;
        public string MedicinesList { get; set; } = string.Empty; // e.g. "Paracetamol 500mg, Amoxicillin"
        public string Instructions { get; set; } = string.Empty;
    }
}