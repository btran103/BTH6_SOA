
using System.ComponentModel.DataAnnotations;

namespace BTH6_ProductService.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal Cost { get; set; }

        public int Quantity { get; set; }
    }
}
