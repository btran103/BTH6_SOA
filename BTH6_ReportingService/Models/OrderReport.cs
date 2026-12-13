
namespace BTH6_ReportingService.Models;

public class OrderReport
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = "";
    public decimal TotalRevenue { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
