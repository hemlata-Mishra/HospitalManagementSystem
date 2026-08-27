using System.ComponentModel.DataAnnotations;



namespace HospitalManagementSystem.Models

{

    public class Patient

    {

        [Key]

        public int PatientId { get; set; }



        [Required, MaxLength(30)]

        public string UHID { get; set; } = string.Empty; // e.g., HMSP20260001



        [Required, MaxLength(100)]

        public string FullName { get; set; } = string.Empty;



        public int Age { get; set; }



        [Required, MaxLength(10)]

        public string Gender { get; set; } = string.Empty;



        [MaxLength(5)]

        public string BloodGroup { get; set; } = string.Empty;



        [Required, Phone, MaxLength(15)]

        public string Mobile { get; set; } = string.Empty;



        [MaxLength(250)]

        public string Address { get; set; } = string.Empty;



        [Phone, MaxLength(15)]

        public string EmergencyContact { get; set; } = string.Empty;



        public DateTime CreatedAt { get; set; } = DateTime.Now;



        // Navigation Property

        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    }

}