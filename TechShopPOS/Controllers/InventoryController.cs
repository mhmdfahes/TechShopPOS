using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechShopPOS.Data;
using TechShopPOS.Models;

namespace TechShopPOS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }

        public IActionResult Adjust(int id)
        {
            var product = _context.Products.Find(id);
            return View(new StockAdjustment { ProductId = product.Id });
        }

        [HttpPost]
        public async Task<IActionResult> Adjust(StockAdjustment adjustment)
        {
            var product = await _context.Products.FindAsync(adjustment.ProductId);
            product.QuantityInStock += adjustment.QuantityChanged;

            _context.StockAdjustments.Add(adjustment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> LowStock()
        {
            return View(await _context.Products.Where(p => p.QuantityInStock <= 5).ToListAsync());
        }
    }
}
