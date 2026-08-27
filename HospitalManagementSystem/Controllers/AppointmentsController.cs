using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Models.ViewModels;
using HospitalManagementSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUhidService _uhidService;

        public AppointmentsController(ApplicationDbContext context, IUhidService uhidService)
        {
            _context = context;
            _uhidService = uhidService;
        }

        // ==========================================
        // 1. GET: /Appointments/Index (Schedule & Token Vault)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var roleName = HttpContext.Session.GetString("RoleName");
            var userId = HttpContext.Session.GetInt32("UserId");
            var userFullName = HttpContext.Session.GetString("FullName");

            if (userId == null || string.IsNullOrEmpty(roleName))
            {
                return RedirectToAction("SignIn", "Account");
            }

            IQueryable<Appointment> query = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor);

            // If logged-in user is a Patient, filter appointments only for them using synchronized PatientId
            if (roleName == "Patient")
            {
                query = query.Where(a => a.PatientId == userId.Value || a.Patient.FullName == userFullName);
            }

            var appointments = await query
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        // ==========================================
        // 2. GET: /Appointments/Book
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Book()
        {
            var userRole = HttpContext.Session.GetString("RoleName");
            if (string.IsNullOrEmpty(userRole))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // Fetch available doctors from database to populate dropdown dynamically
            ViewBag.Doctors = await _context.Doctors
                .Where(d => d.IsAvailable)
                .ToListAsync();

            return View(new AppointmentBookingViewModel());
        }

        // ==========================================
        // 2.1. GET: /Appointments/GetDoctorsByDepartment (AJAX helper for frontend dropdown)
        // ==========================================
        [HttpGet]
        public async Task<JsonResult> GetDoctorsByDepartment(string department)
        {
            var doctors = await _context.Doctors
                .Where(d => d.IsAvailable && (string.IsNullOrEmpty(department) || d.Department == department))
                .Select(d => new {
                    id = d.DoctorId,
                    name = d.FullName,
                    specialization = d.Specialization,
                    fee = d.ConsultationFee
                })
                .ToListAsync();

            return Json(doctors);
        }

        // ==========================================
        // 3. POST: /Appointments/Book (AJAX / Form Submit) - Updated
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(AppointmentBookingViewModel model)
        {
            // 1. Session se logged-in user ki UserId nikal lein (jo ki Patients table ki ID se 100% sync hai)
            int? sessionUserId = HttpContext.Session.GetInt32("UserId");

            Patient patient = null;

            if (sessionUserId != null)
            {
                // Direct synchronized PatientId se find karein
                patient = await _context.Patients.FirstOrDefaultAsync(p => p.PatientId == sessionUserId.Value);
            }

            // Fallback lookup agar session ID match na ho
            if (patient == null)
            {
                string userMobile = HttpContext.Session.GetString("Username") ?? model.Mobile;
                patient = await _context.Patients.FirstOrDefaultAsync(p => p.Mobile == userMobile || p.FullName == model.PatientName);
            }

            // Agar fir bhi patient na mile, toh naya patient profile create karein
            if (patient == null)
            {
                string generatedUhid = await _uhidService.GenerateUhidAsync();
                patient = new Patient
                {
                    UHID = generatedUhid,
                    FullName = model.PatientName ?? HttpContext.Session.GetString("FullName") ?? "Valued Patient",
                    Mobile = model.Mobile ?? HttpContext.Session.GetString("Username") ?? "9999999999",
                    Age = model.Age > 0 ? model.Age : 30,
                    Gender = model.Gender ?? "Other",
                    CreatedAt = DateTime.Now
                };

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();
            }

            if (model.DoctorId <= 0)
            {
                var defaultDoctor = await _context.Doctors.FirstOrDefaultAsync(d => d.IsAvailable);
                model.DoctorId = defaultDoctor?.DoctorId ?? 8;
            }

            if (model.AppointmentDate == default)
            {
                model.AppointmentDate = DateTime.Now;
            }

            // 2. Generate Sequential OPD Token Number for Selected Doctor & Date
            int todayAppointmentsCount = await _context.Appointments
                .CountAsync(a => a.DoctorId == model.DoctorId && a.AppointmentDate.Date == model.AppointmentDate.Date);

            string tokenNumber = $"LC-{(todayAppointmentsCount + 1):D3}";

            // 3. Save Appointment Record to Database with correct PatientId
            var appointment = new Appointment
            {
                PatientId = patient.PatientId, // <-- 100% Valid & Synced PatientId
                DoctorId = model.DoctorId,
                AppointmentDate = model.AppointmentDate,
                TokenNumber = tokenNumber,
                Status = "Confirmed"
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            // Fetch Doctor Name for Receipt Info
            var doctor = await _context.Doctors.FindAsync(model.DoctorId);

            return Json(new
            {
                success = true,
                token = tokenNumber,
                uhid = patient.UHID,
                patientName = patient.FullName,
                doctorName = doctor?.FullName ?? "Specialist Doctor",
                message = "OPD Token Generated Successfully!"
            });
        }
    }
}