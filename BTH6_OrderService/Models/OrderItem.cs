
using System.Text.Json.Serialization;

namespace BTH6_OrderService.Models;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal Subtotal => Quantity * UnitPrice;

    [JsonIgnore]
    public Order? Order { get; set; }
}

public class CreateOrderItemRequest
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = "";
}
