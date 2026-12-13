
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BTH6_OrderService.Data;
using BTH6_OrderService.Models;

namespace BTH6_OrderService.Controllers;

[ApiController]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _db;

    public OrdersController(OrderDbContext db)
    {
        _db = db;
    }

    // POST /orders
    [HttpPost("orders")]
    public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName) ||
            string.IsNullOrWhiteSpace(request.CustomerEmail))
            return BadRequest("Tên và email khách hàng không được để trống.");

        var order = new Order
        {
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            Status = "pending"
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        return Ok(order);
    }

    // POST /order_items
    [HttpPost("order_items")]
    public async Task<IActionResult> AddOrderItem(
        CreateOrderItemRequest request)
    {
        if (request.Quantity <= 0 || request.UnitPrice < 0)
            return BadRequest("Số lượng hoặc giá không hợp lệ.");

        var order = await _db.Orders.FindAsync(request.OrderId);

        if (order == null)
            return NotFound("Không tìm thấy đơn hàng.");

        if (order.Status != "pending")
            return BadRequest("Không thể sửa đơn hàng đã hoàn thành.");

        var item = new OrderItem
        {
            OrderId = request.OrderId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            UnitPrice = request.UnitPrice
        };

        _db.OrderItems.Add(item);
        order.TotalAmount += item.Subtotal;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Thêm sản phẩm vào đơn hàng thành công.",
            item,
            totalAmount = order.TotalAmount
        });
    }

    // GET /orders
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _db.Orders
            .Include(o => o.Items)
            .ToListAsync();

        return Ok(orders);
    }

    // GET /orders/1
    [HttpGet("orders/{id}")]
    public async Task<IActionResult> GetOrder(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound("Không tìm thấy đơn hàng.");

        return Ok(order);
    }

    // PUT /orders/1
    [HttpPut("orders/{id}")]
    public async Task<IActionResult> UpdateStatus(
        int id, UpdateOrderStatusRequest request)
    {
        var allowedStatuses = new[]
        {
            "pending", "paid", "shipping", "completed", "cancelled"
        };

        if (string.IsNullOrWhiteSpace(request.Status) ||
            !allowedStatuses.Contains(request.Status.ToLower()))
            return BadRequest("Trạng thái không hợp lệ.");

        var order = await _db.Orders.FindAsync(id);

        if (order == null)
            return NotFound("Không tìm thấy đơn hàng.");

        order.Status = request.Status.ToLower();

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Cập nhật trạng thái thành công.",
            order
        });
    }
}
