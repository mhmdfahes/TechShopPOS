using System.ComponentModel.DataAnnotations;

namespace TechShopPOS.Models
{
    public class StockAdjustment
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int QuantityChanged { get; set; }

        [Required]
        public string Reason { get; set; } // Damaged, Returned, Manual Correction

        public DateTime Date { get; set; } = DateTime.Now;
    }
}
