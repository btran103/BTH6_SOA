namespace BTH6_Workflow.Models;

public class CheckoutRequest
{
    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";
    public List<CheckoutItem> Items { get; set; } = new();
}

public class CheckoutItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateStatusRequest
{
    public string Status { get; set; } = "";
}
