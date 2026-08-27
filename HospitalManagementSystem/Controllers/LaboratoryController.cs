using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Controllers
{
    public class LaboratoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LaboratoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Lab Dashboard & Tests List (100% Database Connected)
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "LabTechnician" && userRole != "Doctor"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // Live Database Queries for Metrics & Telemetry
            ViewBag.TotalTestsCount = await _context.LabTests.CountAsync();
            ViewBag.CompletedReportsCount = await _context.LabReports.CountAsync(r => r.Status == "Completed" || r.Status == "Verified");
            ViewBag.PendingReportsCount = await _context.LabReports.CountAsync(r => r.Status == "Pending" || string.IsNullOrEmpty(r.Status));

            // Fetching actual Lab Tests Catalogue from Database
            var labTests = await _context.LabTests.ToListAsync();
            return View(labTests);
        }

        // 2. Lab Reports List & History (100% Database Connected)
        public async Task<IActionResult> Reports()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "LabTechnician" && userRole != "Doctor" && userRole != "Patient"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var reports = await _context.LabReports
                .Include(r => r.LabTest)
                .Include(r => r.Patient)
                .OrderByDescending(r => r.TestDate)
                .ToListAsync();

            return View(reports);
        }

        // 3. GET: Enter Results Form (100% Database Connected)
        [HttpGet]
        public async Task<IActionResult> EnterResults(int id)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "LabTechnician"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var labTest = await _context.LabTests.FindAsync(id);
            if (labTest == null)
            {
                return NotFound();
            }

            return View(labTest);
        }

        // 3. POST: Save Entered Results with STAT Priority & Flags (100% Database Connected)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnterResults(int id, string resultSummary, string status, string remarks, int patientId, string priority, string flag)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "LabTechnician"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var labTest = await _context.LabTests.FindAsync(id);
            if (labTest == null)
            {
                return NotFound();
            }

            // Formatting result summary along with flag indicator if provided
            string finalResult = string.IsNullOrEmpty(flag) ? resultSummary : $"{resultSummary} [{flag}]";
            if (!string.IsNullOrEmpty(priority) && priority == "STAT")
            {
                finalResult = $"[STAT EMERGENCY] " + finalResult;
            }

            var labReport = new LabReport
            {
                LabTestId = id,
                PatientId = patientId > 0 ? patientId : 1,
                ResultSummary = finalResult ?? "Normal",
                Status = string.IsNullOrEmpty(status) ? "Completed" : status,
                Remarks = remarks ?? "Processed successfully under standard quality protocol.",
                TestDate = DateTime.Now
            };

            _context.LabReports.Add(labReport);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Reports));
        }

        // 4. GET: Add New Test Form
        [HttpGet]
        public IActionResult AddTest()
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "LabTechnician"))
            {
                return RedirectToAction("SignIn", "Account");
            }
            return View();
        }

        // 4. POST: Save New Test to Database with Success Feedback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTest(LabTest labTest)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "LabTechnician"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            if (ModelState.IsValid)
            {
                _context.LabTests.Add(labTest);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "New diagnostic test has been successfully added to the database!";
                return RedirectToAction(nameof(Index));
            }

            return View(labTest);
        }

        // 5. GET: Print Official Diagnostic Report (100% Database Connected)
        [HttpGet]
        public async Task<IActionResult> PrintReport(int id)
        {
            var userRole = HttpContext.Session.GetString("RoleName") ?? HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var report = await _context.LabReports
                .Include(r => r.LabTest)
                .Include(r => r.Patient)
                .FirstOrDefaultAsync(r => r.LabReportId == id);

            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }
    }
}