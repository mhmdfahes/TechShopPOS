using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechShopPOS.Data;

namespace TechShopPOS.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Products = _context.Products.Count();
            ViewBag.Customers = _context.Customers.Count();
            ViewBag.TodaySales = _context.Sales.Count(s => s.SaleDate.Date == DateTime.Today);
            ViewBag.LowStock = _context.Products.Count(p => p.QuantityInStock <= 5);

            return View();
        }
    }
}
