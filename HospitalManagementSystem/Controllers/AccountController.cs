using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/SignIn
        [HttpGet]
        public async Task<IActionResult> SignIn()
        {
            var rolesList = await _context.Roles.ToListAsync();
            ViewData["Roles"] = rolesList;

            return View("~/Views/Account/SignIn.cshtml", new LoginViewModel());
        }

        // POST: /Account/SignIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Roles"] = await _context.Roles.ToListAsync();
                return View("~/Views/Account/SignIn.cshtml", model);
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == model.Username
                                   && u.PasswordHash == model.Password
                                   && u.RoleId == model.RoleId);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Username, Password, or Role selection.");
                ViewData["Roles"] = await _context.Roles.ToListAsync();
                return View("~/Views/Account/SignIn.cshtml", model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Your account is deactivated. Please contact Administrator.");
                ViewData["Roles"] = await _context.Roles.ToListAsync();
                return View("~/Views/Account/SignIn.cshtml", model);
            }

            string roleName = user.Role?.RoleName ?? "Home";

            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("Username", user.Username ?? string.Empty);
            HttpContext.Session.SetString("FullName", user.FullName ?? string.Empty);
            HttpContext.Session.SetString("RoleName", roleName);
            HttpContext.Session.SetString("UserRole", roleName);

            return roleName switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Doctor" => RedirectToAction("OPDDesk", "Doctor"),
                "Receptionist" => RedirectToAction("Register", "Patient"),
                "Pharmacist" => RedirectToAction("Index", "Pharmacy"),
                "LabTechnician" => RedirectToAction("Index", "Laboratory"),
                "Nurse" => RedirectToAction("Index", "Nursing"),
                "Patient" => RedirectToAction("Index", "Patient"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View("~/Views/Patient/Register.cshtml", new RegisterPatientViewModel());
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterPatientViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Patient/Register.cshtml", model);
            }

            var existingUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == model.Username || u.Email == model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("", "Username or Email already exists.");
                return View("~/Views/Patient/Register.cshtml", model);
            }

            var patientRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Patient");
            if (patientRole == null)
            {
                patientRole = new Role { RoleName = "Patient" };
                _context.Roles.Add(patientRole);
                await _context.SaveChangesAsync();
            }

            // 1. Create User Profile
            var newUser = new User
            {
                Username = model.Username ?? string.Empty,
                Email = model.Email ?? string.Empty,
                FullName = model.FullName ?? string.Empty,
                PasswordHash = model.Password ?? string.Empty,
                Mobile = model.Mobile ?? string.Empty,
                RoleId = patientRole.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync(); // Generates UserId automatically (e.g., 37)

            // 2. Create Patient Profile with EXACT same ID (`PatientId = newUser.UserId`)
            var patientProfile = new Patient
            {
                PatientId = newUser.UserId, // Ensures 100% ID synchronization between Users and Patients tables
                UHID = "UHID-" + Random.Shared.Next(100000, 999999).ToString(),
                FullName = model.FullName ?? string.Empty,
                Age = model.Age,
                Gender = model.Gender ?? "Other",
                Mobile = model.Mobile ?? string.Empty,
                Address = model.Address ?? string.Empty,
                CreatedAt = DateTime.Now
            };

            _context.Patients.Add(patientProfile);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Registration successful! Please sign in.";
            return RedirectToAction("SignIn", "Account");
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("SignIn", "Account");
        }

        // GET: /Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}