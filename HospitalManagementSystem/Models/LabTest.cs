using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class LabTest
    {
        [Key]
        public int LabTestId { get; set; }

        [Required]
        public string TestName { get; set; } = string.Empty;

        public string Department { get; set; } = "Pathology";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string NormalRange { get; set; } = string.Empty;
    }
}