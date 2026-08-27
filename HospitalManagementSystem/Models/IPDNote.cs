using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalManagementSystem.Models
{
    public class IPDNote
    {
        [Key]
        public int NoteId { get; set; }

        public int BedId { get; set; }
        [ForeignKey("BedId")]
        public virtual Bed? Bed { get; set; }

        public string PatientUHID { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;

        public string NoteContent { get; set; } = string.Empty;
        public string RecordedBy { get; set; } = string.Empty;
        public DateTime RecordedAt { get; set; } = DateTime.Now;
    }
}