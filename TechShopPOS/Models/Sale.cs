using System.ComponentModel.DataAnnotations;

namespace TechShopPOS.Models
{
    public class Sale
    {
        public int Id { get; set; }

        [Required]
        public string InvoiceNumber { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        public int? CustomerId { get; set; }
        public Customer Customer { get; set; }

        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }

        public ICollection<SaleItem> Items { get; set; }
    }
}
