using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace HospitalManagementSystem.Controllers
{
    public class NursingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NursingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. Nursing Dashboard / Vitals Index
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse" && userRole != "Doctor"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var vitalsList = await _context.PatientVitals
                .Include(v => v.Patient)
                .OrderByDescending(v => v.RecordedAt)
                .ToListAsync();

            ViewBag.TotalVitalsRecorded = vitalsList.Count;
            ViewBag.ActiveWardsCount = await _context.Beds.CountAsync(b => !b.IsAvailable);

            return View(vitalsList);
        }

        // ==========================================
        // 2. GET: RecordVitals (Displays VitalsEntry.cshtml)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> RecordVitals()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse" && userRole != "Doctor"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            ViewBag.Patients = await _context.Patients
                .OrderBy(p => p.FullName)
                .ToListAsync();

            return View("VitalsEntry");
        }

        // ==========================================
        // 2.1 AJAX: Get Patient Details & Recent Vitals
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetPatientDetails(int patientId)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse" && userRole != "Doctor"))
            {
                return Json(new { success = false });
            }

            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null) return Json(new { success = false });

            var recentVitals = await _context.PatientVitals
                .Where(v => v.PatientId == patientId)
                .OrderByDescending(v => v.RecordedAt)
                .Take(3)
                .ToListAsync();

            return Json(new
            {
                success = true,
                uhid = patient.UHID,
                mobile = patient.Mobile,
                gender = patient.Gender,
                age = patient.Age,
                vitalsHistory = recentVitals
            });
        }

        // ==========================================
        // 3. POST: RecordVitals (Process & Save Vitals)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordVitals(PatientVitals vitals)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse" && userRole != "Doctor"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            try
            {
                vitals.RecordedAt = DateTime.Now;
                _context.PatientVitals.Add(vitals);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Patient vital signs have been successfully recorded in the clinical log!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while saving vitals: " + ex.Message);
            }

            ViewBag.Patients = await _context.Patients.OrderBy(p => p.FullName).ToListAsync();
            return View("VitalsEntry", vitals);
        }

        // ==========================================
        // 4. IPD Care Chart Management Action (Updated with Prescriptions)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> IPDCareChart()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse" && userRole != "Doctor"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // Fetching active IPD admissions and bed assignments
            var activeAdmissions = await _context.Beds
                .Include(b => b.Patient)
                .Where(b => !b.IsAvailable)
                .ToListAsync();

            // Fetching doctor prescriptions to display directly in the nursing station / care chart view
            var prescriptions = await _context.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .OrderByDescending(p => p.DatePrescribed)
                .ToListAsync();

            ViewBag.PatientPrescriptions = prescriptions;

            return View(activeAdmissions);
        }

        // ==========================================
        // 4.1 POST: Save IPD Care Notes from Modal
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> SaveIPDNote(int bedId, string patientUhid, string patientName, string noteContent)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse" && userRole != "Doctor"))
            {
                return Json(new { success = false, message = "Unauthorized access." });
            }

            if (string.IsNullOrWhiteSpace(noteContent))
            {
                return Json(new { success = false, message = "Note content cannot be empty." });
            }

            try
            {
                var staffName = HttpContext.Session.GetString("FullName") ?? "Staff";

                var newNote = new IPDNote
                {
                    BedId = bedId,
                    PatientUHID = patientUhid ?? "N/A",
                    PatientName = patientName ?? "Unknown",
                    NoteContent = noteContent,
                    RecordedBy = $"{staffName} ({userRole})",
                    RecordedAt = DateTime.Now
                };

                _context.IPDNotes.Add(newNote);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Clinical note securely saved to database!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error saving note: " + ex.Message });
            }
        }

        // ==========================================
        // 5. Nursing Bed Matrix & Ward Supervision Action
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> BedMatrix()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var bedsList = await _context.Beds
                .Include(b => b.Patient)
                .ToListAsync();

            return View(bedsList);
        }
    }
}