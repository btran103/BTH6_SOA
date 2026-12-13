using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using BTH6_Workflow.Models;

namespace BTH6_Workflow.Controllers;

[ApiController]
[Route("workflow")]
public class WorkflowController : ControllerBase
{
    private readonly IHttpClientFactory _factory;

    public WorkflowController(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    private HttpClient Product => _factory.CreateClient("Product");
    private HttpClient Order => _factory.CreateClient("Order");
    private HttpClient Report => _factory.CreateClient("Report");

    // GET /workflow/products
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts()
    {
        var response = await Product.GetAsync("products");
        var content = await response.Content.ReadAsStringAsync();

        return StatusCode((int)response.StatusCode, content);
    }

    // POST /workflow/checkout
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CustomerName) ||
            string.IsNullOrWhiteSpace(request.CustomerEmail) ||
            request.Items == null || request.Items.Count == 0)
            return BadRequest("Thông tin đặt hàng không hợp lệ.");

        if (request.Items.Any(x => x.ProductId <= 0 || x.Quantity <= 0))
            return BadRequest("Sản phẩm hoặc số lượng không hợp lệ.");

        if (request.Items.GroupBy(x => x.ProductId).Any(g => g.Count() > 1))
            return BadRequest("Không gửi trùng sản phẩm. Hãy gộp số lượng.");

        // 1. Lấy danh sách sản phẩm
        var productsResponse = await Product.GetAsync("products");

        if (!productsResponse.IsSuccessStatusCode)
            return StatusCode(502, "Không kết nối được ProductService.");

        var products = await productsResponse.Content
            .ReadFromJsonAsync<List<JsonElement>>();

        if (products == null)
            return StatusCode(502, "Không đọc được danh sách sản phẩm.");

        var selectedProducts = new List<(int Id, string Name,
            decimal Price, decimal Cost, int Quantity, int Stock)>();

        foreach (var item in request.Items)
        {
            var p = products.FirstOrDefault(x =>
                x.GetProperty("id").GetInt32() == item.ProductId);

            if (p.ValueKind == JsonValueKind.Undefined)
                return BadRequest($"Không tìm thấy sản phẩm {item.ProductId}.");

            var stock = p.GetProperty("quantity").GetInt32();

            if (stock < item.Quantity)
                return BadRequest(
                    $"Sản phẩm {item.ProductId} không đủ tồn kho.");

            selectedProducts.Add((
                item.ProductId,
                p.GetProperty("name").GetString() ?? "",
                p.GetProperty("price").GetDecimal(),
                p.GetProperty("cost").GetDecimal(),
                item.Quantity,
                stock
            ));
        }

        // 2. Tạo đơn hàng
        var orderResponse = await Order.PostAsJsonAsync("orders", new
        {
            customerName = request.CustomerName,
            customerEmail = request.CustomerEmail
        });

        if (!orderResponse.IsSuccessStatusCode)
            return StatusCode(502, "Không tạo được đơn hàng.");

        var orderData = await orderResponse.Content
            .ReadFromJsonAsync<JsonElement>();

        var orderId = orderData.GetProperty("id").GetInt32();

        decimal total = 0;

        // 3. Thêm sản phẩm và cập nhật tồn kho
        foreach (var p in selectedProducts)
        {
            var itemResponse = await Order.PostAsJsonAsync("order_items", new
            {
                orderId = orderId,
                productId = p.Id,
                quantity = p.Quantity,
                unitPrice = p.Price
            });

            if (!itemResponse.IsSuccessStatusCode)
                return StatusCode(502,
                    $"Không thêm được sản phẩm {p.Id} vào đơn hàng {orderId}.");

            total += p.Price * p.Quantity;

            var stockResponse = await Product.PutAsJsonAsync(
                $"products/{p.Id}",
                new { quantity = p.Stock - p.Quantity }
            );

            if (!stockResponse.IsSuccessStatusCode)
                return StatusCode(502,
                    $"Không cập nhật được tồn kho sản phẩm {p.Id}.");
        }

        // 4. Gửi báo cáo đơn hàng
        var orderReportResponse = await Report.PostAsJsonAsync(
            "reports/orders",
            new
            {
                orderId = orderId,
                customerName = request.CustomerName,
                totalRevenue = total,
                status = "pending"
            });

        if (!orderReportResponse.IsSuccessStatusCode)
            return StatusCode(502, "Không tạo được báo cáo đơn hàng.");

        // 5. Gửi báo cáo sản phẩm
        var productReports = selectedProducts.Select(p => new
        {
            productId = p.Id,
            totalSold = p.Quantity,
            revenue = p.Price * p.Quantity,
            cost = p.Cost
        }).ToList();

        var productReportResponse = await Report.PostAsJsonAsync(
            "reports/products", productReports);

        if (!productReportResponse.IsSuccessStatusCode)
            return StatusCode(502, "Không tạo được báo cáo sản phẩm.");

        return Ok(new
        {
            message = "Đặt hàng thành công.",
            orderId,
            customerName = request.CustomerName,
            customerEmail = request.CustomerEmail,
            totalAmount = total,
            status = "pending",
            items = selectedProducts.Select(p => new
            {
                p.Id,
                p.Name,
                p.Quantity,
                p.Price,
                subtotal = p.Price * p.Quantity
            })
        });
    }

    // PUT /workflow/orders/1
    // Cập nhật trạng thái đơn hàng sau thanh toán/vận chuyển
    [HttpPut("orders/{id}")]
    public async Task<IActionResult> UpdateOrderStatus(
        int id, UpdateStatusRequest request)
    {
        var response = await Order.PutAsJsonAsync(
            $"orders/{id}",
            new { status = request.Status }
        );

        var content = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return StatusCode((int)response.StatusCode, content);

        // Đồng bộ trạng thái trong báo cáo
        if (request.Status.Equals("completed",
            StringComparison.OrdinalIgnoreCase))
        {
            var orderResponse = await Order.GetAsync($"orders/{id}");

            if (orderResponse.IsSuccessStatusCode)
            {
                var order = await orderResponse.Content
                    .ReadFromJsonAsync<JsonElement>();

                await Report.PostAsJsonAsync("reports/orders", new
                {
                    orderId = id,
                    customerName = order.GetProperty("customerName").GetString(),
                    totalRevenue = order.GetProperty("totalAmount").GetDecimal(),
                    status = "completed"
                });
            }
        }

        return Ok(new
        {
            message = "Cập nhật trạng thái đơn hàng thành công.",
            orderId = id,
            status = request.Status
        });
    }
}
