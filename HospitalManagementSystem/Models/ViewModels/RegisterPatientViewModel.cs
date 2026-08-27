namespace HospitalManagementSystem.Models.ViewModels
{
    public class RegisterPatientViewModel
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? FullName { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public int Age { get; set; }
    }
}