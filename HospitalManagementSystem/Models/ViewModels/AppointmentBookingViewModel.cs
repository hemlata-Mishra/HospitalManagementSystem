using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models.ViewModels
{
    public class AppointmentBookingViewModel
    {
        [Required(ErrorMessage = "Patient Name is required")]
        [Display(Name = "Full Name")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required")]
        [Phone(ErrorMessage = "Invalid Mobile Number")]
        public string Mobile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required")]
        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a Doctor")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Appointment Date is required")]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; } = DateTime.Today;
    }
}