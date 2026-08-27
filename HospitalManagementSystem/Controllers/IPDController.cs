using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    public class IPDController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IPDController(ApplicationDbContext context)
        {
            _context = context;
        }

        // IPD Admissions List
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Doctor" && userRole != "Nurse"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var beds = await _context.Beds.Include(b => b.Patient).ToListAsync();
            return View(beds);
        }

        // Admit Patient View
        public async Task<IActionResult> Admit()
        {
            ViewBag.Patients = await _context.Patients.ToListAsync();
            ViewBag.AvailableBeds = await _context.Beds.Where(b => b.IsAvailable).ToListAsync();
            return View();
        }

        // Admit Patient POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Admit(int bedId, int patientId)
        {
            var bed = await _context.Beds.FindAsync(bedId);
            if (bed != null)
            {
                bed.PatientId = patientId;
                bed.IsAvailable = false;
                _context.Update(bed);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Admit));
        }
    }
}