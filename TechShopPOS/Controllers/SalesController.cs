using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechShopPOS.Data;
using TechShopPOS.Models;

namespace TechShopPOS.Controllers
{
    [Authorize]
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            ViewBag.Products = _context.Products.ToList();
            ViewBag.Customers = _context.Customers.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Sale sale)
        {
            sale.InvoiceNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}";
            sale.SaleDate = DateTime.Now;

            foreach (var item in sale.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                product.QuantityInStock -= item.Quantity;
                item.UnitPrice = product.SellingPrice;
                item.TotalPrice = item.Quantity * item.UnitPrice;
            }

            sale.Subtotal = sale.Items.Sum(i => i.TotalPrice);
            sale.Total = sale.Subtotal - sale.Discount + sale.Tax;

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            return Ok(new { invoice = sale.InvoiceNumber });
        }

        public async Task<IActionResult> Invoice(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Items).ThenInclude(i => i.Product)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == id);

            return View(sale);
        }
    }
}
