using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Doctor Dashboard / Index
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(userRole) || (userRole != "Doctor" && userRole != "Admin"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // Fetch doctor directly using session UserId to avoid any mismatch
            var currentDoctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == sessionUserId);

            List<Appointment> appointments = new List<Appointment>();

            if (currentDoctor != null)
            {
                appointments = await _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .Where(a => a.DoctorId == currentDoctor.DoctorId)
                    .ToListAsync();
            }
            else if (userRole == "Admin")
            {
                appointments = await _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .ToListAsync();
            }

            ViewBag.IpatientsCount = await _context.Beds.Where(b => !b.IsAvailable).CountAsync();
            ViewBag.CriticalCount = await _context.PatientVitals.Where(v => v.Temperature > 100.4m || v.SpO2 < 95).CountAsync();
            ViewBag.DoctorImageUrl = currentDoctor?.ImageUrl ?? "";

            return View(appointments);
        }

        // ==========================================
        // OPD DESK WORKSTATION
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> OPDDesk()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(userRole) || (userRole != "Doctor" && userRole != "Admin"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var currentDoctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.UserId == sessionUserId);

            int doctorId = currentDoctor?.DoctorId ?? 8;

            // Load patients who have appointments with this specific doctor
            var assignedPatients = await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .Include(a => a.Patient)
                .Select(a => a.Patient)
                .Distinct()
                .ToListAsync();

            // Fallback if no specific appointment exists yet
            if (assignedPatients == null || !assignedPatients.Any())
            {
                assignedPatients = await _context.Patients
                    .OrderBy(p => p.FullName)
                    .ToListAsync();
            }

            ViewBag.Patients = assignedPatients;

            return View();
        }

        // AJAX: Fetch Patient Details & Latest Vitals for OPD Desk
        [HttpGet]
        public async Task<IActionResult> GetOPDPatientDetails(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return Json(new { success = false });
            }

            var latestVitals = await _context.PatientVitals
                .Where(v => v.PatientId == patientId)
                .OrderByDescending(v => v.RecordedAt)
                .FirstOrDefaultAsync();

            return Json(new
            {
                success = true,
                uhid = patient.UHID,
                age = patient.Age,
                gender = patient.Gender,
                mobile = patient.Mobile,
                temperature = latestVitals != null ? latestVitals.Temperature.ToString() + " °F" : "N/A",
                bp = latestVitals?.BloodPressure ?? "N/A",
                heartRate = latestVitals != null ? latestVitals.HeartRate.ToString() + " bpm" : "N/A",
                spo2 = latestVitals != null ? latestVitals.SpO2.ToString() + "%" : "N/A"
            });
        }

        // POST: Save Prescription / Consultation Notes to Database
        [HttpPost]
        public async Task<IActionResult> SavePrescription(int patientId, string diagnosis, string medications, string advice)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(userRole) || (userRole != "Doctor" && userRole != "Admin"))
            {
                return Json(new { success = false, message = "Unauthorized access." });
            }

            try
            {
                var currentDoctor = await _context.Doctors
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.UserId == sessionUserId);

                int doctorId = currentDoctor?.DoctorId ?? 8;

                var appointment = await _context.Appointments
                    .Where(a => a.PatientId == patientId && a.DoctorId == doctorId)
                    .OrderByDescending(a => a.AppointmentDate)
                    .FirstOrDefaultAsync();

                int appointmentId = appointment?.AppointmentId ?? 0;

                var newPrescription = new Prescription
                {
                    AppointmentId = appointmentId,
                    PatientId = patientId,
                    DoctorId = doctorId,
                    Diagnosis = diagnosis,
                    MedicinesList = medications,
                    Instructions = advice,
                    DatePrescribed = DateTime.Now
                };

                _context.Prescriptions.Add(newPrescription);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Prescription successfully saved to database!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // ==========================================
        // DOCTOR SCHEDULE WORKSTATION
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Schedule()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(userRole) || (userRole != "Doctor" && userRole != "Admin"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // Fetch doctor securely using Session UserId
            var currentDoctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == sessionUserId);

            int doctorId = currentDoctor?.DoctorId ?? 8;

            var doctorAppointments = await _context.Appointments
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            return View(doctorAppointments);
        }

        // ==========================================
        // DOCTOR: PATIENT MEDICAL HISTORY & ARCHIVE
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> PatientHistory(int? patientId)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(userRole) || (userRole != "Doctor" && userRole != "Admin"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var currentDoctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.UserId == sessionUserId);

            int doctorId = currentDoctor?.DoctorId ?? 8;

            // Load patients related to this doctor, with fallback to all patients
            var assignedPatients = await _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .Include(a => a.Patient)
                .Select(a => a.Patient)
                .Distinct()
                .ToListAsync();

            if (assignedPatients == null || !assignedPatients.Any())
            {
                assignedPatients = await _context.Patients
                    .OrderBy(p => p.FullName)
                    .ToListAsync();
            }

            ViewBag.Patients = assignedPatients;

            List<Prescription> prescriptions = new List<Prescription>();
            Patient? selectedPatient = null;

            if (patientId.HasValue && patientId.Value > 0)
            {
                selectedPatient = await _context.Patients.FindAsync(patientId.Value);

                prescriptions = await _context.Prescriptions
                    .Where(p => p.PatientId == patientId.Value)
                    .OrderByDescending(p => p.DatePrescribed)
                    .ToListAsync();
            }

            ViewBag.SelectedPatient = selectedPatient;
            return View(prescriptions);
        }
    }
}