using HospitalManagementSystem.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Services
{
    public class UhidService : IUhidService
    {
        private readonly ApplicationDbContext _context;

        public UhidService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateUhidAsync()
        {
            int year = DateTime.Now.Year;
            string prefix = $"HMSP{year}";

            // Fetch last generated patient UHID for current year
            var lastPatient = await _context.Patients
                .Where(p => p.UHID.StartsWith(prefix))
                .OrderByDescending(p => p.PatientId)
                .FirstOrDefaultAsync();

            if (lastPatient == null)
            {
                return $"{prefix}0001";
            }

            // Extract last sequence number and increment
            string lastSequence = lastPatient.UHID.Replace(prefix, "");
            if (int.TryParse(lastSequence, out int lastNumber))
            {
                return $"{prefix}{(lastNumber + 1):D4}";
            }

            return $"{prefix}0001";
        }
    }
}