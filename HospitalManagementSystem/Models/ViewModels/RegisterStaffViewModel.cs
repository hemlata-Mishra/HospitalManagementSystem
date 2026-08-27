namespace HospitalManagementSystem.Models.ViewModels
{
    public class RegisterStaffViewModel
    {
        public int RoleId { get; set; }
        public string? FullName { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Password { get; set; }
        public string? Shift { get; set; }

        // Doctor Specific
        public string? Specialization { get; set; }
        public string? LicenseNumber { get; set; }
        public string? Qualification { get; set; }
        public decimal? ConsultationFee { get; set; }
        public string? CabinNumber { get; set; }
        public IFormFile? DoctorImage { get; set; }

        // Nurse Specific
        public string? NursingLicense { get; set; }
        public string? AssignedWard { get; set; }

        // Pharmacist Specific
        public string? PharmacyRegNo { get; set; }
        public string? PharmacyCounter { get; set; }

        // Lab Tech Specific
        public string? LabSpecialty { get; set; }
        public string? LabRoom { get; set; }

        // Receptionist Specific
        public string? CounterNo { get; set; }
        public string? IntercomExt { get; set; }
    }
}