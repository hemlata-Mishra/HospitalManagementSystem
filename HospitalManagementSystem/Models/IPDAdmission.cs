using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class IPDAdmission
    {
        [Key]
        public int IPDAdmissionId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int BedId { get; set; }

        public DateTime AdmissionDate { get; set; } = DateTime.Now;
        public DateTime? DischargeDate { get; set; }

        [Required]
        public string Status { get; set; } = "Admitted"; // Admitted, Discharged

        public int PrimaryDoctorId { get; set; }
        public string InitialDiagnosis { get; set; } = string.Empty;
    }
}