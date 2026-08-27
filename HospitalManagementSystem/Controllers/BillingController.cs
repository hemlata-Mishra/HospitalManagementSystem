using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
namespace HospitalManagementSystem.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;

    public class BillingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BillingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Billing Index / List of Bills
        public async Task<IActionResult> Index()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(userRole) || (userRole != "Admin" && userRole != "Receptionist"))
            {
                return RedirectToAction("SignIn", "Account");
            }

            var bills = await _context.Billings.Include(b => b.Patient).ToListAsync();
            return View(bills);
        }

        // Create New Bill View
        public async Task<IActionResult> Create()
        {
            ViewBag.Patients = await _context.Patients.ToListAsync();
            return View();
        }

        // Create New Bill POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Billing billing)
        {
            if (ModelState.IsValid)
            {
                billing.BillDate = DateTime.Now;
                _context.Billings.Add(billing);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Patients = await _context.Patients.ToListAsync();
            return View(billing);
        }
    }
}