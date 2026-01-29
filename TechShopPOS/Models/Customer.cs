using System.ComponentModel.DataAnnotations;

namespace TechShopPOS.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        
    }
}
