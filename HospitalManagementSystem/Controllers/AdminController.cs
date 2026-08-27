using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace HospitalManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // Admin Dashboard Index
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            ViewBag.TotalPatients = await _context.Patients.CountAsync();
            ViewBag.TotalDoctors = await _context.Doctors.CountAsync();
            ViewBag.TotalAppointments = await _context.Appointments.CountAsync();
            ViewBag.TotalBeds = await _context.Beds.CountAsync();

            var appointments = await _context.Appointments.OrderByDescending(a => a.AppointmentDate).ToListAsync();
            return View(appointments);
        }

        // Manage Users List (Directory)
        public async Task<IActionResult> ManageUsers()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            var users = await _context.Users.Include(u => u.Role).ToListAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> ManageRoles()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            var usersList = await _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            return View(usersList);
        }

        [HttpGet]
        public async Task<IActionResult> Reports()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            ViewBag.TotalPatients = await _context.Patients.CountAsync();
            ViewBag.TotalDoctors = await _context.Doctors.CountAsync();
            ViewBag.TotalAppointments = await _context.Appointments.CountAsync();
            ViewBag.TotalBeds = await _context.Beds.CountAsync();
            ViewBag.ConfirmedAppointments = await _context.Appointments.CountAsync(a => a.Status == "Confirmed");
            ViewBag.PendingAppointments = await _context.Appointments.CountAsync(a => a.Status == "Pending");

            var recentLogs = await _context.Appointments
                .OrderByDescending(a => a.AppointmentDate)
                .Take(10)
                .ToListAsync();

            return View(recentLogs);
        }

        [HttpGet]
        public IActionResult RegisterStaff()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterStaff(
            int RoleId, string FullName, string Username, string Email, string Mobile, string Password, string Shift,
            string Specialization, string LicenseNumber, string Qualification, decimal? ConsultationFee, string CabinNumber, IFormFile DoctorImage,
            string NursingLicense, string AssignedWard, string PharmacyRegNo, string PharmacyCounter, string LabSpecialty, string LabRoom, string CounterNo, string IntercomExt)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            bool userExists = await _context.Users.AnyAsync(u => u.Username == Username || u.Email == Email);
            if (userExists)
            {
                ModelState.AddModelError("", "Username or Email is already registered in the database.");
                return View();
            }

            try
            {
                var newUser = new User
                {
                    Username = Username,
                    PasswordHash = Password,
                    FullName = FullName,
                    Email = Email,
                    Mobile = Mobile,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    RoleId = RoleId
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                if (RoleId == 2)
                {
                    string uniqueFileName = null;
                    string imagePathToSave = "/Images/doctors/default-doctor.png";

                    if (DoctorImage != null && DoctorImage.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images", "doctors");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                        string uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
                        uniqueFileName = "doc_" + uniqueId + "_" + Path.GetFileName(DoctorImage.FileName);
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await DoctorImage.CopyToAsync(fileStream);
                        }

                        imagePathToSave = "/Images/doctors/" + uniqueFileName;
                    }

                    var newDoctor = new Doctor
                    {
                        UserId = newUser.UserId,
                        FullName = FullName,
                        Specialization = Specialization ?? "General Medicine",
                        LicenseNumber = LicenseNumber ?? "PENDING",
                        Qualification = Qualification ?? "MBBS",
                        ConsultationFee = ConsultationFee ?? 500.00m,
                        CabinNumber = CabinNumber ?? "Cabin #101",
                        ImageUrl = imagePathToSave
                    };

                    _context.Doctors.Add(newDoctor);
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = $"{FullName} has been successfully registered and onboarded as staff!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected database error occurred: " + ex.Message);
                return View();
            }
        }

        // ==========================================
        // Bed Management Matrix Action (Admin & Nurse)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> BedManagement()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Nurse"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var bedsList = await _context.Beds.Include(b => b.Patient).ToListAsync();
            return View(bedsList);
        }

        // ==========================================
        // GET: AddBed (Display Form)
        // ==========================================
        [HttpGet]
        public IActionResult AddBed()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            return View();
        }

        // ==========================================
        // POST: AddBed (Process & Save New Bed)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBed(Bed bed, IFormFile BedImage)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            try
            {
                if (BedImage != null && BedImage.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images", "beds");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
                    string uniqueFileName = "bed_" + uniqueId + "_" + Path.GetFileName(BedImage.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await BedImage.CopyToAsync(fileStream);
                    }

                    bed.ImageUrl = "/Images/beds/" + uniqueFileName;
                }
                else
                {
                    bed.ImageUrl = "/Images/beds/default-bed.jpg";
                }

                bed.IsAvailable = true; // New bed is available by default
                _context.Beds.Add(bed);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Bed {bed.BedNumber} has been successfully added to the hospital matrix!";
                return RedirectToAction(nameof(BedManagement));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error saving bed: " + ex.Message);
            }

            return View(bed);
        }

        [HttpGet]
        public async Task<IActionResult> Schedule()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return RedirectToAction("SignIn", "Account");
            }

            var appointmentList = await _context.Appointments
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointmentList);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppointmentStatus(int id, string status)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || userRole != "Admin")
            {
                return Json(new { success = false, message = "Unauthorized access" });
            }

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
            {
                return Json(new { success = false, message = "Appointment not found" });
            }

            appointment.Status = status;
            _context.Update(appointment);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Appointment status successfully updated to {status}!" });
        }
    }
}