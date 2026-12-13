using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BTH6_ReportingService.Data;
using BTH6_ReportingService.Models;

namespace BTH6_ReportingService.Controllers;

[ApiController]
[Route("reports")]
public class ReportsController : ControllerBase
{
    private readonly ReportDbContext _db;

    public ReportsController(ReportDbContext db)
    {
        _db = db;
    }

    // POST /reports/orders
    [HttpPost("orders")]
    public async Task<IActionResult> UpsertOrderReport(OrderReport request)
    {
        var existing = await _db.OrderReports
            .FirstOrDefaultAsync(x => x.OrderId == request.OrderId);

        if (existing != null)
        {
            existing.CustomerName = request.CustomerName;
            existing.TotalRevenue = request.TotalRevenue;
            existing.Status = request.Status;
        }
        else
        {
            _db.OrderReports.Add(new OrderReport
            {
                OrderId = request.OrderId,
                CustomerName = request.CustomerName,
                TotalRevenue = request.TotalRevenue,
                Status = request.Status
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Lưu báo cáo đơn hàng thành công." });
    }

    // GET /reports/orders
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrderReports()
    {
        var reports = await _db.OrderReports.ToListAsync();
        return Ok(reports);
    }

    // POST /reports/products
    [HttpPost("products")]
    public async Task<IActionResult> UpsertProductReports(List<ProductReport> requests)
    {
        if (requests == null || requests.Count == 0)
            return BadRequest("Danh sách báo cáo sản phẩm trống.");

        foreach (var item in requests)
        {
            var existing = await _db.ProductReports
                .FirstOrDefaultAsync(x => x.ProductId == item.ProductId);

            if (existing != null)
            {
                existing.TotalSold += item.TotalSold;
                existing.Revenue += item.Revenue;
                existing.Cost = item.Cost;
            }
            else
            {
                _db.ProductReports.Add(new ProductReport
                {
                    ProductId = item.ProductId,
                    TotalSold = item.TotalSold,
                    Revenue = item.Revenue,
                    Cost = item.Cost
                });
            }
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Lưu báo cáo sản phẩm thành công." });
    }

    // GET /reports/products
    [HttpGet("products")]
    public async Task<IActionResult> GetProductReports()
    {
        var reports = await _db.ProductReports.ToListAsync();
        return Ok(reports);
    }
}
