namespace CarZone.Models;

// A request to buy a car. Table: PurchaseRequests.
public class PurchaseRequest : OrderBase
{
    public int RequestId { get; set; }
    public string? Notes { get; set; }

    public override bool CanBeCancelled() => Status == OrderStatus.Pending;
}
