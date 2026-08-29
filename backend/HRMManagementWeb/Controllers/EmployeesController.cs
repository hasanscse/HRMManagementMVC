using HRMManagementWeb.Data;
using HRMManagementWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMManagementWeb.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Employees
        public async Task<IActionResult> Index(string? search)
        {
            ViewBag.ActiveNav = "Employees";
            ViewBag.Search = search;

            var query = _context.Employees.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e =>
                    e.Name.Contains(search) ||
                    e.Email.Contains(search) ||
                    e.Department.Contains(search));
            }

            var employees = await query.OrderBy(e => e.Id).ToListAsync();
            return View(employees);
        }

        // GET: /Employees/Create
        public IActionResult Create()
        {
            ViewBag.ActiveNav = "Employees";
            return View(new Employee { HireDate = DateTime.UtcNow });
        }

        // POST: /Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            ViewBag.ActiveNav = "Employees";

            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            var emailExists = await _context.Employees.AnyAsync(e => e.Email == employee.Email);
            if (emailExists)
            {
                ModelState.AddModelError(nameof(Employee.Email), "An employee with this email already exists.");
                return View(employee);
            }

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{employee.Name} was created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Employees/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.ActiveNav = "Employees";

            var employee = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
            if (employee == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // POST: /Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            ViewBag.ActiveNav = "Employees";

            if (id != employee.Id)
            {
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(employee);
            }

            var emailTaken = await _context.Employees
                .AnyAsync(e => e.Email == employee.Email && e.Id != employee.Id);
            if (emailTaken)
            {
                ModelState.AddModelError(nameof(Employee.Email), "Another employee already uses this email.");
                return View(employee);
            }

            _context.Attach(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{employee.Name} was updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Employees/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? search)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"{employee.Name} was deleted successfully.";
            }

            return RedirectToAction(nameof(Index), new { search });
        }
    }
}
