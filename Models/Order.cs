namespace JPTrading.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int VehicleId { get; set; }
    public string VehicleName { get; set; } = "";
    public decimal PriceJpy { get; set; }
    public int StatusIndex { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public static readonly string[] Stages =
    {
        "Request Sent",
        "Auction Won",
        "Payment Confirmed",
        "Shipped",
        "In Transit",
        "Customs Clearance",
        "Delivered"
    };

    public string Status => Stages[StatusIndex];
    public bool IsDelivered => StatusIndex == Stages.Length - 1;
}