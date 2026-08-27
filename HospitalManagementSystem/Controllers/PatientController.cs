using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    public class PatientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. PATIENTS LIST / DASHBOARD
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null || string.IsNullOrEmpty(roleName))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // If logged-in user is a Patient, show only their specific portal profile
            if (roleName == "Patient")
            {
                var userFullName = HttpContext.Session.GetString("FullName");
                var currentPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.FullName == userFullName || p.Mobile == userFullName);

                if (currentPatient == null)
                {
                    currentPatient = await _context.Patients.OrderByDescending(p => p.PatientId).FirstOrDefaultAsync();
                }

                ViewBag.IsPatient = true;

                if (currentPatient != null)
                {
                    ViewBag.AppointmentCount = await _context.Appointments.CountAsync(a => a.PatientId == currentPatient.PatientId);
                    ViewBag.PrescriptionCount = await _context.Prescriptions.CountAsync(p => p.PatientId == currentPatient.PatientId);
                }
                else
                {
                    ViewBag.AppointmentCount = 0;
                    ViewBag.PrescriptionCount = 0;
                }

                return View(currentPatient != null ? new List<Patient> { currentPatient } : new List<Patient>());
            }

            // For Hospital Staff (Admin, Receptionist, Doctor, Nurse, etc.), show full patients directory
            var patients = await _context.Patients
                .OrderByDescending(p => p.PatientId)
                .ToListAsync();

            ViewBag.TotalPatientsCount = patients.Count;
            ViewBag.IsPatient = false;

            return View(patients);
        }

        // ==========================================
        // 2. MEDICAL HISTORY & PRESCRIPTIONS VIEW (Role-Specific Filter)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> History()
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            var userId = HttpContext.Session.GetInt32("UserId");
            var userFullName = HttpContext.Session.GetString("FullName");

            if (userId == null || string.IsNullOrEmpty(roleName))
            {
                return RedirectToAction("SignIn", "Account");
            }

            List<Prescription> prescriptions = new List<Prescription>();

            try
            {
                if (roleName == "Patient")
                {
                    var currentPatient = await _context.Patients
                        .FirstOrDefaultAsync(p => p.FullName == userFullName || p.Mobile == userFullName);

                    if (currentPatient == null)
                    {
                        currentPatient = await _context.Patients.OrderByDescending(p => p.PatientId).FirstOrDefaultAsync();
                    }

                    if (currentPatient != null)
                    {
                        prescriptions = await _context.Prescriptions
                            .Where(p => p.PatientId == currentPatient.PatientId)
                            .OrderByDescending(p => p.DatePrescribed)
                            .ToListAsync();
                    }
                }
                else
                {
                    prescriptions = await _context.Prescriptions
                        .OrderByDescending(p => p.DatePrescribed)
                        .ToListAsync();
                }

                foreach (var p in prescriptions)
                {
                    if (p.DoctorId > 0 && p.Doctor == null)
                    {
                        p.Doctor = await _context.Doctors.FindAsync(p.DoctorId);
                    }
                    if (p.PatientId > 0 && p.Patient == null)
                    {
                        p.Patient = await _context.Patients.FindAsync(p.PatientId);
                    }
                }
            }
            catch (Exception)
            {
                prescriptions = new List<Prescription>();
            }

            return View(prescriptions);
        }

        // ==========================================
        // 3. REGISTER PATIENT (GET VIEW)
        // ==========================================
        [HttpGet]
        public IActionResult Register()
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            if (string.IsNullOrEmpty(roleName))
            {
                return RedirectToAction("SignIn", "Account");
            }

            return View();
        }

        // ==========================================
        // 4. REGISTER PATIENT (POST ACTION) - Updated
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Patient patient)
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            if (string.IsNullOrEmpty(roleName))
            {
                return RedirectToAction("SignIn", "Account");
            }

            if (string.IsNullOrEmpty(patient.UHID))
            {
                patient.UHID = "UHID-" + Random.Shared.Next(100000, 999999).ToString();
            }

            patient.CreatedAt = DateTime.Now;

            if (ModelState.IsValid)
            {
                // 1. Save to Patients Table first
                _context.Patients.Add(patient);
                await _context.SaveChangesAsync(); // Generates PatientId

                // 2. Ensure Patient Role Exists
                var patientRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Patient");
                if (patientRole == null)
                {
                    patientRole = new Role { RoleName = "Patient" };
                    _context.Roles.Add(patientRole);
                    await _context.SaveChangesAsync();
                }

                // 3. Automatically create corresponding User account so they can login with Mobile/Name & Password
                string generatedUsername = patient.FullName.ToLower().Replace(" ", "") + Random.Shared.Next(10, 99);

                // Check if user already exists with this mobile
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Mobile == patient.Mobile);
                if (existingUser == null)
                {
                    var newUser = new User
                    {
                        UserId = patient.PatientId, // Keep IDs synced
                        FullName = patient.FullName,
                        Username = generatedUsername,
                        Email = generatedUsername + "@lifecare.com",
                        Mobile = patient.Mobile ?? string.Empty,
                        PasswordHash = "Patient@123", // Default secure temporary password
                        RoleId = patientRole.RoleId,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    // Using Identity Insert safe approach or let EF handle it
                    try
                    {
                        _context.Users.Add(newUser);
                        await _context.SaveChangesAsync();
                    }
                    catch
                    {
                        // Fallback if ID identity clash occurs
                        newUser.UserId = 0;
                        _context.Users.Add(newUser);
                        await _context.SaveChangesAsync();
                    }
                }

                TempData["SuccessMessage"] = $"Patient registered successfully! Assigned UHID: {patient.UHID}";

                if (roleName == "Receptionist" || roleName == "Admin")
                {
                    return RedirectToAction(nameof(Index));
                }

                return RedirectToAction("SignIn", "Account");
            }

            return View(patient);
        }
    }
}