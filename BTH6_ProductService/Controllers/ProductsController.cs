
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BTH6_ProductService.Data;
using BTH6_ProductService.Models;

namespace BTH6_ProductService.Controllers
{
    [Route("products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductDbContext _context;

        public ProductsController(ProductDbContext context)
        {
            _context = context;
        }

        // GET: localhost:5001/products
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // GET: localhost:5001/products/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm." });

            return Ok(product);
        }

        // PUT: localhost:5001/products/1
        // Cập nhật số lượng tồn kho
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id, [FromBody] UpdateQuantityRequest request)
        {
            if (request.Quantity < 0)
                return BadRequest(new { message = "Số lượng không hợp lệ." });

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound(new { message = "Không tìm thấy sản phẩm." });

            product.Quantity = request.Quantity;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Cập nhật số lượng thành công.",
                product
            });
        }
    }

    public class UpdateQuantityRequest
    {
        public int Quantity { get; set; }
    }
}
