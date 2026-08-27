using System.Diagnostics;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Fetch active departments and doctors for landing page dropdowns & sliders safely
                var departments = await _context.Doctors
                    .Where(d => d.IsAvailable)
                    .Select(d => d.Department)
                    .Distinct()
                    .ToListAsync();

                var availableDoctors = await _context.Doctors
                    .Where(d => d.IsAvailable)
                    .ToListAsync();

                // Using ViewData to securely pass data to the landing view without binder exceptions
                ViewData["Departments"] = departments ?? new List<string>();
                ViewData["Doctors"] = availableDoctors ?? new List<Doctor>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching home page active doctors and departments.");

                // Fallback empty collections on database failure to prevent yellow screen of death
                ViewData["Departments"] = new List<string>();
                ViewData["Doctors"] = new List<Doctor>();
            }

            return View();
        }

        // ==========================================
        // DOCTOR PROFILE DETAILS PAGE (View Profile)
        // ==========================================
        public async Task<IActionResult> Doctors(int? id)
        {
            if (id == null || id.Value <= 0)
            {
                return RedirectToAction("Index");
            }

            try
            {
                // Fetch specific doctor details using the passed ID
                var doctor = await _context.Doctors
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.DoctorId == id.Value);

                if (doctor == null)
                {
                    return NotFound();
                }

                // Pass active departments for the modal dropdown on the profile page
                var departments = await _context.Doctors
                    .Where(d => d.IsAvailable)
                    .Select(d => d.Department)
                    .Distinct()
                    .ToListAsync();

                ViewData["Departments"] = departments ?? new List<string>();

                return View(doctor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching doctor profile details for ID: {Id}", id);
                return RedirectToAction("Index");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}