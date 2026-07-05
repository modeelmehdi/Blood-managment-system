using Microsoft.AspNetCore.Mvc;
using WebApplication4.Data;

namespace WebApplication4.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalDonors = _context.Donors.Count();
            ViewBag.TotalRequests = _context.BloodRequests.Count();

            return View();
        }

        [HttpGet]
        public JsonResult GetDonorCount()
        {
            return Json(_context.Donors.Count());
        }
    }
}