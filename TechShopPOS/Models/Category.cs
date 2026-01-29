using System.ComponentModel.DataAnnotations;

namespace TechShopPOS.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

       
    }
}
