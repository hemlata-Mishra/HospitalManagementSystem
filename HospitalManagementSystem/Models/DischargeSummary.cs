using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class DischargeSummary
    {
        [Key]
        public int DischargeSummaryId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int IPDAdmissionId { get; set; }

        public DateTime AdmissionDate { get; set; }
        public DateTime DischargeDate { get; set; } = DateTime.Now;

        public string Diagnosis { get; set; } = string.Empty;
        public string TreatmentGiven { get; set; } = string.Empty;
        public string AdviceOnDischarge { get; set; } = string.Empty;

        public int DoctorId { get; set; }
    }
}