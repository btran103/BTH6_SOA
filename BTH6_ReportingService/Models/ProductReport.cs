
namespace BTH6_ReportingService.Models;

public class ProductReport
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int TotalSold { get; set; }
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }

    public decimal Profit => Revenue - Cost * TotalSold;
}
