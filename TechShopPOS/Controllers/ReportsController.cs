using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechShopPOS.Data;

namespace TechShopPOS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Daily()
        {
            var today = DateTime.Today;
            var sales = _context.Sales
                .Include(s => s.Items)
                .Where(s => s.SaleDate.Date == today)
                .ToList();

            ViewBag.Total = sales.Sum(s => s.Total);
            return View(sales);
        }

        public IActionResult Weekly()
        {
            var startDate = DateTime.Today.AddDays(-6);

            var sales = _context.Sales
                .Include(s => s.Items)
                .Where(s => s.SaleDate.Date >= startDate)
                .OrderBy(s => s.SaleDate)
                .ToList();

            ViewBag.Total = sales.Sum(s => s.Total);
            ViewBag.From = startDate;
            ViewBag.To = DateTime.Today;

            return View(sales);
        }


        public IActionResult Monthly(int? month, int? year)
        {
            month ??= DateTime.Today.Month;
            year ??= DateTime.Today.Year;

            var sales = _context.Sales
                .Include(s => s.Items)
                .Where(s => s.SaleDate.Month == month &&
                            s.SaleDate.Year == year)
                .OrderBy(s => s.SaleDate)
                .ToList();

            ViewBag.Month = month;
            ViewBag.Year = year;
            ViewBag.Total = sales.Sum(s => s.Total);

            return View(sales);
        }
        public IActionResult Yearly(int? year)
        {
            year ??= DateTime.Today.Year;

            var sales = _context.Sales
                .Include(s => s.Items)
                .Where(s => s.SaleDate.Year == year)
                .OrderBy(s => s.SaleDate)
                .ToList();

            ViewBag.Year = year;
            ViewBag.Total = sales.Sum(s => s.Total);

            return View(sales);
        }


        public IActionResult BestSelling()
        {
            var data = _context.SaleItems
                .Include(i => i.Product)
                .GroupBy(i => i.Product.Name)
                .Select(g => new
                {
                    Product = g.Key,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(x => x.Quantity)
                .ToList();

            return View(data);
        }
    }
}
