
using Microsoft.EntityFrameworkCore;
using BTH6_ProductService.Models;

namespace BTH6_ProductService.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(
            DbContextOptions<ProductDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
