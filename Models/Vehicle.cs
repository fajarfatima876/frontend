namespace JPTrading.Models
{
    public class Vehicle
{

    public int Id { get; set; }
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public int Mileage { get; set; }
    public string AuctionGrade { get; set; } = "";
    public decimal PriceJpy { get; set; }
    public string Type { get; set; } = "Car";
}
}

