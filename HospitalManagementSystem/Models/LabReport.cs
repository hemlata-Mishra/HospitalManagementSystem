using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class LabReport
    {
        [Key]
        public int LabReportId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public virtual Patient? Patient { get; set; }

        [Required]
        public int LabTestId { get; set; }

        [ForeignKey("LabTestId")]
        public virtual LabTest? LabTest { get; set; }

        public DateTime TestDate { get; set; } = DateTime.Now;

        public string ResultSummary { get; set; } = string.Empty;
        public string NormalRange { get; set; } = string.Empty;

        public string Status { get; set; } = "Completed";
        public string Remarks { get; set; } = string.Empty;
    }
}