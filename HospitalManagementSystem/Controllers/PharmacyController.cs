using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Controllers
{
    public class PharmacyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PharmacyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. PHARMACIST DASHBOARD (INDEX)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Pharmacist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // Quick Statistics for Dashboard View
            ViewBag.TotalMedicines = await _context.Medicines.CountAsync();
            ViewBag.LowStockCount = await _context.Medicines.Where(m => m.StockQuantity < 10 && m.StockQuantity > 0).CountAsync();
            ViewBag.OutOfStockCount = await _context.Medicines.Where(m => m.StockQuantity == 0).CountAsync();

            var recentMedicines = await _context.Medicines
                .OrderByDescending(m => m.MedicineId)
                .Take(5)
                .ToListAsync();

            return View(recentMedicines);
        }

        // ==========================================
        // 2. DETAILED INVENTORY STOCK DIRECTORY
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> Inventory()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Pharmacist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var medicines = await _context.Medicines
                .OrderBy(m => m.Name)
                .ToListAsync();

            return View(medicines);
        }

        // ==========================================
        // 3. ALTERNATE DASHBOARD REDIRECT FIX
        // ==========================================
        [HttpGet]
        public IActionResult Dashboard()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Pharmacist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // 4. ADD MEDICINE (GET VIEW)
        // ==========================================
        [HttpGet]
        public IActionResult AddMedicine()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Pharmacist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            return View();
        }

        // ==========================================
        // 5. ADD MEDICINE (POST ACTION)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMedicine(Medicine medicine)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Pharmacist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            if (ModelState.IsValid)
            {
                _context.Medicines.Add(medicine);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Inventory));
            }

            return View(medicine);
        }

        // ==========================================
        // 6. POS BILLING / DISPENSING HUB
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> POSBilling()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Pharmacist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            // Fetch medicines stock catalog
            var medicines = await _context.Medicines
                .OrderBy(m => m.Name)
                .ToListAsync();

            // Fetch registered patients list for billing dropdown
            var patients = await _context.Patients
                .OrderBy(p => p.FullName)
                .ToListAsync();

            ViewBag.Patients = patients;

            return View(medicines);
        }

        // ==========================================
        // 7. AJAX: FETCH PATIENT & DOCTOR PRESCRIPTION
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetPatientPrescription(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return Json(new { success = false, message = "Patient not found." });
            }

            // Fetch latest prescription written by doctor for this patient
            var prescription = await _context.Prescriptions
                .Where(p => p.PatientId == patientId)
                .OrderByDescending(p => p.DatePrescribed)
                .FirstOrDefaultAsync();

            return Json(new
            {
                success = true,
                uhid = patient.UHID,
                fullName = patient.FullName,
                age = patient.Age,
                gender = patient.Gender,
                mobile = patient.Mobile,
                diagnosis = prescription?.Diagnosis ?? "N/A",
                medicinesList = prescription?.MedicinesList ?? "No prescription prescribed yet by doctor.",
                instructions = prescription?.Instructions ?? "N/A",
                datePrescribed = prescription?.DatePrescribed.ToString("dd-MMM-yyyy HH:mm") ?? "N/A"
            });
        }

        // ==========================================
        // 8. GENERATE & PRINT INVOICE ACTION
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> GenerateInvoice(int patientId, string cartItemsJson)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Pharmacist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null)
            {
                return NotFound();
            }

            ViewBag.Patient = patient;
            ViewBag.CartJson = cartItemsJson;
            ViewBag.InvoiceNo = "INV-" + Random.Shared.Next(100000, 999999);
            ViewBag.InvoiceDate = DateTime.Now.ToString("dd-MM-yyyy hh:mm tt");

            return View("~/Views/Pharmacy/Invoice.cshtml");
        }
    }
}