using HRMManagementWeb.Data;
using HRMManagementWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMManagementWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: / or /Home/Index  (Dashboard)
        public async Task<IActionResult> Index()
        {
            try
            {
                var employees = await _context.Employees.AsNoTracking().ToListAsync();
                ViewBag.ActiveNav = "Dashboard";
                return View(employees);
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "Failed to load dashboard data. Check your database connection.";
                ViewBag.ActiveNav = "Dashboard";
                return View(new List<Employee>());
            }
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
