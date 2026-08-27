namespace HospitalManagementSystem.Services
{
    public interface IUhidService
    {
        Task<string> GenerateUhidAsync();
    }
}